/* PawCare / PetManagementSystem - SQL Server schema and demo data.
   Re-runnable: existing tables and seed rows are preserved. */
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO

IF DB_ID(N'PetManagementDB') IS NULL
BEGIN
    EXEC(N'CREATE DATABASE [PetManagementDB]');
END;
GO

USE [PetManagementDB];
GO

IF OBJECT_ID(N'dbo.Customers', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Customers
    (
        CustomerID nvarchar(20) NOT NULL CONSTRAINT PK_Customers PRIMARY KEY,
        FullName nvarchar(150) NOT NULL,
        Phone nvarchar(30) NOT NULL,
        Email nvarchar(254) NULL,
        [Address] nvarchar(300) NULL,
        CreatedDate datetime2(0) NOT NULL CONSTRAINT DF_Customers_CreatedDate DEFAULT (SYSDATETIME()),
        CONSTRAINT UQ_Customers_Phone UNIQUE (Phone)
    );
END;
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        UserID nvarchar(20) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
        Username nvarchar(80) NOT NULL,
        PasswordHash char(64) NOT NULL,
        FullName nvarchar(150) NOT NULL,
        [Role] nvarchar(20) NOT NULL,
        CustomerID nvarchar(20) NULL,
        IsActive bit NOT NULL CONSTRAINT DF_Users_IsActive DEFAULT (1),
        CONSTRAINT UQ_Users_Username UNIQUE (Username),
        CONSTRAINT CK_Users_Role CHECK ([Role] IN (N'Admin', N'Staff', N'Customer')),
        CONSTRAINT CK_Users_CustomerRole CHECK
        (
            ([Role] = N'Customer' AND CustomerID IS NOT NULL)
            OR ([Role] IN (N'Admin', N'Staff') AND CustomerID IS NULL)
        ),
        CONSTRAINT FK_Users_Customers FOREIGN KEY (CustomerID) REFERENCES dbo.Customers(CustomerID)
    );
END;
GO

