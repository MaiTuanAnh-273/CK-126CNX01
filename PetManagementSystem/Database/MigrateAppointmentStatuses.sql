USE [PetManagementDB];
GO

IF OBJECT_ID(N'dbo.Appointments', N'U') IS NULL
	THROW 50001, 'dbo.Appointments does not exist. Run PetManagementDB.sql first.', 1;
GO

IF COL_LENGTH(N'dbo.Appointments', N'EstimatedCompletionDate') IS NULL
	ALTER TABLE dbo.Appointments ADD EstimatedCompletionDate datetime2(0) NULL;
GO

IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Appointments_Status' AND parent_object_id = OBJECT_ID(N'dbo.Appointments'))
	ALTER TABLE dbo.Appointments DROP CONSTRAINT CK_Appointments_Status;
GO

ALTER TABLE dbo.Appointments WITH CHECK ADD CONSTRAINT CK_Appointments_Status
	CHECK ([Status] IN (N'Chờ xác nhận', N'Đã xác nhận', N'Đang thực hiện', N'Từ chối', N'Đã hoàn thành', N'Đã hủy'));
GO
