CREATE DATABASE QLYDOAN;
GO

USE QLYDOAN;
GO

CREATE TABLE NhanVien
(
    MaNV NVARCHAR(50) PRIMARY KEY,
    HoTen NVARCHAR(50) NOT NULL,
    NgaySinh DATE NOT NULL,
    DiaChi NVARCHAR(50) NOT NULL,
    DienThoai NVARCHAR(50) NOT NULL
);
GO

CREATE TABLE DatMonAn
(
    STT NVARCHAR(50) PRIMARY KEY,
    MaMon NVARCHAR(50) NOT NULL,
    SoLuong INT NOT NULL,
    MaBan NVARCHAR(50) NOT NULL
);
GO

CREATE TABLE MonAn
(
    MaMon NVARCHAR(50) PRIMARY KEY,
    TenMon NVARCHAR(50) NOT NULL,
    DonGia INT NOT NULL
);
GO

CREATE TABLE Account
(
    NguoiDung NVARCHAR(50) PRIMARY KEY,
    MatKhau NVARCHAR(50) NOT NULL
);
GO

INSERT INTO NhanVien VALUES
(N'NV01', N'Nguyễn Văn An', '2000-05-10', N'Quy Nhơn', N'0905123456'),
(N'NV02', N'Trần Thị Bình', '1999-08-21', N'Đà Nẵng', N'0911222333'),
(N'NV03', N'Lê Hoàng Nam', '2001-01-15', N'Hồ Chí Minh', N'0988777666'),
(N'NV04', N'Phạm Minh Khoa', '1998-11-30', N'Hà Nội', N'0977555444'),
(N'NV05', N'Võ Thị Lan', '2002-03-25', N'Quảng Ngãi', N'0966333222');
GO

INSERT INTO Account VALUES
(N'admin', N'123'),
(N'manager', N'456'),
(N'user1', N'111'),
(N'user2', N'222'),
(N'staff', N'333');
GO

INSERT INTO MonAn VALUES
(N'MA01', N'Cơm chiên', 30000),
(N'MA02', N'Mì xào', 35000),
(N'MA03', N'Phở bò', 40000),
(N'MA04', N'Bún thịt nướng', 35000),
(N'MA05', N'Nước cam', 20000);
GO

INSERT INTO DatMonAn VALUES
(N'1', N'MA01', 2, N'B01'),
(N'2', N'MA02', 1, N'B02'),
(N'3', N'MA03', 3, N'B03');
GO
