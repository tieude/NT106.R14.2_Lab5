import base64
import email
import html
import imaplib
import mimetypes
import os
import re
import smtplib
import threading
from email.header import Header, decode_header
from email.mime.image import MIMEImage
from email.mime.multipart import MIMEMultipart
from email.mime.text import MIMEText
from email.utils import formataddr, parseaddr
from typing import Any, Callable

from db import email_message_id_exists, insert_dish_from_email

SMTP_HOST = "smtp.gmail.com"
SMTP_PORT = 587
IMAP_HOST = "imap.gmail.com"
IMAP_PORT = 993
IMAP_TIMEOUT_SECONDS = 15
MAX_EMAILS_PER_SCAN = 20

DEFAULT_ADMIN_EMAIL = "dongtrithien42@gmail.com"
DEFAULT_ADMIN_APP_PASSWORD = "hudszdgluajqpcup"
SUBJECT_ADD = "Đóng góp món ăn"
SUBJECT_DELETE = "Yêu cầu xóa món ăn"
_IMAP_SYNC_LOCK = threading.Lock()


def _load_dotenv_if_present() -> None:
    """Load key=value pairs from a local .env file into os.environ if not already set."""
    env_candidates = [
        os.path.join(os.path.dirname(__file__), ".env"),
        os.path.join(os.getcwd(), ".env"),
    ]
    for env_path in env_candidates:
        if not os.path.isfile(env_path):
            continue
        try:
            with open(env_path, "r", encoding="utf-8") as f:
                for raw_line in f:
                    line = raw_line.strip()
                    if not line or line.startswith("#") or "=" not in line:
                        continue
                    key, val = line.split("=", 1)
                    key = key.strip()
                    val = val.strip().strip('"').strip("'")
                    if key:
                        os.environ.setdefault(key, val)
        except OSError:
            pass


def get_admin_email() -> str:
    """Resolve the configured admin mailbox email from .env/environment or default."""
    _load_dotenv_if_present()
    return (
        os.getenv("IMAP_EMAIL", "").strip()
        or os.getenv("GMAIL_USER", "").strip()
        or DEFAULT_ADMIN_EMAIL
    )


def get_imap_credentials(
    email_nhan: str | None = None,
    app_password: str | None = None,
) -> tuple[str, str]:
    """Resolve IMAP credentials for admin mailbox from args or .env/environment."""
    _load_dotenv_if_present()
    resolved_email = (email_nhan or "").strip() or get_admin_email()
    resolved_password = (
        (app_password or "").strip()
        or os.getenv("IMAP_APP_PASSWORD", "").strip()
        or os.getenv("GMAIL_APP_PASSWORD", "").strip()
        or DEFAULT_ADMIN_APP_PASSWORD
    ).replace(" ", "")
    if not resolved_password:
        raise ValueError(
            "Thiếu mật khẩu ứng dụng IMAP (IMAP_APP_PASSWORD hoặc GMAIL_APP_PASSWORD)."
        )
    return resolved_email, resolved_password


def _decode_mime_words(value: str | None) -> str:
    """Decode RFC 2047 encoded header strings into a clean Unicode string."""
    if not value:
        return ""
    parts = decode_header(value)
    decoded: list[str] = []
    for part, charset in parts:
        if isinstance(part, bytes):
            enc = charset or "utf-8"
            try:
                decoded.append(part.decode(enc, errors="replace"))
            except LookupError:
                decoded.append(part.decode("utf-8", errors="replace"))
        else:
            decoded.append(part)
    return "".join(decoded).strip()


