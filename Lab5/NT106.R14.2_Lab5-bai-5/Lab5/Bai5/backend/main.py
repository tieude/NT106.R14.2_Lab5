import asyncio
from contextlib import asynccontextmanager, suppress
import hashlib
import html
import os
import secrets

from fastapi import FastAPI, HTTPException, Query
from fastapi.middleware.cors import CORSMiddleware
from fastapi.responses import HTMLResponse
from pydantic import BaseModel
import uvicorn

from db import ensure_tables_exist, get_connection
from email_service import (
    fetch_pending_requests,
    get_admin_email,
    mark_email_seen,
    process_contribution_emails,
    send_approval_html_email,
    send_contribution_html_email,
)

BACKEND_BASE_URL = os.getenv("BACKEND_BASE_URL", "http://127.0.0.1:5000")
IMAP_POLL_INTERVAL_SECONDS = int(os.getenv("IMAP_POLL_INTERVAL_SECONDS", "10"))


async def _imap_auto_poll_loop() -> None:
    """Periodically scan recent emails and insert valid contribution dishes into SQL Server."""
    while True:
        try:
            summary = await asyncio.to_thread(process_contribution_emails)
            if summary.get("inserted", 0) > 0 or summary.get("errors", 0) > 0:
                print(f"[IMAP Poll] {summary}", flush=True)
        except Exception as exc:
            print(f"[IMAP Poll Error] {exc}", flush=True)
        await asyncio.sleep(IMAP_POLL_INTERVAL_SECONDS)


@asynccontextmanager
async def lifespan(_app: FastAPI):
    ensure_tables_exist()
    poll_task = asyncio.create_task(_imap_auto_poll_loop())
    try:
        yield
    finally:
        poll_task.cancel()
        with suppress(asyncio.CancelledError):
            await poll_task


app = FastAPI(title="Hom Nay An Gi v5 API", version="5.0.0", lifespan=lifespan)

app.add_middleware(
    CORSMiddleware,
    allow_origins=["*"],
    allow_credentials=True,
    allow_methods=["*"],
    allow_headers=["*"],
)


class SendAddRequest(BaseModel):
    ten_mon: str
    hinh_anh: str
    ho_ten: str | None = None
    email_gui: str
    app_password: str
    email_nhan: str | None = None


class SendDeleteRequest(BaseModel):
    mon_id: int
    ho_ten: str | None = None
    email_gui: str
    app_password: str
    email_nhan: str | None = None


class FetchEmailRequest(BaseModel):
    email_nhan: str
    app_password: str


class ConfirmRequest(BaseModel):
    email_nhan: str
    app_password: str
    email_uid: str
    loai_yeu_cau: str
    ten_mon: str | None = None
    hinh_anh: str | None = None
    mon_id: int | None = None
    nguoi_dong_gop: str | None = None
    email_gui: str | None = None


class RejectRequest(BaseModel):
    email_nhan: str
    app_password: str
    email_uid: str


def _dish_exists_by_name(ten_mon: str) -> bool:
    with get_connection() as conn:
        cursor = conn.cursor()
        cursor.execute(
            "SELECT TOP 1 1 FROM dbo.MonAn WHERE LOWER(LTRIM(RTRIM(TenMon))) = LOWER(LTRIM(RTRIM(?)))",
            (ten_mon,),
        )
        return cursor.fetchone() is not None


def _dish_exists_by_id(mon_id: int) -> bool:
    with get_connection() as conn:
        cursor = conn.cursor()
        cursor.execute("SELECT TOP 1 1 FROM dbo.MonAn WHERE Id = ?", (mon_id,))
        return cursor.fetchone() is not None


@app.get("/api/dishes")
def get_dishes():
    try:
        with get_connection() as conn:
            cursor = conn.cursor()
            cursor.execute("SELECT Id, TenMon, HinhAnh, NguoiDongGop FROM dbo.MonAn ORDER BY Id ASC")
            rows = cursor.fetchall()
            return [
                {
                    "Id": row.Id,
                    "TenMon": row.TenMon,
                    "HinhAnh": row.HinhAnh,
                    "NguoiDongGop": row.NguoiDongGop,
                }
                for row in rows
            ]
    except Exception as exc:
        raise HTTPException(status_code=500, detail=f"Lỗi đọc danh sách món ăn: {exc}") from exc


