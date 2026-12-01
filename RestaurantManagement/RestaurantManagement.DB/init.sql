IF DB_ID(N'RestaurantManagement') IS NULL
BEGIN
    EXEC(N'CREATE DATABASE RestaurantManagement');
END;
GO

USE RestaurantManagement;
GO

SET ANSI_NULLS ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET QUOTED_IDENTIFIER ON;
SET NUMERIC_ROUNDABORT OFF;
GO

-- Bảng tương thích với chức năng đăng nhập đang có trong ứng dụng.
IF OBJECT_ID(N'dbo.Managers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Managers
    (
        Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Managers PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL,
        FullName NVARCHAR(100) NOT NULL,
        Role NVARCHAR(30) NOT NULL,
        PasswordHash VARBINARY(32) NOT NULL,
        PasswordSalt VARBINARY(16) NOT NULL,
        IsActive BIT NOT NULL CONSTRAINT DF_Managers_IsActive DEFAULT (1),
        CreatedAt DATETIME2(0) NOT NULL CONSTRAINT DF_Managers_CreatedAt DEFAULT (SYSUTCDATETIME()),
        CONSTRAINT UQ_Managers_Username UNIQUE (Username)
    );
END;
GO

IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.TaiKhoan
    (
        MaTaiKhoan NVARCHAR(20) NOT NULL CONSTRAINT PK_TaiKhoan PRIMARY KEY,
        TenDangNhap NVARCHAR(50) NOT NULL,
        MatKhauHash NVARCHAR(255) NOT NULL,
        VaiTro NVARCHAR(30) NOT NULL,
        CONSTRAINT UQ_TaiKhoan_TenDangNhap UNIQUE (TenDangNhap)
    );
END;
GO

IF OBJECT_ID(N'dbo.NhanVien', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.NhanVien
    (
        MaNhanVien INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_NhanVien PRIMARY KEY,
        TenNhanVien NVARCHAR(100) NOT NULL,
        ChucVu NVARCHAR(50) NOT NULL,
        NgaySinh DATE NULL,
        GioiTinh NVARCHAR(20) NULL,
        SoDienThoai NVARCHAR(20) NULL,
        DiaChi NVARCHAR(250) NULL,
        Email NVARCHAR(254) NULL,
        NgayVaoLam DATE NOT NULL,
        PhanCong NVARCHAR(100) NULL,
        TrangThaiLamViec NVARCHAR(30) NOT NULL,
        MaTaiKhoan NVARCHAR(20) NULL,
        TaiKhoanNganHang NVARCHAR(50) NULL,
        SoCCCD NVARCHAR(20) NULL,
        CONSTRAINT FK_NhanVien_TaiKhoan
            FOREIGN KEY (MaTaiKhoan) REFERENCES dbo.TaiKhoan(MaTaiKhoan)
    );
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'dbo.NhanVien')
      AND name = N'UX_NhanVien_MaTaiKhoan'
)
BEGIN
    CREATE UNIQUE INDEX UX_NhanVien_MaTaiKhoan
        ON dbo.NhanVien(MaTaiKhoan)
        WHERE MaTaiKhoan IS NOT NULL;
END;
GO