def _extract_body_text(msg: email.message.Message) -> str:
    """Extract plain text body from an email message."""
    if msg.is_multipart():
        html_fallback = ""
        for part in msg.walk():
            content_type = part.get_content_type()
            disposition = str(part.get("Content-Disposition") or "")
            if "attachment" in disposition.lower():
                continue
            payload = part.get_payload(decode=True)
            if payload is None:
                continue
            charset = part.get_content_charset() or "utf-8"
            try:
                text = payload.decode(charset, errors="replace")
            except LookupError:
                text = payload.decode("utf-8", errors="replace")

            if content_type == "text/plain":
                return text
            if content_type == "text/html" and not html_fallback:
                html_fallback = re.sub(r"<[^>]+>", "\n", text)
        return html_fallback

    payload = msg.get_payload(decode=True)
    if payload is None:
        raw = msg.get_payload()
        return raw if isinstance(raw, str) else ""
    charset = msg.get_content_charset() or "utf-8"
    try:
        return payload.decode(charset, errors="replace")
    except LookupError:
        return payload.decode("utf-8", errors="replace")


def send_contribution_email(
    email_gui: str,
    app_password: str,
    email_nhan: str,
    ho_ten: str,
    subject: str,
    body: str,
) -> None:
    """Send an email via Gmail SMTP with UTF-8 encoded From display name."""
    display_name = (ho_ten or "").strip() or "Người ẩn danh"
    recipient = (email_nhan or "").strip() or get_admin_email()

    msg = MIMEText(body, "plain", "utf-8")
    msg["From"] = formataddr((str(Header(display_name, "utf-8")), email_gui.strip()))
    msg["To"] = recipient
    msg["Subject"] = Header(subject, "utf-8")

    with smtplib.SMTP(SMTP_HOST, SMTP_PORT, timeout=20) as server:
        server.ehlo()
        server.starttls()
        server.ehlo()
        server.login(email_gui.strip(), app_password.strip())
        server.sendmail(email_gui.strip(), [recipient], msg.as_string())


def _is_http_url(value: str) -> bool:
    lowered = value.strip().lower()
    return lowered.startswith("http://") or lowered.startswith("https://")


def _build_image_html_and_part(hinh_anh: str | None, alt_text: str) -> tuple[str, MIMEImage | None]:
    """Return HTML snippet for dish image and optional inline MIMEImage part."""
    raw = (hinh_anh or "").strip()
    if not raw:
        return "", None

    escaped_alt = html.escape(alt_text or "Món ăn")
    if _is_http_url(raw):
        escaped_url = html.escape(raw, quote=True)
        snippet = f"""
        <div style="margin:16px 0;text-align:center;">
            <img src="{escaped_url}" alt="{escaped_alt}"
                 style="max-width:420px;max-height:300px;border-radius:8px;border:1px solid #ddd;object-fit:cover;" />
            <div style="margin-top:8px;font-size:13px;color:#555;">
                Nếu ảnh không hiển thị, <a href="{escaped_url}" target="_blank" style="color:#1976d2;">bấm vào đây để xem ảnh trực tiếp</a>
            </div>
        </div>
        """
        return snippet, None

    b64_match = re.match(r"^data:image/([a-zA-Z0-9.+-]+);base64,(.+)$", raw, re.DOTALL | re.IGNORECASE)
    if b64_match:
        try:
            subtype = b64_match.group(1).lower()
            if subtype == "jpg":
                subtype = "jpeg"
            img_bytes = base64.b64decode(b64_match.group(2).strip(), validate=False)
            img_part = MIMEImage(img_bytes, _subtype=subtype)
            img_part.add_header("Content-ID", "<dish_image>")
            img_part.add_header("Content-Disposition", "inline", filename=f"dish.{subtype}")
            snippet = f"""
            <div style="margin:16px 0;text-align:center;">
                <img src="cid:dish_image" alt="{escaped_alt}"
                     style="max-width:420px;max-height:300px;border-radius:8px;border:1px solid #ddd;object-fit:cover;" />
                <div style="margin-top:6px;font-size:12px;color:#666;">
                    Ảnh món ăn (đính kèm trực tiếp)
                </div>
            </div>
            """
            return snippet, img_part
        except Exception:
            pass

    if os.path.isfile(raw):
        try:
            with open(raw, "rb") as f:
                img_bytes = f.read()
            guessed_type, _ = mimetypes.guess_type(raw)
            subtype = "jpeg"
            if guessed_type and guessed_type.startswith("image/"):
                subtype = guessed_type.split("/", 1)[1]
            img_part = MIMEImage(img_bytes, _subtype=subtype)
            img_part.add_header("Content-ID", "<dish_image>")
            img_part.add_header("Content-Disposition", "inline", filename=os.path.basename(raw))
            snippet = f"""
            <div style="margin:16px 0;text-align:center;">
                <img src="cid:dish_image" alt="{escaped_alt}"
                     style="max-width:420px;max-height:300px;border-radius:8px;border:1px solid #ddd;object-fit:cover;" />
                <div style="margin-top:6px;font-size:12px;color:#666;">
                    Ảnh đính kèm từ máy: {html.escape(os.path.basename(raw))}
                </div>
            </div>
            """
            return snippet, img_part
        except OSError:
            pass

    escaped_path = html.escape(raw)
    return (
        f'<div style="margin:12px 0;padding:10px;background:#f8f9fa;border-radius:6px;font-size:13px;color:#555;">'
        f"Đường dẫn ảnh: <code>{escaped_path}</code></div>",
        None,
    )