@app.get("/api/dishes/version")
def get_dishes_version():
    try:
        with get_connection() as conn:
            cursor = conn.cursor()
            cursor.execute("SELECT Id, TenMon, HinhAnh, NguoiDongGop FROM dbo.MonAn ORDER BY Id ASC")
            rows = cursor.fetchall()
            digest = hashlib.sha256()
            for row in rows:
                digest.update(f"{row.Id}|{row.TenMon}|{row.HinhAnh}|{row.NguoiDongGop}\n".encode("utf-8"))
            return {"version": digest.hexdigest()}
    except Exception as exc:
        raise HTTPException(status_code=500, detail=f"Lỗi kiểm tra phiên bản dữ liệu: {exc}") from exc


@app.get("/api/dishes/random")
def get_random_dish():
    try:
        with get_connection() as conn:
            cursor = conn.cursor()
            cursor.execute(
                "SELECT TOP 1 Id, TenMon, HinhAnh, NguoiDongGop FROM dbo.MonAn ORDER BY NEWID()"
            )
            row = cursor.fetchone()
            if not row:
                raise HTTPException(status_code=404, detail="Chưa có món ăn nào trong cơ sở dữ liệu.")
            return {
                "Id": row.Id,
                "TenMon": row.TenMon,
                "HinhAnh": row.HinhAnh,
                "NguoiDongGop": row.NguoiDongGop,
            }
    except HTTPException:
        raise
    except Exception as exc:
        raise HTTPException(status_code=500, detail=f"Lỗi chọn món ngẫu nhiên: {exc}") from exc


def _render_result_html(title: str, message: str, color: str = "#2e7d32") -> str:
    return f"""<!DOCTYPE html>
<html lang="vi">
<head>
  <meta charset="utf-8" />
  <meta name="viewport" content="width=device-width, initial-scale=1.0" />
  <title>{html.escape(title)}</title>
</head>
<body style="margin:0;padding:40px 16px;background:#f4f6f9;font-family:Segoe UI,Arial,sans-serif;">
  <div style="max-width:520px;margin:0 auto;background:#fff;border-radius:10px;border:1px solid #e0e4ea;overflow:hidden;text-align:center;">
    <div style="background:{color};color:#fff;padding:18px 24px;">
      <h2 style="margin:0;font-size:20px;">{html.escape(title)}</h2>
    </div>
    <div style="padding:28px 24px;">
      <p style="margin:0;font-size:16px;color:#333;line-height:1.5;">{html.escape(message)}</p>
      <p style="margin:18px 0 0;font-size:13px;color:#777;">Bạn có thể đóng tab trình duyệt này.</p>
    </div>
  </div>
</body>
</html>"""


@app.post("/api/email/send-add")
def send_add_email(req: SendAddRequest):
    ten_mon = req.ten_mon.strip()
    hinh_anh = req.hinh_anh.strip()
    if not ten_mon or not hinh_anh:
        raise HTTPException(status_code=400, detail="Tên món và hình ảnh không được để trống.")
    if not req.email_gui.strip() or not req.app_password.strip():
        raise HTTPException(status_code=400, detail="Email gửi và App Password không được để trống.")

    ho_ten = (req.ho_ten or "").strip() or "Người ẩn danh"
    email_nhan = (req.email_nhan or "").strip() or get_admin_email()
    email_gui = req.email_gui.strip()

    try:
        send_contribution_html_email(
            email_gui=email_gui,
            app_password=req.app_password,
            email_nhan=email_nhan,
            ho_ten=ho_ten,
            ten_mon=ten_mon,
            hinh_anh=hinh_anh,
        )
        return {"message": f"Đã gửi email đóng góp món ăn tới {email_nhan} thành công.", "nguoi_dong_gop": ho_ten}
    except Exception as exc:
        raise HTTPException(status_code=500, detail=f"Gửi email thất bại: {exc}") from exc


@app.post("/api/email/process")
def trigger_process_emails():
    try:
        return process_contribution_emails()
    except Exception as exc:
        raise HTTPException(status_code=500, detail=f"Quét email đóng góp thất bại: {exc}") from exc


