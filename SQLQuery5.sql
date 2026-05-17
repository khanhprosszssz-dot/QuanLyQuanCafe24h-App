IF DB_ID(N'QuanLyCafe') IS NULL
BEGIN
    CREATE DATABASE QuanLyCafe;
END
GO

USE QuanLyCafe;
GO

IF OBJECT_ID('InvoiceDetails', 'U') IS NOT NULL DROP TABLE InvoiceDetails;
IF OBJECT_ID('Invoices', 'U') IS NOT NULL DROP TABLE Invoices;
IF OBJECT_ID('Products', 'U') IS NOT NULL DROP TABLE Products;
GO

CREATE TABLE Products
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(100) NOT NULL,
    Price INT NOT NULL,
    Category NVARCHAR(50) NOT NULL,
    [Image] NVARCHAR(255) NULL
);
GO

CREATE TABLE Invoices
(
    InvoiceId INT IDENTITY(1,1) PRIMARY KEY,
    TableName NVARCHAR(50) NOT NULL,
    CreatedDate DATETIME NOT NULL,
    SubTotal DECIMAL(18,0) NOT NULL,
    ServiceFee DECIMAL(18,0) NOT NULL,
    Tax DECIMAL(18,0) NOT NULL,
    Discount DECIMAL(18,0) NOT NULL,
    TotalAmount DECIMAL(18,0) NOT NULL
);
GO

CREATE TABLE InvoiceDetails
(
    DetailId INT IDENTITY(1,1) PRIMARY KEY,
    InvoiceId INT NOT NULL,
    ProductName NVARCHAR(100) NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(18,0) NOT NULL,
    LineTotal DECIMAL(18,0) NOT NULL,
    FOREIGN KEY (InvoiceId) REFERENCES Invoices(InvoiceId)
);
GO

INSERT INTO Products (Name, Price, Category, [Image]) VALUES
(N'Cafe đen', 15000, N'Cafe', N'Images\cafeden.jpg'),
(N'Cafe sữa', 20000, N'Cafe', N'Images\cafesua.jpg'),
(N'Bạc xỉu', 22000, N'Cafe', N'Images\bacxiu.jpg'),
(N'Cafe muối', 25000, N'Cafe', N'Images\cafemuoi.jpg'),
(N'Cafe dừa', 28000, N'Cafe', N'Images\cafedua.jpg'),
(N'Americano', 30000, N'Cafe', N'Images\americano.jpg'),
(N'Latte', 35000, N'Cafe', N'Images\latte.jpg'),
(N'Cappuccino', 35000, N'Cafe', N'Images\cappuccino.jpg'),
(N'Espresso', 28000, N'Cafe', N'Images\espresso.jpg'),
(N'Mocha', 38000, N'Cafe', N'Images\mocha.jpg'),

(N'Trà đào', 25000, N'Trà', N'Images\tradao.jpg'),
(N'Trà chanh', 17000, N'Trà', N'Images\trachanh.jpg'),
(N'Trà vải', 23000, N'Trà', N'Images\travai.jpg'),
(N'Trà tắc', 18000, N'Trà', N'Images\tratac.jpg'),
(N'Trà sữa truyền thống', 28000, N'Trà', N'Images\trasuatruyenthong.jpg'),
(N'Trà sữa thái xanh', 30000, N'Trà', N'Images\trasuathaixanh.jpg'),
(N'Trà sữa socola', 32000, N'Trà', N'Images\trasuasocola.jpg'),
(N'Trà sữa matcha', 35000, N'Trà', N'Images\trasuamatcha.jpg'),
(N'Trà sen vàng', 35000, N'Trà', N'Images\trasenvang.jpg'),
(N'Trà dâu', 28000, N'Trà', N'Images\tradau.jpg'),

(N'Sinh tố bơ', 25000, N'Sinh tố', N'Images\sinhtobo.jpg'),
(N'Sinh tố dâu', 26000, N'Sinh tố', N'Images\sinhtodau.jpg'),
(N'Sinh tố xoài', 26000, N'Sinh tố', N'Images\sinhtoxoai.jpg'),
(N'Sinh tố mãng cầu', 28000, N'Sinh tố', N'Images\sinhtomangcau.jpg'),
(N'Sinh tố sapoche', 28000, N'Sinh tố', N'Images\sinhtosapoche.jpg'),
(N'Sinh tố chuối', 25000, N'Sinh tố', N'Images\sinhtochuoi.jpg'),
(N'Sinh tố dưa hấu', 25000, N'Sinh tố', N'Images\sinhtoduahau.jpg'),
(N'Sinh tố việt quất', 35000, N'Sinh tố', N'Images\sinhtovietquat.jpg'),