IF OBJECT_ID(N'dbo.Pets', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Pets
    (
        PetID nvarchar(20) NOT NULL CONSTRAINT PK_Pets PRIMARY KEY,
        PetName nvarchar(100) NOT NULL,
        Species nvarchar(50) NOT NULL,
        Breed nvarchar(100) NULL,
        Age int NOT NULL CONSTRAINT DF_Pets_Age DEFAULT (0),
        Gender nvarchar(20) NOT NULL,
        Weight decimal(8,2) NOT NULL CONSTRAINT DF_Pets_Weight DEFAULT (0),
        Price decimal(18,2) NOT NULL CONSTRAINT DF_Pets_Price DEFAULT (0),
        [Status] nvarchar(30) NOT NULL CONSTRAINT DF_Pets_Status DEFAULT (N'Sẵn sàng'),
        ImagePath nvarchar(260) NULL,
        CustomerID nvarchar(20) NULL,
        HealthNotes nvarchar(500) NULL,
        ReviewNote nvarchar(500) NULL,
        CONSTRAINT CK_Pets_Age CHECK (Age >= 0),
        CONSTRAINT CK_Pets_Weight CHECK (Weight >= 0),
        CONSTRAINT CK_Pets_Price CHECK (Price >= 0),
        CONSTRAINT CK_Pets_Gender CHECK (Gender IN (N'Đực', N'Cái', N'Khác')),
        CONSTRAINT CK_Pets_Status CHECK ([Status] IN (N'Sẵn sàng', N'Đã bán', N'Đang điều trị', N'Chờ duyệt', N'Đã duyệt', N'Từ chối')),
        CONSTRAINT FK_Pets_Customers FOREIGN KEY (CustomerID) REFERENCES dbo.Customers(CustomerID) ON DELETE SET NULL
    );
END;
GO

IF COL_LENGTH(N'dbo.Pets', N'HealthNotes') IS NULL
    ALTER TABLE dbo.Pets ADD HealthNotes nvarchar(500) NULL;
IF COL_LENGTH(N'dbo.Pets', N'ReviewNote') IS NULL
    ALTER TABLE dbo.Pets ADD ReviewNote nvarchar(500) NULL;
IF OBJECT_ID(N'dbo.CK_Pets_Status', N'C') IS NOT NULL
    ALTER TABLE dbo.Pets DROP CONSTRAINT CK_Pets_Status;
IF OBJECT_ID(N'dbo.CK_Pets_Gender', N'C') IS NOT NULL
    ALTER TABLE dbo.Pets DROP CONSTRAINT CK_Pets_Gender;
ALTER TABLE dbo.Pets WITH NOCHECK ADD CONSTRAINT CK_Pets_Status
    CHECK ([Status] IN (N'Sẵn sàng', N'Đã bán', N'Đang điều trị', N'Chờ duyệt', N'Đã duyệt', N'Từ chối'));
ALTER TABLE dbo.Pets WITH NOCHECK ADD CONSTRAINT CK_Pets_Gender
    CHECK (Gender IN (N'Đực', N'Cái', N'Khác'));
GO

IF OBJECT_ID(N'dbo.Services', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Services
    (
        ServiceID nvarchar(20) NOT NULL CONSTRAINT PK_Services PRIMARY KEY,
        ServiceName nvarchar(150) NOT NULL,
        Category nvarchar(80) NOT NULL CONSTRAINT DF_Services_Category DEFAULT (N'Chăm sóc'),
        Price decimal(18,2) NOT NULL,
        DurationMinutes int NOT NULL CONSTRAINT DF_Services_Duration DEFAULT (30),
        [Description] nvarchar(500) NULL,
        CONSTRAINT CK_Services_Price CHECK (Price >= 0),
        CONSTRAINT CK_Services_Duration CHECK (DurationMinutes > 0)
    );
END;
GO

IF OBJECT_ID(N'dbo.Appointments', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Appointments
    (
        AppointmentID nvarchar(30) NOT NULL CONSTRAINT PK_Appointments PRIMARY KEY,
        PetID nvarchar(20) NOT NULL,
        CustomerID nvarchar(20) NOT NULL,
        AppointmentDate datetime2(0) NOT NULL,
        EstimatedCompletionDate datetime2(0) NULL,
        ServiceType nvarchar(100) NOT NULL,
        [Status] nvarchar(30) NOT NULL CONSTRAINT DF_Appointments_Status DEFAULT (N'Chờ xác nhận'),
        Notes nvarchar(500) NULL,
        CONSTRAINT CK_Appointments_Status CHECK ([Status] IN (N'Chờ xác nhận', N'Đã xác nhận', N'Đang thực hiện', N'Từ chối', N'Đã hoàn thành', N'Đã hủy')),
        CONSTRAINT FK_Appointments_Pets FOREIGN KEY (PetID) REFERENCES dbo.Pets(PetID),
        CONSTRAINT FK_Appointments_Customers FOREIGN KEY (CustomerID) REFERENCES dbo.Customers(CustomerID)
    );
END;
GO

IF COL_LENGTH(N'dbo.Appointments', N'EstimatedCompletionDate') IS NULL
    ALTER TABLE dbo.Appointments ADD EstimatedCompletionDate datetime2(0) NULL;
IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Appointments_Status' AND parent_object_id = OBJECT_ID(N'dbo.Appointments'))
    ALTER TABLE dbo.Appointments DROP CONSTRAINT CK_Appointments_Status;
ALTER TABLE dbo.Appointments WITH CHECK ADD CONSTRAINT CK_Appointments_Status
    CHECK ([Status] IN (N'Chờ xác nhận', N'Đã xác nhận', N'Đang thực hiện', N'Từ chối', N'Đã hoàn thành', N'Đã hủy'));
GO

IF OBJECT_ID(N'dbo.Invoices', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Invoices
    (
        InvoiceID nvarchar(30) NOT NULL CONSTRAINT PK_Invoices PRIMARY KEY,
        CustomerID nvarchar(20) NOT NULL,
        CreatedDate datetime2(0) NOT NULL CONSTRAINT DF_Invoices_CreatedDate DEFAULT (SYSDATETIME()),
        TotalAmount decimal(18,2) NOT NULL CONSTRAINT DF_Invoices_TotalAmount DEFAULT (0),
        PaymentStatus nvarchar(20) NOT NULL CONSTRAINT DF_Invoices_PaymentStatus DEFAULT (N'Unpaid'),
        Note nvarchar(500) NULL,
        CONSTRAINT CK_Invoices_TotalAmount CHECK (TotalAmount >= 0),
        CONSTRAINT CK_Invoices_PaymentStatus CHECK (PaymentStatus IN (N'Unpaid', N'Paid', N'Cancelled')),
        CONSTRAINT FK_Invoices_Customers FOREIGN KEY (CustomerID) REFERENCES dbo.Customers(CustomerID)
    );
END;
GO

IF OBJECT_ID(N'dbo.InvoiceDetails', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.InvoiceDetails
    (
        DetailID bigint IDENTITY(1,1) NOT NULL CONSTRAINT PK_InvoiceDetails PRIMARY KEY,
        InvoiceID nvarchar(30) NOT NULL,
        ItemType nvarchar(20) NOT NULL,
        ItemID nvarchar(20) NOT NULL,
        RelatedPetID nvarchar(20) NULL,
        ItemName nvarchar(150) NOT NULL,
        Quantity int NOT NULL,
        UnitPrice decimal(18,2) NOT NULL,
        SubTotal AS (CONVERT(decimal(18,2), Quantity * UnitPrice)) PERSISTED,
        CONSTRAINT CK_InvoiceDetails_ItemType CHECK (ItemType IN (N'Pet', N'Service')),
        CONSTRAINT CK_InvoiceDetails_Quantity CHECK (Quantity > 0),
        CONSTRAINT CK_InvoiceDetails_UnitPrice CHECK (UnitPrice >= 0),
        CONSTRAINT FK_InvoiceDetails_Invoices FOREIGN KEY (InvoiceID) REFERENCES dbo.Invoices(InvoiceID) ON DELETE CASCADE,
        CONSTRAINT FK_InvoiceDetails_RelatedPet FOREIGN KEY (RelatedPetID) REFERENCES dbo.Pets(PetID)
    );
END;
GO

IF COL_LENGTH(N'dbo.InvoiceDetails', N'RelatedPetID') IS NULL
    ALTER TABLE dbo.InvoiceDetails ADD RelatedPetID nvarchar(20) NULL;
IF OBJECT_ID(N'dbo.FK_InvoiceDetails_RelatedPet', N'F') IS NULL
    ALTER TABLE dbo.InvoiceDetails WITH CHECK ADD CONSTRAINT FK_InvoiceDetails_RelatedPet
        FOREIGN KEY (RelatedPetID) REFERENCES dbo.Pets(PetID);
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Pets_CustomerID' AND object_id = OBJECT_ID(N'dbo.Pets'))
    CREATE INDEX IX_Pets_CustomerID ON dbo.Pets(CustomerID);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Appointments_Date_Status' AND object_id = OBJECT_ID(N'dbo.Appointments'))
    CREATE INDEX IX_Appointments_Date_Status ON dbo.Appointments(AppointmentDate, [Status]);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Appointments_CustomerID' AND object_id = OBJECT_ID(N'dbo.Appointments'))
    CREATE INDEX IX_Appointments_CustomerID ON dbo.Appointments(CustomerID);
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'IX_Invoices_CustomerID_CreatedDate' AND object_id = OBJECT_ID(N'dbo.Invoices'))
    CREATE INDEX IX_Invoices_CustomerID_CreatedDate ON dbo.Invoices(CustomerID, CreatedDate DESC);
GO

/* Demo password for all three accounts: PawCare123! / Staff123! / Customer123! respectively. */
IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE CustomerID = N'CUS001')
    INSERT dbo.Customers (CustomerID, FullName, Phone, Email, [Address])
    VALUES (N'CUS001', N'Nguyễn Minh Anh', N'0901234567', N'minhanh@example.com', N'Quận 3, Thành phố Hồ Chí Minh');
IF NOT EXISTS (SELECT 1 FROM dbo.Customers WHERE CustomerID = N'CUS002')
    INSERT dbo.Customers (CustomerID, FullName, Phone, Email, [Address])
    VALUES (N'CUS002', N'Trần Quốc Bảo', N'0912345678', N'quocbao@example.com', N'Quận Bình Thạnh, Thành phố Hồ Chí Minh');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'admin')
    INSERT dbo.Users (UserID, Username, PasswordHash, FullName, [Role], CustomerID, IsActive)
    VALUES (N'USR001', N'admin', '67D4587A02A7639BF5310FE9C6C37E933B028503A20290D192D593232028C91C', N'Quản trị viên PawCare', N'Admin', NULL, 1);
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'staff')
    INSERT dbo.Users (UserID, Username, PasswordHash, FullName, [Role], CustomerID, IsActive)
    VALUES (N'USR002', N'staff', '05DD4A1376A72D9A5E0FAD32000F7E61651A5CEF5C9C9A0C3816C7443DAFBF6F', N'Nhân viên PawCare', N'Staff', NULL, 1);
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = N'0901234567')
    INSERT dbo.Users (UserID, Username, PasswordHash, FullName, [Role], CustomerID, IsActive)
    VALUES (N'USR003', N'0901234567', '6F9AF26F62F7568BEE1E6F849594547A8CFDF904496FAB19CDEE7192A2C2B538', N'Nguyễn Minh Anh', N'Customer', N'CUS001', 1);
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Pets WHERE PetID = N'PET001')
    INSERT dbo.Pets (PetID, PetName, Species, Breed, Age, Gender, Weight, Price, [Status], ImagePath, CustomerID)
    VALUES (N'PET001', N'Bông', N'Chó', N'Poodle', 8, N'Cái', 3.20, 6500000, N'Sẵn sàng', N'pet001.jpg', NULL);