@app.post("/api/email/send-delete")
def send_delete_email(req: SendDeleteRequest):
    if not req.email_gui.strip() or not req.app_password.strip():
        raise HTTPException(status_code=400, detail="Email gửi và App Password không được để trống.")

    try:
        with get_connection() as conn:
            cursor = conn.cursor()
            cursor.execute("SELECT Id, TenMon, HinhAnh FROM dbo.MonAn WHERE Id = ?", (req.mon_id,))
            dish = cursor.fetchone()
            if not dish:
                raise HTTPException(status_code=404, detail=f"Không tìm thấy món ăn có ID = {req.mon_id}.")
            ten_mon = dish.TenMon
            hinh_anh = dish.HinhAnh
    except HTTPException:
        raise
    except Exception as exc:
        raise HTTPException(status_code=500, detail=f"Lỗi kiểm tra món ăn: {exc}") from exc

    ho_ten = (req.ho_ten or "").strip() or "Người ẩn danh"
    email_nhan = (req.email_nhan or "").strip() or get_admin_email()
    email_gui = req.email_gui.strip()
    token = secrets.token_urlsafe(24)

    try:
        with get_connection() as conn:
            cursor = conn.cursor()
            cursor.execute(
                """
                INSERT INTO dbo.YeuCauChoDuyet (Token, LoaiYeuCau, TenMon, HinhAnh, NguoiDongGop, MonAnID, EmailNguoiGui, TrangThai)
                VALUES (?, N'DELETE', ?, ?, ?, ?, ?, N'PENDING')
                """,
                (token, ten_mon, hinh_anh, ho_ten, req.mon_id, email_gui),
            )
            conn.commit()
    except Exception as exc:
        raise HTTPException(status_code=500, detail=f"Lỗi lưu yêu cầu xóa: {exc}") from exc

    try:
        send_approval_html_email(
            email_gui=email_gui,
            app_password=req.app_password,
            email_nhan=email_nhan,
            ho_ten=ho_ten,
            loai_yeu_cau="DELETE",
            token=token,
            base_url=BACKEND_BASE_URL,
            ten_mon=ten_mon,
            hinh_anh=hinh_anh,
            mon_id=req.mon_id,
        )
        return {"message": f"Đã gửi email yêu cầu xóa món ID {req.mon_id} tới {email_nhan} thành công."}
    except Exception as exc:
        try:
            with get_connection() as conn:
                conn.cursor().execute("DELETE FROM dbo.YeuCauChoDuyet WHERE Token = ?", (token,))
                conn.commit()
        except Exception:
            pass
        raise HTTPException(status_code=500, detail=f"Gửi email xóa món thất bại: {exc}") from exc


@app.get("/approve", response_class=HTMLResponse)
def approve_by_token(token: str = Query(..., min_length=1)):
    try:
        with get_connection() as conn:
            cursor = conn.cursor()
            cursor.execute(
                """
                SELECT Token, LoaiYeuCau, TenMon, HinhAnh, NguoiDongGop, MonAnID, EmailNguoiGui, TrangThai
                FROM dbo.YeuCauChoDuyet
                WHERE Token = ?
                """,
                (token,),
            )
            row = cursor.fetchone()
            if not row:
                return HTMLResponse(
                    _render_result_html("Không tìm thấy yêu cầu", "Token không hợp lệ hoặc yêu cầu không tồn tại.", "#d32f2f"),
                    status_code=404,
                )

            if row.TrangThai != "PENDING":
                return HTMLResponse(
                    _render_result_html(
                        "Yêu cầu đã được xử lý",
                        f"Yêu cầu này đã được xử lý trước đó (Trạng thái: {row.TrangThai}).",
                        "#1976d2",
                    )
                )

            loai = (row.LoaiYeuCau or "").strip().upper()
            if loai == "ADD":
                ten_mon = (row.TenMon or "").strip()
                hinh_anh = (row.HinhAnh or "").strip()
                nguoi_dong_gop = (row.NguoiDongGop or "").strip() or "Người ẩn danh"
                email_gui = (row.EmailNguoiGui or "").strip() or None

                cursor.execute(
                    "SELECT TOP 1 1 FROM dbo.MonAn WHERE LOWER(LTRIM(RTRIM(TenMon))) = LOWER(LTRIM(RTRIM(?)))",
                    (ten_mon,),
                )
                if cursor.fetchone() is None and ten_mon and hinh_anh:
                    cursor.execute(
                        """
                        INSERT INTO dbo.MonAn (TenMon, HinhAnh, NguoiDongGop, EmailNguoiGui)
                        VALUES (?, ?, ?, ?)
                        """,
                        (ten_mon, hinh_anh, nguoi_dong_gop, email_gui),
                    )
                detail_msg = f"Đã xác nhận thành công! Món \"{ten_mon}\" đã được thêm vào danh sách."
            elif loai == "DELETE":
                cursor.execute("DELETE FROM dbo.MonAn WHERE Id = ?", (row.MonAnID,))
                detail_msg = f"Đã xác nhận thành công! Món ăn (ID: {row.MonAnID}) đã được xóa khỏi danh sách."
            else:
                return HTMLResponse(
                    _render_result_html("Lỗi yêu cầu", "Loại yêu cầu không hợp lệ.", "#d32f2f"),
                    status_code=400,
                )

            cursor.execute("UPDATE dbo.YeuCauChoDuyet SET TrangThai = N'APPROVED' WHERE Token = ?", (token,))
            conn.commit()
            return HTMLResponse(_render_result_html("Đã xác nhận thành công!", detail_msg, "#2e7d32"))
    except Exception as exc:
        return HTMLResponse(
            _render_result_html("Lỗi hệ thống", f"Không thể xử lý yêu cầu: {exc}", "#d32f2f"),
            status_code=500,
        )