(N'Nước cam', 20000, N'Nước ép', N'Images\nuoccam.jpg'),
(N'Nước ép táo', 22000, N'Nước ép', N'Images\nuoceptao.jpg'),
(N'Nước ép cà rốt', 22000, N'Nước ép', N'Images\nuocepcarot.jpg'),
(N'Nước ép dưa hấu', 22000, N'Nước ép', N'Images\nuocepduahau.jpg'),
(N'Nước ép thơm', 23000, N'Nước ép', N'Images\nuocepthom.jpg'),
(N'Nước ép ổi', 23000, N'Nước ép', N'Images\nuocepoi.jpg'),
(N'Nước ép chanh dây', 25000, N'Nước ép', N'Images\nuocepchanhday.jpg'),
(N'Nước ép cần tây', 30000, N'Nước ép', N'Images\nuocepcantay.jpg'),

(N'Matcha đá xay', 38000, N'Đá xay', N'Images\matchadaxay.jpg'),
(N'Socola đá xay', 38000, N'Đá xay', N'Images\socoladaxay.jpg'),
(N'Cookie đá xay', 40000, N'Đá xay', N'Images\cookiedaxay.jpg'),
(N'Caramel đá xay', 40000, N'Đá xay', N'Images\carameldaxay.jpg'),
(N'Việt quất đá xay', 42000, N'Đá xay', N'Images\vietquatdaxay.jpg'),
(N'Dâu đá xay', 40000, N'Đá xay', N'Images\daudaxay.jpg'),

(N'Bánh mì trứng', 20000, N'Đồ ăn', N'Images\banhmitrung.jpg'),
(N'Bánh mì thịt', 25000, N'Đồ ăn', N'Images\banhmithit.jpg'),
(N'Mì xào bò', 35000, N'Đồ ăn', N'Images\mixaobo.jpg'),
(N'Mì xào hải sản', 40000, N'Đồ ăn', N'Images\mixaohaisan.jpg'),
(N'Cơm chiên trứng', 35000, N'Đồ ăn', N'Images\comchientrung.jpg'),
(N'Cơm chiên hải sản', 45000, N'Đồ ăn', N'Images\comchienhaisan.jpg'),
(N'Khoai tây chiên', 30000, N'Đồ ăn', N'Images\khoaitaychien.jpg'),
(N'Xúc xích chiên', 25000, N'Đồ ăn', N'Images\xucxichchien.jpg'),
(N'Cá viên chiên', 25000, N'Đồ ăn', N'Images\cavienchien.jpg'),
(N'Gà rán', 40000, N'Đồ ăn', N'Images\garan.jpg'),

(N'Bánh flan', 15000, N'Bánh ngọt', N'Images\banhflan.jpg'),
(N'Bánh tiramisu', 35000, N'Bánh ngọt', N'Images\tiramisu.jpg'),
(N'Bánh su kem', 25000, N'Bánh ngọt', N'Images\sukem.jpg'),
(N'Bánh cheesecake', 40000, N'Bánh ngọt', N'Images\cheesecake.jpg'),
(N'Bánh brownie', 35000, N'Bánh ngọt', N'Images\brownie.jpg'),
(N'Bánh croissant', 30000, N'Bánh ngọt', N'Images\croissant.jpg'),

(N'Pepsi', 15000, N'Khác', N'Images\pepsi.jpg'),
(N'Coca', 15000, N'Khác', N'Images\coca.jpg'),
(N'7Up', 15000, N'Khác', N'Images\7up.jpg'),
(N'Redbull', 18000, N'Khác', N'Images\redbull.jpg'),
(N'Sting dâu', 15000, N'Khác', N'Images\stingdau.jpg'),
(N'Aquafina', 10000, N'Khác', N'Images\aquafina.jpg');
GO

USE QuanLyCafe;
GO

IF OBJECT_ID('TaiKhoan', 'U') IS NULL
BEGIN
    CREATE TABLE TaiKhoan
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        TenDangNhap NVARCHAR(50) NOT NULL UNIQUE,
        MatKhauHash NVARCHAR(64) NOT NULL,
        HoTen NVARCHAR(100) NOT NULL,
        VaiTro NVARCHAR(30) NOT NULL DEFAULT N'Nhân viên',
        NgayTao DATETIME NOT NULL DEFAULT GETDATE(),
        TrangThai BIT NOT NULL DEFAULT 1
    );
END
GO

-- Tài khoản mặc định:
-- Tên đăng nhập: admin
-- Mật khẩu: 123456
IF NOT EXISTS (SELECT 1 FROM TaiKhoan WHERE TenDangNhap = N'admin')
BEGIN
    INSERT INTO TaiKhoan(TenDangNhap, MatKhauHash, HoTen, VaiTro)
    VALUES
    (
        N'admin',
        N'8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92',
        N'Quản trị viên',
        N'Admin'
    );
END
GO

-- =========================
-- BẢNG CHẤM CA + TÍNH LƯƠNG
-- =========================
IF OBJECT_ID('ChamCa', 'U') IS NULL
BEGIN
    CREATE TABLE ChamCa
    (
        Id INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL,
        TenDangNhap NVARCHAR(50) NOT NULL,
        HoTen NVARCHAR(100) NOT NULL,
        GioVao DATETIME NOT NULL,
        GioRa DATETIME NULL,
        LuongGio DECIMAL(18,0) NOT NULL DEFAULT 25000,
        GhiChu NVARCHAR(255) NULL
    );
END
GO