def send_approval_html_email(
    email_gui: str,
    app_password: str,
    email_nhan: str,
    ho_ten: str,
    loai_yeu_cau: str,
    token: str,
    base_url: str,
    ten_mon: str | None = None,
    hinh_anh: str | None = None,
    mon_id: int | None = None,
) -> None:
    """Send an HTML approval email with inline/URL image preview and Approve/Reject links."""
    display_name = (ho_ten or "").strip() or "Người ẩn danh"
    recipient = (email_nhan or "").strip() or get_admin_email()
    sender = email_gui.strip()

    approve_url = f"{base_url.rstrip('/')}/approve?token={token}"
    reject_url = f"{base_url.rstrip('/')}/reject?token={token}"

    is_add = loai_yeu_cau.upper() == "ADD"
    subject = f"{SUBJECT_ADD}: {ten_mon}" if is_add and ten_mon else (SUBJECT_ADD if is_add else f"{SUBJECT_DELETE} (ID: {mon_id})")
    action_title = "YÊU CẦU ĐÓNG GÓP MÓN ĂN MỚI" if is_add else "YÊU CẦU XÓA MÓN ĂN"
    accent_color = "#2e7d32" if is_add else "#d32f2f"

    image_html, inline_img_part = _build_image_html_and_part(hinh_anh, ten_mon or "Món ăn")

    if is_add:
        detail_rows = f"""
        <tr><td style="padding:6px 10px;color:#555;width:140px;"><b>Tên món:</b></td>
            <td style="padding:6px 10px;color:#222;font-size:16px;"><b>{html.escape(ten_mon or "")}</b></td></tr>
        """
    else:
        detail_rows = f"""
        <tr><td style="padding:6px 10px;color:#555;width:140px;"><b>ID món cần xóa:</b></td>
            <td style="padding:6px 10px;color:#d32f2f;font-size:16px;"><b>#{mon_id}</b></td></tr>
        """
        if ten_mon:
            detail_rows += f"""
            <tr><td style="padding:6px 10px;color:#555;"><b>Tên món:</b></td>
                <td style="padding:6px 10px;color:#222;"><b>{html.escape(ten_mon)}</b></td></tr>
            """

    html_body = f"""<!DOCTYPE html>
<html lang="vi">
<head><meta charset="utf-8" /></head>
<body style="margin:0;padding:20px;background:#f4f6f9;font-family:Segoe UI,Arial,sans-serif;">
  <div style="max-width:600px;margin:0 auto;background:#ffffff;border-radius:10px;overflow:hidden;border:1px solid #e0e4ea;">
    <div style="background:{accent_color};color:#ffffff;padding:18px 24px;">
      <h2 style="margin:0;font-size:18px;">Hôm nay ăn gì? (Phiên bản 5)</h2>
      <p style="margin:4px 0 0;font-size:13px;opacity:0.92;">{action_title}</p>
    </div>
    <div style="padding:22px 24px;">
      <table style="width:100%;border-collapse:collapse;margin-bottom:12px;">
        {detail_rows}
        <tr><td style="padding:6px 10px;color:#555;"><b>Người gửi:</b></td>
            <td style="padding:6px 10px;color:#222;">{html.escape(display_name)} ({html.escape(sender)})</td></tr>
      </table>
      {image_html}
      <div style="margin-top:24px;text-align:center;">
        <a href="{html.escape(approve_url, quote=True)}"
           style="display:inline-block;padding:12px 26px;margin:6px;background:#2e7d32;color:#ffffff;text-decoration:none;border-radius:6px;font-weight:bold;font-size:14px;">
           &#10004; Xác nhận (Duyệt)
        </a>
        <a href="{html.escape(reject_url, quote=True)}"
           style="display:inline-block;padding:12px 26px;margin:6px;background:#d32f2f;color:#ffffff;text-decoration:none;border-radius:6px;font-weight:bold;font-size:14px;">
           &#10006; Từ chối
        </a>
      </div>
      <p style="margin-top:20px;font-size:12px;color:#888;text-align:center;">
        Bấm trực tiếp một trong hai nút trên để xử lý yêu cầu trong cơ sở dữ liệu HomNayAnGi_DB.
      </p>
    </div>
  </div>
</body>
</html>"""

    plain_body = (
        f"{action_title}\n"
        f"Người gửi: {display_name} ({sender})\n"
        + (f"Tên món: {ten_mon}\nẢnh: {hinh_anh}\n" if is_add else f"ID món cần xóa: {mon_id}\n")
        + f"\nXác nhận (Duyệt): {approve_url}\nTừ chối: {reject_url}\n"
    )

    root_msg = MIMEMultipart("related")
    root_msg["From"] = formataddr((str(Header(display_name, "utf-8")), sender))
    root_msg["To"] = recipient
    root_msg["Subject"] = Header(subject, "utf-8")

    alt_part = MIMEMultipart("alternative")
    alt_part.attach(MIMEText(plain_body, "plain", "utf-8"))
    alt_part.attach(MIMEText(html_body, "html", "utf-8"))
    root_msg.attach(alt_part)

    if inline_img_part is not None:
        root_msg.attach(inline_img_part)

    with smtplib.SMTP(SMTP_HOST, SMTP_PORT, timeout=20) as server:
        server.ehlo()
        server.starttls()
        server.ehlo()
        server.login(sender, app_password.strip())
        server.sendmail(sender, [recipient], root_msg.as_string())