@app.get("/reject", response_class=HTMLResponse)
def reject_by_token(token: str = Query(..., min_length=1)):
    try:
        with get_connection() as conn:
            cursor = conn.cursor()
            cursor.execute(
                "SELECT Token, TrangThai FROM dbo.YeuCauChoDuyet WHERE Token = ?",
                (token,),
            )
            row = cursor.fetchone()
            if not row:
                return HTMLResponse(
                    _render_result_html("Không tìm thấy yêu cầu", "Token không hợp lệ hoặc yêu cầu không tồn tại.", "#d32f2f"),
                    status_code=404,
                )

            if row.TrangThai != "PENDING":
                return HTMLResponse(
                    _render_result_html(
                        "Yêu cầu đã được xử lý",
                        f"Yêu cầu này đã được xử lý trước đó (Trạng thái: {row.TrangThai}).",
                        "#1976d2",
                    )
                )

            cursor.execute("UPDATE dbo.YeuCauChoDuyet SET TrangThai = N'REJECTED' WHERE Token = ?", (token,))
            conn.commit()
            return HTMLResponse(
                _render_result_html("Đã từ chối yêu cầu.", "Đã từ chối yêu cầu. Cơ sở dữ liệu không thay đổi.", "#d32f2f")
            )
    except Exception as exc:
        return HTMLResponse(
            _render_result_html("Lỗi hệ thống", f"Không thể xử lý yêu cầu: {exc}", "#d32f2f"),
            status_code=500,
        )


@app.post("/api/email/fetch")
def fetch_emails(req: FetchEmailRequest):
    if not req.email_nhan.strip() or not req.app_password.strip():
        raise HTTPException(status_code=400, detail="Email nhận và App Password không được để trống.")

    try:
        items = fetch_pending_requests(
            email_nhan=req.email_nhan,
            app_password=req.app_password,
            dish_exists_fn=_dish_exists_by_name,
        )
        return items
    except Exception as exc:
        raise HTTPException(status_code=500, detail=f"Tải email thất bại: {exc}") from exc


@app.post("/api/email/confirm")
def confirm_request(req: ConfirmRequest):
    loai = req.loai_yeu_cau.strip().upper()
    if loai not in ("ADD", "DELETE"):
        raise HTTPException(status_code=400, detail="loai_yeu_cau phải là ADD hoặc DELETE.")

    try:
        with get_connection() as conn:
            cursor = conn.cursor()
            if loai == "ADD":
                ten_mon = (req.ten_mon or "").strip()
                hinh_anh = (req.hinh_anh or "").strip()
                if not ten_mon or not hinh_anh:
                    raise HTTPException(status_code=400, detail="Thiếu tên món hoặc hình ảnh để thêm.")

                if not _dish_exists_by_name(ten_mon):
                    nguoi_dong_gop = (req.nguoi_dong_gop or "").strip() or "Người ẩn danh"
                    email_gui = (req.email_gui or "").strip() or None
                    cursor.execute(
                        """
                        INSERT INTO dbo.MonAn (TenMon, HinhAnh, NguoiDongGop, EmailNguoiGui)
                        VALUES (?, ?, ?, ?)
                        """,
                        (ten_mon, hinh_anh, nguoi_dong_gop, email_gui),
                    )
                    conn.commit()
            else:
                if req.mon_id is None:
                    raise HTTPException(status_code=400, detail="Thiếu mon_id để xóa.")
                cursor.execute("DELETE FROM dbo.MonAn WHERE Id = ?", (req.mon_id,))
                conn.commit()

        mark_email_seen(req.email_nhan, req.app_password, req.email_uid)
        return {"message": "Đã xác nhận yêu cầu và cập nhật cơ sở dữ liệu."}
    except HTTPException:
        raise
    except Exception as exc:
        raise HTTPException(status_code=500, detail=f"Xác nhận thất bại: {exc}") from exc


@app.post("/api/email/reject")
def reject_request(req: RejectRequest):
    try:
        mark_email_seen(req.email_nhan, req.app_password, req.email_uid)
        return {"message": "Đã từ chối yêu cầu và đánh dấu email đã đọc."}
    except Exception as exc:
        raise HTTPException(status_code=500, detail=f"Từ chối thất bại: {exc}") from exc


if __name__ == "__main__":
    uvicorn.run("main:app", host="127.0.0.1", port=5000, reload=False)