IF NOT EXISTS (SELECT 1 FROM dbo.Pets WHERE PetID = N'PET002')
    INSERT dbo.Pets (PetID, PetName, Species, Breed, Age, Gender, Weight, Price, [Status], ImagePath, CustomerID)
    VALUES (N'PET002', N'Đốm', N'Chó', N'Corgi', 5, N'Đực', 5.80, 8500000, N'Sẵn sàng', N'pet002.jpg', NULL);
IF NOT EXISTS (SELECT 1 FROM dbo.Pets WHERE PetID = N'PET003')
    INSERT dbo.Pets (PetID, PetName, Species, Breed, Age, Gender, Weight, Price, [Status], ImagePath, CustomerID)
    VALUES (N'PET003', N'Miu', N'Mèo', N'Mèo Anh lông ngắn', 10, N'Cái', 4.10, 7200000, N'Đã bán', N'pet003.jpg', N'CUS001');
IF NOT EXISTS (SELECT 1 FROM dbo.Pets WHERE PetID = N'PET004')
    INSERT dbo.Pets (PetID, PetName, Species, Breed, Age, Gender, Weight, Price, [Status], ImagePath, CustomerID)
    VALUES (N'PET004', N'Nâu', N'Hamster', N'Bear', 3, N'Đực', 0.15, 350000, N'Sẵn sàng', N'pet004.jpg', NULL);