def send_contribution_html_email(
    email_gui: str,
    app_password: str,
    email_nhan: str,
    ho_ten: str,
    ten_mon: str,
    hinh_anh: str,
) -> None:
    """Send an HTML contribution email (with plain-text 'ten_mon;hinh_anh' part) without approval links."""
    display_name = (ho_ten or "").strip() or "Người ẩn danh"
    recipient = (email_nhan or "").strip() or get_admin_email()
    sender = email_gui.strip()

    subject = f"{SUBJECT_ADD}: {ten_mon}"
    image_html, inline_img_part = _build_image_html_and_part(hinh_anh, ten_mon)

    html_body = f"""<!DOCTYPE html>
<html lang="vi">
<head><meta charset="utf-8" /></head>
<body style="margin:0;padding:20px;background:#f4f6f9;font-family:Segoe UI,Arial,sans-serif;">
  <div style="max-width:600px;margin:0 auto;background:#ffffff;border-radius:10px;overflow:hidden;border:1px solid #e0e4ea;">
    <div style="background:#2e7d32;color:#ffffff;padding:18px 24px;">
      <h2 style="margin:0;font-size:18px;">Hôm nay ăn gì? (Phiên bản 5)</h2>
      <p style="margin:4px 0 0;font-size:13px;opacity:0.92;">ĐÓNG GÓP MÓN ĂN MỚI</p>
    </div>
    <div style="padding:22px 24px;">
      <table style="width:100%;border-collapse:collapse;margin-bottom:12px;">
        <tr><td style="padding:6px 10px;color:#555;width:140px;"><b>Tên món:</b></td>
            <td style="padding:6px 10px;color:#222;font-size:16px;"><b>{html.escape(ten_mon)}</b></td></tr>
        <tr><td style="padding:6px 10px;color:#555;"><b>Người gửi:</b></td>
            <td style="padding:6px 10px;color:#222;">{html.escape(display_name)} ({html.escape(sender)})</td></tr>
      </table>
      {image_html}
    </div>
  </div>
</body>
</html>"""

    plain_body = f"{ten_mon};{hinh_anh}"

    root_msg = MIMEMultipart("related")
    root_msg["From"] = formataddr((str(Header(display_name, "utf-8")), sender))
    root_msg["To"] = recipient
    root_msg["Subject"] = Header(subject, "utf-8")

    alt_part = MIMEMultipart("alternative")
    alt_part.attach(MIMEText(plain_body, "plain", "utf-8"))
    alt_part.attach(MIMEText(html_body, "html", "utf-8"))
    root_msg.attach(alt_part)

    if inline_img_part is not None:
        root_msg.attach(inline_img_part)

    with smtplib.SMTP(SMTP_HOST, SMTP_PORT, timeout=20) as server:
        server.ehlo()
        server.starttls()
        server.ehlo()
        server.login(sender, app_password.strip())
        server.sendmail(sender, [recipient], root_msg.as_string())