IF OBJECT_ID(N'dbo.BanAn', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BanAn
    (
        MaBan NVARCHAR(20) NOT NULL CONSTRAINT PK_BanAn PRIMARY KEY,
        KhuVuc NVARCHAR(50) NOT NULL,
        SucChua INT NOT NULL,
        TrangThaiBan NVARCHAR(30) NOT NULL,
        CONSTRAINT CK_BanAn_SucChua CHECK (SucChua > 0)
    );
END;
GO

IF NOT EXISTS
(
    SELECT 1
    FROM sys.check_constraints
    WHERE parent_object_id = OBJECT_ID(N'dbo.BanAn')
      AND name = N'CK_BanAn_SucChua'
)
BEGIN
    IF EXISTS (SELECT 1 FROM dbo.BanAn WHERE SucChua <= 0)
    BEGIN
        THROW 50001, 'BanAn contains non-positive capacity values; correct them before adding CK_BanAn_SucChua.', 1;
    END;

    ALTER TABLE dbo.BanAn
        ADD CONSTRAINT CK_BanAn_SucChua CHECK (SucChua > 0);
END;
GO

IF OBJECT_ID(N'dbo.KhachHang', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.KhachHang
    (
        MaKhachHang INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_KhachHang PRIMARY KEY,
        HoTen NVARCHAR(100) NOT NULL,
        SoDienThoai NVARCHAR(20) NOT NULL,
        DiaChi NVARCHAR(250) NULL,
        Email NVARCHAR(254) NULL,
        NgaySinh DATE NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.DanhMuc', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DanhMuc
    (
        MaDanhMuc NVARCHAR(20) NOT NULL CONSTRAINT PK_DanhMuc PRIMARY KEY,
        TenDanhMuc NVARCHAR(100) NOT NULL,
        MoTa NVARCHAR(500) NULL
    );
END;
GO

IF OBJECT_ID(N'dbo.ThucDon', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ThucDon
    (
        MaMon NVARCHAR(20) NOT NULL CONSTRAINT PK_ThucDon PRIMARY KEY,
        TenMon NVARCHAR(100) NOT NULL,
        GiaBan DECIMAL(18,2) NOT NULL,
        MaDanhMuc NVARCHAR(20) NOT NULL,
        TrangThai NVARCHAR(30) NOT NULL,
        CONSTRAINT CK_ThucDon_GiaBan CHECK (GiaBan >= 0),
        CONSTRAINT FK_ThucDon_DanhMuc
            FOREIGN KEY (MaDanhMuc) REFERENCES dbo.DanhMuc(MaDanhMuc)
    );
END;
GO

IF OBJECT_ID(N'dbo.DonDatBan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DonDatBan
    (
        MaDonBan NVARCHAR(20) NOT NULL CONSTRAINT PK_DonDatBan PRIMARY KEY,
        HoTenKhachHang NVARCHAR(100) NOT NULL,
        SoDienThoai NVARCHAR(20) NOT NULL,
        MaKhachHang INT NOT NULL,
        ThoiGianDat DATETIME2(0) NOT NULL,
        ThoiGianDen DATETIME2(0) NOT NULL,
        SoKhach INT NOT NULL,
        MaBan NVARCHAR(20) NULL,
        GhiChu NVARCHAR(500) NULL,
        TrangThaiDon NVARCHAR(30) NOT NULL,
        CONSTRAINT CK_DonDatBan_SoKhach CHECK (SoKhach > 0),
        CONSTRAINT CK_DonDatBan_ThoiGian CHECK (ThoiGianDen >= ThoiGianDat),
        CONSTRAINT FK_DonDatBan_KhachHang
            FOREIGN KEY (MaKhachHang) REFERENCES dbo.KhachHang(MaKhachHang),
        CONSTRAINT FK_DonDatBan_BanAn
            FOREIGN KEY (MaBan) REFERENCES dbo.BanAn(MaBan)
    );
END;
GO

IF OBJECT_ID(N'dbo.GoiMon', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.GoiMon
    (
        MaYeuCau NVARCHAR(20) NOT NULL CONSTRAINT PK_GoiMon PRIMARY KEY,
        MaBan NVARCHAR(20) NOT NULL,
        MaKhachHang INT NOT NULL,
        ThoiGianYeuCau DATETIME2(0) NOT NULL,
        TrangThai NVARCHAR(30) NOT NULL,
        CONSTRAINT FK_GoiMon_BanAn
            FOREIGN KEY (MaBan) REFERENCES dbo.BanAn(MaBan),
        CONSTRAINT FK_GoiMon_KhachHang
            FOREIGN KEY (MaKhachHang) REFERENCES dbo.KhachHang(MaKhachHang)
    );
END;
GO

IF OBJECT_ID(N'dbo.ThanhToan', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ThanhToan
    (
        MaHoaDon NVARCHAR(20) NOT NULL CONSTRAINT PK_ThanhToan PRIMARY KEY,
        MaBan NVARCHAR(20) NOT NULL,
        TongTien DECIMAL(18,2) NOT NULL,
        ThoiGian DATETIME2(0) NOT NULL,
        ThueGTGT DECIMAL(18,2) NOT NULL,
        PhuongThuc NVARCHAR(30) NOT NULL,
        TrangThai NVARCHAR(30) NOT NULL,
        CONSTRAINT CK_ThanhToan_TongTien CHECK (TongTien >= 0),
        CONSTRAINT CK_ThanhToan_ThueGTGT CHECK (ThueGTGT >= 0),
        CONSTRAINT FK_ThanhToan_BanAn
            FOREIGN KEY (MaBan) REFERENCES dbo.BanAn(MaBan)
    );
END;
GO

IF OBJECT_ID(N'dbo.ChiTietGoiMon', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ChiTietGoiMon
    (
        MaYeuCau NVARCHAR(20) NOT NULL,
        MaMon NVARCHAR(20) NOT NULL,
        SoLuong INT NOT NULL,
        DonGia DECIMAL(18,2) NOT NULL,
        GhiChu NVARCHAR(500) NULL,
        TrangThai NVARCHAR(30) NOT NULL,
        CONSTRAINT PK_ChiTietGoiMon PRIMARY KEY (MaYeuCau, MaMon),
        CONSTRAINT CK_ChiTietGoiMon_SoLuong CHECK (SoLuong > 0),
        CONSTRAINT CK_ChiTietGoiMon_DonGia CHECK (DonGia >= 0),
        CONSTRAINT FK_ChiTietGoiMon_GoiMon
            FOREIGN KEY (MaYeuCau) REFERENCES dbo.GoiMon(MaYeuCau),
        CONSTRAINT FK_ChiTietGoiMon_ThucDon
            FOREIGN KEY (MaMon) REFERENCES dbo.ThucDon(MaMon)
    );
END;
GO

IF OBJECT_ID(N'dbo.BaoCaoThongKe', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BaoCaoThongKe
    (
        MaBaoCao INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_BaoCaoThongKe PRIMARY KEY,
        LoaiBaoCao NVARCHAR(50) NOT NULL,
        TuNgay DATE NOT NULL,
        DenNgay DATE NOT NULL,
        NgayLap DATE NOT NULL,
        MaNguoiLap INT NOT NULL,
        NoiDung NVARCHAR(MAX) NULL,
        CONSTRAINT CK_BaoCaoThongKe_KhoangNgay CHECK (DenNgay >= TuNgay),
        CONSTRAINT FK_BaoCaoThongKe_NhanVien
            FOREIGN KEY (MaNguoiLap) REFERENCES dbo.NhanVien(MaNhanVien)
    );
END;
GO

IF OBJECT_ID(N'dbo.BangLuong', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.BangLuong
    (
        MaBangLuong INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_BangLuong PRIMARY KEY,
        MaNhanVien INT NOT NULL,
        Thang INT NOT NULL,
        Nam INT NOT NULL,
        LuongCoBan DECIMAL(18,2) NOT NULL,
        SoNgayCong DECIMAL(6,2) NOT NULL,
        SoGioTangCa DECIMAL(6,2) NOT NULL,
        PhuCap DECIMAL(18,2) NOT NULL CONSTRAINT DF_BangLuong_PhuCap DEFAULT (0),
        TienThuong DECIMAL(18,2) NOT NULL CONSTRAINT DF_BangLuong_TienThuong DEFAULT (0),
        BacThem DECIMAL(18,2) NOT NULL CONSTRAINT DF_BangLuong_BacThem DEFAULT (0),
        LuongThucNhan DECIMAL(18,2) NOT NULL,
        TrangThai NVARCHAR(30) NOT NULL,
        CONSTRAINT CK_BangLuong_Thang CHECK (Thang BETWEEN 1 AND 12),
        CONSTRAINT CK_BangLuong_GiaTri CHECK
            (LuongCoBan >= 0 AND SoNgayCong >= 0 AND SoGioTangCa >= 0
             AND PhuCap >= 0 AND TienThuong >= 0 AND BacThem >= 0 AND LuongThucNhan >= 0),
        CONSTRAINT UQ_BangLuong_NhanVien_Thang_Nam UNIQUE (MaNhanVien, Thang, Nam),
        CONSTRAINT FK_BangLuong_NhanVien
            FOREIGN KEY (MaNhanVien) REFERENCES dbo.NhanVien(MaNhanVien)
    );
END;
GO

IF OBJECT_ID(N'dbo.CongViec', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CongViec
    (
        MaCongViec INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_CongViec PRIMARY KEY,
        TenCongViec NVARCHAR(150) NOT NULL,
        MoTa NVARCHAR(500) NULL,
        NgayBatDau DATE NOT NULL,
        HanHoanThanh DATE NULL,
        MaNhanVien INT NOT NULL,
        TrangThai NVARCHAR(30) NOT NULL,
        TienDo INT NOT NULL CONSTRAINT DF_CongViec_TienDo DEFAULT (0),
        GhiChu NVARCHAR(500) NULL,
        CONSTRAINT CK_CongViec_TienDo CHECK (TienDo BETWEEN 0 AND 100),
        CONSTRAINT CK_CongViec_HanHoanThanh
            CHECK (HanHoanThanh IS NULL OR HanHoanThanh >= NgayBatDau),
        CONSTRAINT FK_CongViec_NhanVien
            FOREIGN KEY (MaNhanVien) REFERENCES dbo.NhanVien(MaNhanVien)
    );
END;
GO

IF OBJECT_ID(N'dbo.NguyenLieu', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.NguyenLieu
    (
        MaNguyenLieu INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_NguyenLieu PRIMARY KEY,
        TenNguyenLieu NVARCHAR(100) NOT NULL,
        DonViTinh NVARCHAR(30) NOT NULL,
        SoLuongTon DECIMAL(18,3) NOT NULL,
        DonGia DECIMAL(18,2) NOT NULL,
        NhaCungCap NVARCHAR(150) NULL,
        NgayNhap DATE NOT NULL,
        HanSuDung DATE NULL,
        TrangThai NVARCHAR(30) NOT NULL,
        CONSTRAINT CK_NguyenLieu_SoLuongTon CHECK (SoLuongTon >= 0),
        CONSTRAINT CK_NguyenLieu_DonGia CHECK (DonGia >= 0),
        CONSTRAINT CK_NguyenLieu_HanSuDung
            CHECK (HanSuDung IS NULL OR HanSuDung >= NgayNhap)
    );
END;
GO

IF OBJECT_ID(N'dbo.CheBien', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.CheBien
    (
        MaCheBien NVARCHAR(20) NOT NULL CONSTRAINT PK_CheBien PRIMARY KEY,
        MaThucDon NVARCHAR(20) NOT NULL,
        MaMon NVARCHAR(20) NOT NULL,
        SoLuong INT NOT NULL,
        ThoiGianCheBien DATETIME2(0) NOT NULL,
        TrangThai NVARCHAR(30) NOT NULL,
        MaNhanVien INT NOT NULL,
        ThoiGianHoanThanh DATETIME2(0) NULL,
        CONSTRAINT CK_CheBien_SoLuong CHECK (SoLuong > 0),
        CONSTRAINT CK_CheBien_ThoiGianHoanThanh
            CHECK (ThoiGianHoanThanh IS NULL OR ThoiGianHoanThanh >= ThoiGianCheBien),
        CONSTRAINT FK_CheBien_ChiTietGoiMon
            FOREIGN KEY (MaThucDon, MaMon)
            REFERENCES dbo.ChiTietGoiMon(MaYeuCau, MaMon),
        CONSTRAINT FK_CheBien_NhanVien
            FOREIGN KEY (MaNhanVien) REFERENCES dbo.NhanVien(MaNhanVien)
    );
END;
GO