IF NOT EXISTS (SELECT 1 FROM dbo.Pets WHERE PetID = N'PET005')
    INSERT dbo.Pets (PetID, PetName, Species, Breed, Age, Gender, Weight, Price, [Status], ImagePath, CustomerID)
    VALUES (N'PET005', N'Mun', N'Mèo', N'Mèo ta', 14, N'Đực', 3.70, 1200000, N'Đang điều trị', N'pet005.jpg', N'CUS002');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Services WHERE ServiceID = N'SRV001')
    INSERT dbo.Services (ServiceID, ServiceName, Category, Price, DurationMinutes, [Description])
    VALUES (N'SRV001', N'Khám sức khỏe tổng quát', N'Khám bệnh', 150000, 30, N'Khám lâm sàng và tư vấn chăm sóc.');
IF NOT EXISTS (SELECT 1 FROM dbo.Services WHERE ServiceID = N'SRV002')
    INSERT dbo.Services (ServiceID, ServiceName, Category, Price, DurationMinutes, [Description])
    VALUES (N'SRV002', N'Tiêm vaccine cơ bản', N'Tiêm phòng', 250000, 20, N'Tiêm vaccine theo lịch và theo dõi sau tiêm.');
IF NOT EXISTS (SELECT 1 FROM dbo.Services WHERE ServiceID = N'SRV003')
    INSERT dbo.Services (ServiceID, ServiceName, Category, Price, DurationMinutes, [Description])
    VALUES (N'SRV003', N'Tắm và vệ sinh', N'Spa', 180000, 60, N'Tắm, sấy và vệ sinh tai móng.');
IF NOT EXISTS (SELECT 1 FROM dbo.Services WHERE ServiceID = N'SRV004')
    INSERT dbo.Services (ServiceID, ServiceName, Category, Price, DurationMinutes, [Description])
    VALUES (N'SRV004', N'Cắt tỉa lông', N'Spa', 300000, 90, N'Tạo kiểu lông theo yêu cầu.');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Appointments WHERE AppointmentID = N'APT001')
    INSERT dbo.Appointments (AppointmentID, PetID, CustomerID, AppointmentDate, ServiceType, [Status], Notes)
    VALUES (N'APT001', N'PET003', N'CUS001', DATEADD(day, 2, SYSDATETIME()), N'Tiêm phòng', N'Chờ xác nhận', N'Mang theo sổ tiêm của Miu.');
IF NOT EXISTS (SELECT 1 FROM dbo.Appointments WHERE AppointmentID = N'APT002')
    INSERT dbo.Appointments (AppointmentID, PetID, CustomerID, AppointmentDate, ServiceType, [Status], Notes)
    VALUES (N'APT002', N'PET005', N'CUS002', DATEADD(day, 4, SYSDATETIME()), N'Tái khám', N'Chờ xác nhận', N'Tái khám theo chỉ định bác sĩ.');
GO

IF NOT EXISTS (SELECT 1 FROM dbo.Invoices WHERE InvoiceID = N'INV001')
    INSERT dbo.Invoices (InvoiceID, CustomerID, CreatedDate, TotalAmount, PaymentStatus, Note)
    VALUES (N'INV001', N'CUS001', DATEADD(day, -1, SYSDATETIME()), 150000, N'Paid', N'Khám sức khỏe cho Miu.');
IF NOT EXISTS (SELECT 1 FROM dbo.InvoiceDetails WHERE InvoiceID = N'INV001')
    INSERT dbo.InvoiceDetails (InvoiceID, ItemType, ItemID, ItemName, Quantity, UnitPrice)
    VALUES (N'INV001', N'Service', N'SRV001', N'Khám sức khỏe tổng quát', 1, 150000);
GO