def _is_app_subject(subject: str) -> str | None:
    """Return 'ADD' or 'DELETE' if subject matches app syntax, else None."""
    clean = (subject or "").strip()
    if clean == SUBJECT_ADD or clean.startswith(f"{SUBJECT_ADD}:"):
        return "ADD"
    if clean == SUBJECT_DELETE or clean.startswith(f"{SUBJECT_DELETE} ("):
        return "DELETE"
    return None


def _parse_add_dish_lines(body: str) -> list[tuple[str, str]]:
    """Parse valid 'ten_mon;hinh_anh' lines from contribution email body."""
    dishes: list[tuple[str, str]] = []
    for raw_line in body.splitlines():
        line = raw_line.strip()
        if not line or ";" not in line:
            continue
        ten_mon, hinh_anh = line.split(";", 1)
        ten_mon = ten_mon.strip()
        hinh_anh = hinh_anh.strip()
        if not ten_mon or not hinh_anh:
            continue
        dishes.append((ten_mon, hinh_anh))
    return dishes


def fetch_pending_requests(
    email_nhan: str | None = None,
    app_password: str | None = None,
    dish_exists_fn: Callable[[str], bool] | None = None,
) -> list[dict[str, Any]]:
    """Fetch UNSEEN contribution and deletion request emails without marking them read."""
    imap_email, imap_password = get_imap_credentials(email_nhan, app_password)
    results: list[dict[str, Any]] = []

    with _IMAP_SYNC_LOCK, imaplib.IMAP4_SSL(IMAP_HOST, IMAP_PORT, timeout=IMAP_TIMEOUT_SECONDS) as imap:
        imap.login(imap_email, imap_password)
        status, _ = imap.select("INBOX")
        if status != "OK":
            raise RuntimeError("Không thể mở hộp thư INBOX.")

        status, data = imap.uid("search", None, "UNSEEN")
        if status != "OK" or not data or not data[0]:
            return results

        uids = data[0].split()[-MAX_EMAILS_PER_SCAN:]
        for uid_bytes in uids:
            uid_str = uid_bytes.decode("ascii", errors="ignore")
            # Use BODY.PEEK[] so IMAP does NOT automatically mark the email as \Seen
            fetch_status, msg_data = imap.uid("fetch", uid_str, "(BODY.PEEK[])")
            if fetch_status != "OK" or not msg_data:
                continue

            raw_email = None
            for item in msg_data:
                if isinstance(item, tuple) and len(item) >= 2:
                    raw_email = item[1]
                    break
            if not raw_email:
                continue

            msg = email.message_from_bytes(raw_email)
            subject = _decode_mime_words(msg.get("Subject"))
            req_type = _is_app_subject(subject)
            if req_type is None:
                continue

            message_id = (msg.get("Message-ID") or "").strip()
            if message_id and email_message_id_exists(message_id):
                continue

            raw_name, sender_addr = parseaddr(msg.get("From") or "")
            nguoi_dong_gop = _decode_mime_words(raw_name) or "Người ẩn danh"
            email_gui = (sender_addr or "").strip()
            body = _extract_body_text(msg)

            if req_type == "ADD":
                for ten_mon, hinh_anh in _parse_add_dish_lines(body):
                    if dish_exists_fn and dish_exists_fn(ten_mon):
                        continue
                    results.append(
                        {
                            "email_uid": uid_str,
                            "message_id": message_id,
                            "loai_yeu_cau": "ADD",
                            "ten_mon": ten_mon,
                            "hinh_anh": hinh_anh,
                            "mon_id": None,
                            "nguoi_dong_gop": nguoi_dong_gop,
                            "email_gui": email_gui,
                        }
                    )
            elif req_type == "DELETE":
                for raw_line in body.splitlines():
                    token = raw_line.strip()
                    if not token:
                        continue
                    if token.isdigit():
                        results.append(
                            {
                                "email_uid": uid_str,
                                "message_id": message_id,
                                "loai_yeu_cau": "DELETE",
                                "ten_mon": None,
                                "hinh_anh": None,
                                "mon_id": int(token),
                                "nguoi_dong_gop": nguoi_dong_gop,
                                "email_gui": email_gui,
                            }
                        )
                        break

    return results


