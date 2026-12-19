import os
import pyodbc


def get_connection() -> pyodbc.Connection:
    """Create and return a SQL Server connection to HomNayAnGi_DB."""
    server = os.getenv("DB_SERVER", "localhost")
    database = os.getenv("DB_NAME", "HomNayAnGi_DB")

    drivers = [d for d in pyodbc.drivers() if "SQL Server" in d]
    preferred = [
        "ODBC Driver 18 for SQL Server",
        "ODBC Driver 17 for SQL Server",
        "SQL Server",
    ]
    driver = next((d for d in preferred if d in drivers), drivers[0] if drivers else "ODBC Driver 17 for SQL Server")

    conn_str = (
        f"DRIVER={{{driver}}};"
        f"SERVER={server};"
        f"DATABASE={database};"
        "Trusted_Connection=yes;"
        "TrustServerCertificate=yes;"
    )
    return pyodbc.connect(conn_str, timeout=5)


def ensure_tables_exist() -> None:
    """Create MonAn and YeuCauChoDuyet in HomNayAnGi_DB if they do not exist."""
    with get_connection() as conn:
        cursor = conn.cursor()
        cursor.execute(
            """
            IF OBJECT_ID(N'dbo.MonAn', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.MonAn (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    TenMon NVARCHAR(200) NOT NULL,
                    HinhAnh NVARCHAR(MAX) NOT NULL,
                    NguoiDongGop NVARCHAR(150) NOT NULL DEFAULT N'Người ẩn danh',
                    EmailNguoiGui NVARCHAR(150) NULL,
                    EmailMessageId NVARCHAR(255) NULL,
                    NgayTao DATETIME NOT NULL DEFAULT GETDATE()
                );
            END
            """
        )
        cursor.execute(
            """
            IF OBJECT_ID(N'dbo.YeuCauChoDuyet', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.YeuCauChoDuyet (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Token NVARCHAR(100) NOT NULL UNIQUE,
                    LoaiYeuCau NVARCHAR(20) NOT NULL,
                    TenMon NVARCHAR(200) NULL,
                    HinhAnh NVARCHAR(MAX) NULL,
                    NguoiDongGop NVARCHAR(150) NULL,
                    MonAnID INT NULL,
                    EmailNguoiGui NVARCHAR(150) NULL,
                    TrangThai NVARCHAR(20) NOT NULL DEFAULT N'PENDING',
                    NgayTao DATETIME NOT NULL DEFAULT GETDATE()
                );
            END
            """
        )
        cursor.execute(
            """
            IF EXISTS (
                SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_SCHEMA = N'dbo' AND TABLE_NAME = N'MonAn'
                  AND COLUMN_NAME = N'HinhAnh' AND CHARACTER_MAXIMUM_LENGTH <> -1
            )
            BEGIN
                ALTER TABLE dbo.MonAn ALTER COLUMN HinhAnh NVARCHAR(MAX) NOT NULL;
            END
            """
        )
        cursor.execute(
            """
            IF EXISTS (
                SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_SCHEMA = N'dbo' AND TABLE_NAME = N'YeuCauChoDuyet'
                  AND COLUMN_NAME = N'HinhAnh' AND CHARACTER_MAXIMUM_LENGTH <> -1
            )
            BEGIN
                ALTER TABLE dbo.YeuCauChoDuyet ALTER COLUMN HinhAnh NVARCHAR(MAX) NULL;
            END
            """
        )
        cursor.execute(
            """
            IF NOT EXISTS (
                SELECT 1 FROM INFORMATION_SCHEMA.COLUMNS
                WHERE TABLE_SCHEMA = N'dbo' AND TABLE_NAME = N'MonAn'
                  AND COLUMN_NAME = N'EmailMessageId'
            )
            BEGIN
                ALTER TABLE dbo.MonAn ADD EmailMessageId NVARCHAR(255) NULL;
            END
            """
        )
        conn.commit()


def email_message_id_exists(message_id: str) -> bool:
    """Return True if an EmailMessageId already exists in dbo.MonAn."""
    cleaned = (message_id or "").strip()
    if not cleaned:
        return False
    with get_connection() as conn:
        cursor = conn.cursor()
        cursor.execute(
            "SELECT TOP 1 1 FROM dbo.MonAn WHERE EmailMessageId = ?",
            (cleaned,),
        )
        return cursor.fetchone() is not None


def insert_dish_from_email(
    ten_mon: str,
    hinh_anh: str,
    nguoi_dong_gop: str,
    email_gui: str | None,
    email_message_id: str | None,
) -> bool:
    """Insert a dish into dbo.MonAn if not duplicate by EmailMessageId or TenMon.

    Returns True if a new row was inserted, False if it was skipped as duplicate.
    """
    clean_name = ten_mon.strip()
    clean_img = hinh_anh.strip()
    clean_msg_id = (email_message_id or "").strip() or None
    clean_contributor = (nguoi_dong_gop or "").strip() or "Người ẩn danh"
    clean_sender = (email_gui or "").strip() or None

    with get_connection() as conn:
        cursor = conn.cursor()
        if clean_msg_id:
            cursor.execute(
                "SELECT TOP 1 1 FROM dbo.MonAn WHERE EmailMessageId = ?",
                (clean_msg_id,),
            )
            if cursor.fetchone() is not None:
                return False

        cursor.execute(
            "SELECT TOP 1 1 FROM dbo.MonAn WHERE LOWER(LTRIM(RTRIM(TenMon))) = LOWER(LTRIM(RTRIM(?)))",
            (clean_name,),
        )
        if cursor.fetchone() is not None:
            return False

        cursor.execute(
            """
            INSERT INTO dbo.MonAn (TenMon, HinhAnh, NguoiDongGop, EmailNguoiGui, EmailMessageId)
            VALUES (?, ?, ?, ?, ?)
            """,
            (clean_name, clean_img, clean_contributor, clean_sender, clean_msg_id),
        )
        conn.commit()
        return True
