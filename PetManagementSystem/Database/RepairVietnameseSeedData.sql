/* Repair the PawCare sample rows only. Custom/customer-created rows are unchanged. */
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO

USE [PetManagementDB];
GO

IF OBJECT_ID(N'dbo.CK_Pets_Status', N'C') IS NOT NULL
    ALTER TABLE dbo.Pets DROP CONSTRAINT CK_Pets_Status;
IF OBJECT_ID(N'dbo.CK_Pets_Gender', N'C') IS NOT NULL
    ALTER TABLE dbo.Pets DROP CONSTRAINT CK_Pets_Gender;
GO

UPDATE dbo.Users
SET FullName = CASE UserID
    WHEN N'USR001' THEN N'Quản trị viên PawCare'
    WHEN N'USR002' THEN N'Nhân viên PawCare'
    WHEN N'USR003' THEN N'Nguyễn Minh Anh'
END
WHERE UserID IN (N'USR001', N'USR002', N'USR003');

UPDATE dbo.Customers
SET FullName = CASE CustomerID
        WHEN N'CUS001' THEN N'Nguyễn Minh Anh'
        WHEN N'CUS002' THEN N'Trần Quốc Bảo'
    END,
    Phone = CASE CustomerID
        WHEN N'CUS001' THEN N'0901234567'
        WHEN N'CUS002' THEN N'0912345678'
    END,
    Email = CASE CustomerID
        WHEN N'CUS001' THEN N'minhanh@example.com'
        WHEN N'CUS002' THEN N'quocbao@example.com'
    END,
    [Address] = CASE CustomerID
        WHEN N'CUS001' THEN N'Quận 3, Thành phố Hồ Chí Minh'
        WHEN N'CUS002' THEN N'Quận Bình Thạnh, Thành phố Hồ Chí Minh'
    END
WHERE CustomerID IN (N'CUS001', N'CUS002');

UPDATE dbo.Pets
SET PetName = CASE PetID
        WHEN N'PET001' THEN N'Bông'
        WHEN N'PET002' THEN N'Đốm'
        WHEN N'PET003' THEN N'Miu'
        WHEN N'PET004' THEN N'Nâu'
        WHEN N'PET005' THEN N'Mun'
    END,
    Species = CASE PetID
        WHEN N'PET001' THEN N'Chó'
        WHEN N'PET002' THEN N'Chó'
        WHEN N'PET003' THEN N'Mèo'
        WHEN N'PET004' THEN N'Hamster'
        WHEN N'PET005' THEN N'Mèo'
    END,
    Breed = CASE PetID
        WHEN N'PET001' THEN N'Poodle'
        WHEN N'PET002' THEN N'Corgi'
        WHEN N'PET003' THEN N'Mèo Anh lông ngắn'
        WHEN N'PET004' THEN N'Bear'
        WHEN N'PET005' THEN N'Mèo ta'
    END,
    Gender = CASE PetID
        WHEN N'PET001' THEN N'Cái'
        WHEN N'PET002' THEN N'Đực'
        WHEN N'PET003' THEN N'Cái'
        WHEN N'PET004' THEN N'Đực'
        WHEN N'PET005' THEN N'Đực'
    END,
    [Status] = CASE PetID
        WHEN N'PET001' THEN N'Sẵn sàng'
        WHEN N'PET002' THEN N'Sẵn sàng'
        WHEN N'PET003' THEN N'Đã bán'
        WHEN N'PET004' THEN N'Sẵn sàng'
        WHEN N'PET005' THEN N'Đang điều trị'
    END,
    HealthNotes = CASE PetID
        WHEN N'PET003' THEN N'Tiêm phòng đúng lịch.'
        WHEN N'PET005' THEN N'Đang theo dõi sức khỏe.'
        ELSE N''
    END,
    ReviewNote = N''
WHERE PetID IN (N'PET001', N'PET002', N'PET003', N'PET004', N'PET005');

UPDATE dbo.Services
SET ServiceName = CASE ServiceID
        WHEN N'SRV001' THEN N'Khám sức khỏe tổng quát'
        WHEN N'SRV002' THEN N'Tiêm vaccine cơ bản'
        WHEN N'SRV003' THEN N'Tắm và vệ sinh'
        WHEN N'SRV004' THEN N'Cắt tỉa lông'
    END,
    Category = CASE ServiceID
        WHEN N'SRV001' THEN N'Khám bệnh'
        WHEN N'SRV002' THEN N'Tiêm phòng'
        WHEN N'SRV003' THEN N'Spa'
        WHEN N'SRV004' THEN N'Spa'
    END,
    [Description] = CASE ServiceID
        WHEN N'SRV001' THEN N'Khám lâm sàng và tư vấn chăm sóc.'
        WHEN N'SRV002' THEN N'Tiêm vaccine theo lịch và theo dõi sau tiêm.'
        WHEN N'SRV003' THEN N'Tắm, sấy và vệ sinh tai móng.'
        WHEN N'SRV004' THEN N'Tạo kiểu lông theo yêu cầu.'
    END
WHERE ServiceID IN (N'SRV001', N'SRV002', N'SRV003', N'SRV004');

UPDATE dbo.Appointments
SET ServiceType = CASE AppointmentID
        WHEN N'APT001' THEN N'Tiêm phòng'
        WHEN N'APT002' THEN N'Tái khám'
    END,
    Notes = CASE AppointmentID
        WHEN N'APT001' THEN N'Mang theo sổ tiêm của Miu.'
        WHEN N'APT002' THEN N'Tái khám theo chỉ định bác sĩ.'
    END
WHERE AppointmentID IN (N'APT001', N'APT002');

UPDATE dbo.Invoices
SET Note = N'Khám sức khỏe cho Miu.'
WHERE InvoiceID = N'INV001';

UPDATE dbo.InvoiceDetails
SET ItemName = N'Khám sức khỏe tổng quát'
WHERE InvoiceID = N'INV001' AND ItemID = N'SRV001';
GO

ALTER TABLE dbo.Pets WITH CHECK ADD CONSTRAINT CK_Pets_Status
    CHECK ([Status] IN (N'Sẵn sàng', N'Đã bán', N'Đang điều trị', N'Chờ duyệt', N'Đã duyệt', N'Từ chối'));
ALTER TABLE dbo.Pets WITH CHECK ADD CONSTRAINT CK_Pets_Gender
    CHECK (Gender IN (N'Đực', N'Cái', N'Khác'));
ALTER TABLE dbo.Pets CHECK CONSTRAINT CK_Pets_Status, CK_Pets_Gender;
GO