def _extract_raw_bytes(fetch_data: list[Any]) -> bytes | None:
    """Extract raw bytes payload from an imaplib uid fetch response."""
    for item in fetch_data:
        if isinstance(item, tuple) and len(item) >= 2 and isinstance(item[1], (bytes, bytearray)):
            return bytes(item[1])
    return None


def process_contribution_emails(
    email_nhan: str | None = None,
    app_password: str | None = None,
    lock_timeout: float = 3.0,
) -> dict[str, Any]:
    """Read up to 20 newest emails (ALL) from admin mailbox, pre-filter by Subject/Message-ID/From
    via BODY.PEEK[HEADER.FIELDS (SUBJECT MESSAGE-ID FROM)], insert new valid dishes into SQL Server,
    and mark \\Seen ONLY after DB insert succeeds.
    """
    imap_email, imap_password = get_imap_credentials(email_nhan, app_password)
    summary: dict[str, Any] = {
        "mailbox": imap_email,
        "inserted": 0,
        "skipped_duplicate": 0,
        "ignored_non_app": 0,
        "errors": 0,
    }

    acquired = _IMAP_SYNC_LOCK.acquire(timeout=lock_timeout)
    if not acquired:
        return summary

    try:
        with imaplib.IMAP4_SSL(IMAP_HOST, IMAP_PORT, timeout=IMAP_TIMEOUT_SECONDS) as imap:
            imap.login(imap_email, imap_password)
            status, _ = imap.select("INBOX")
            if status != "OK":
                raise RuntimeError("Không thể mở hộp thư INBOX.")

            status, data = imap.uid("search", None, "ALL")
            if status != "OK" or not data or not data[0]:
                return summary

            # Scan the 20 newest emails regardless of \Seen / UNSEEN status
            uids = data[0].split()[-MAX_EMAILS_PER_SCAN:]
            for uid_bytes in uids:
                uid_str = uid_bytes.decode("ascii", errors="ignore")

                # 1. Fetch only Subject, Message-ID & From headers first (without marking \Seen)
                hdr_status, hdr_data = imap.uid(
                    "fetch", uid_str, "(BODY.PEEK[HEADER.FIELDS (SUBJECT MESSAGE-ID FROM)])"
                )
                if hdr_status != "OK" or not hdr_data:
                    continue

                raw_headers = _extract_raw_bytes(hdr_data)
                if not raw_headers:
                    continue

                hdr_msg = email.message_from_bytes(raw_headers)
                subject = _decode_mime_words(hdr_msg.get("Subject"))
                if SUBJECT_ADD not in subject:
                    summary["ignored_non_app"] += 1
                    continue

                message_id = (hdr_msg.get("Message-ID") or "").strip()
                try:
                    if message_id and email_message_id_exists(message_id):
                        summary["skipped_duplicate"] += 1
                        continue
                except Exception as exc:
                    print(f"[IMAP DB Check Error] {exc}", flush=True)
                    summary["errors"] += 1
                    continue

                # 2. Only fetch full BODY.PEEK[] for matching Subject & unseen Message-ID
                fetch_status, msg_data = imap.uid("fetch", uid_str, "(BODY.PEEK[])")
                if fetch_status != "OK" or not msg_data:
                    continue

                raw_email = _extract_raw_bytes(msg_data)
                if not raw_email:
                    continue

                msg = email.message_from_bytes(raw_email)
                body = _extract_body_text(msg)
                dishes = _parse_add_dish_lines(body)
                if not dishes:
                    # Wrong syntax -> ignore and leave \Seen state unchanged
                    summary["ignored_non_app"] += 1
                    continue

                if not message_id:
                    message_id = (msg.get("Message-ID") or "").strip()

                from_header = hdr_msg.get("From") or msg.get("From") or ""
                raw_name, sender_addr = parseaddr(from_header)
                nguoi_dong_gop = _decode_mime_words(raw_name) or "Người ẩn danh"
                email_gui = (sender_addr or "").strip() or None

                try:
                    if message_id and email_message_id_exists(message_id):
                        summary["skipped_duplicate"] += 1
                        continue

                    inserted_any = False
                    for ten_mon, hinh_anh in dishes:
                        if insert_dish_from_email(
                            ten_mon=ten_mon,
                            hinh_anh=hinh_anh,
                            nguoi_dong_gop=nguoi_dong_gop,
                            email_gui=email_gui,
                            email_message_id=message_id,
                        ):
                            summary["inserted"] += 1
                            inserted_any = True
                        else:
                            summary["skipped_duplicate"] += 1

                    # Mark \Seen ONLY AFTER SQL Server INSERT succeeds
                    if inserted_any:
                        store_status, _ = imap.uid("store", uid_str, "+FLAGS", r"(\Seen)")
                        if store_status != "OK":
                            raise RuntimeError(f"Không thể đánh dấu đã đọc cho email UID {uid_str}.")
                except Exception as exc:
                    print(f"[IMAP Insert Error] UID={uid_str}: {exc}", flush=True)
                    summary["errors"] += 1
    finally:
        _IMAP_SYNC_LOCK.release()

    return summary


def mark_email_seen(
    email_nhan: str | None,
    app_password: str | None,
    email_uid: str,
) -> None:
    """Mark an email UID as \\Seen on Gmail IMAP."""
    imap_email, imap_password = get_imap_credentials(email_nhan, app_password)
    with _IMAP_SYNC_LOCK, imaplib.IMAP4_SSL(IMAP_HOST, IMAP_PORT, timeout=IMAP_TIMEOUT_SECONDS) as imap:
        imap.login(imap_email, imap_password)
        status, _ = imap.select("INBOX")
        if status != "OK":
            raise RuntimeError("Không thể mở hộp thư INBOX.")
        store_status, _ = imap.uid("store", str(email_uid), "+FLAGS", r"(\Seen)")
        if store_status != "OK":
            raise RuntimeError(f"Không thể đánh dấu đã đọc cho email UID {email_uid}.")
