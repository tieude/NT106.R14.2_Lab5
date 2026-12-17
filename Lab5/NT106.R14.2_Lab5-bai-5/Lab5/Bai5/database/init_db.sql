-- Tạo database HomNayAnGi_DB nếu chưa tồn tại
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = N'HomNayAnGi_DB')
BEGIN
    CREATE DATABASE HomNayAnGi_DB;
END
GO

USE HomNayAnGi_DB;
GO

-- Tạo bảng MonAn nếu chưa tồn tại
IF OBJECT_ID(N'dbo.MonAn', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MonAn (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        TenMon NVARCHAR(200) NOT NULL,
        HinhAnh NVARCHAR(MAX) NOT NULL,
        NguoiDongGop NVARCHAR(150) NOT NULL DEFAULT N'Người ẩn danh',
        EmailNguoiGui NVARCHAR(150) NULL,
        NgayTao DATETIME NOT NULL DEFAULT GETDATE()
    );
END
GO

-- Chèn 5 món ăn Việt Nam mẫu nếu bảng đang trống
IF NOT EXISTS (SELECT 1 FROM dbo.MonAn)
BEGIN
    INSERT INTO dbo.MonAn (TenMon, HinhAnh, NguoiDongGop, EmailNguoiGui)
    VALUES
        (N'Phở Bò Hà Nội', N'https://upload.wikimedia.org/wikipedia/commons/thumb/5/53/Pho-Beef-Noodles-2008.jpg/800px-Pho-Beef-Noodles-2008.jpg', N'Nguyễn Văn An', N'an.nguyen@example.com'),
        (N'Bún Chả Hà Nội', N'https://upload.wikimedia.org/wikipedia/commons/thumb/4/4e/Bun_cha_in_Hanoi.jpg/800px-Bun_cha_in_Hanoi.jpg', N'Trần Thị Bình', N'binh.tran@example.com'),
        (N'Cơm Tấm Sườn Bì Chả', N'https://upload.wikimedia.org/wikipedia/commons/thumb/b/b0/C%C6%A1m_T%E1%BA%A5m%2C_Da_Nang%2C_Vietnam.jpg/800px-C%C6%A1m_T%E1%BA%A5m%2C_Da_Nang%2C_Vietnam.jpg', N'Lê Hoàng Cường', N'cuong.le@example.com'),
        (N'Bánh Mì Thịt Nguội', N'https://upload.wikimedia.org/wikipedia/commons/thumb/0/0c/B%C3%A1nh_m%C3%AC_th%E1%BB%8Bt_n%C6%B0%E1%BB%9Bng.png/800px-B%C3%A1nh_m%C3%AC_th%E1%BB%8Bt_n%C6%B0%E1%BB%9Bng.png', N'Phạm Minh Dũng', N'dung.pham@example.com'),
        (N'Bún Bò Huế', N'https://upload.wikimedia.org/wikipedia/commons/thumb/0/00/Bun-bo-Hue-from-Huong-Giang-2011.jpg/800px-Bun-bo-Hue-from-Huong-Giang-2011.jpg', N'Người ẩn danh', NULL);
END
GO

SELECT Id, TenMon, HinhAnh, NguoiDongGop, EmailNguoiGui, NgayTao FROM dbo.MonAn;
GO
