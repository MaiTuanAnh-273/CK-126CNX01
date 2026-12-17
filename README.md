# PawCare PetManagementSystem

Ứng dụng WinForms .NET 8 quản lý thú cưng, khách hàng, lịch hẹn, dịch vụ, hóa đơn, thống kê và đăng nhập theo vai trò. SQL Server là nguồn dữ liệu chính; các tệp XML cũ trong `PetManagementSystem/Data` chỉ được giữ làm dữ liệu mẫu/legacy.

## Cài đặt cơ sở dữ liệu

1. Cài SQL Server Express/Developer và SQL Server Management Studio (SSMS), sau đó bật dịch vụ Database Engine.
2. Trong SSMS, kết nối tới instance của bạn, mở `PetManagementSystem/Database/PetManagementDB.sql` và chạy toàn bộ script. Script tạo `PetManagementDB`, các bảng/ràng buộc và dữ liệu demo; có thể chạy lại an toàn mà không nhân đôi dữ liệu seed.
3. Sau schema, mở và chạy `PetManagementSystem/Database/RepairVietnameseSeedData.sql` để làm sạch các chuỗi tiếng Việt của bộ dữ liệu demo cũ. Script chỉ cập nhật các ID seed cố định, không ghi đè các bản ghi người dùng khác.
4. Nếu dùng SQL Server Express, instance thường là `localhost\SQLEXPRESS`; default instance dùng `localhost`. Kiểm tra đúng tên trong cửa sổ Connect của SSMS hoặc SQL Server Configuration Manager.

## Cấu hình Visual Studio

1. Mở `PetManagementSystem.sln`, chọn project `PetManagementSystem` làm Startup Project.
2. Mở `PetManagementSystem/App.config`, đổi `Server=.\SQLEXPRESS` thành tên máy/instance thực tế, ví dụ `localhost`, `TENMAY\SQLEXPRESS` hoặc `(localdb)\MSSQLLocalDB`.
3. Windows Authentication dùng `SqlAuthenticationMode=Windows`. SQL Server Authentication đổi thành `SqlAuthenticationMode=Sql`, sau đó điền `User ID` và `Password` trong connection string `PetManagementDB.Sql`. Không commit mật khẩu thật lên source control.
4. Project dùng NuGet `Microsoft.Data.SqlClient` và `System.Configuration.ConfigurationManager`; Visual Studio restore tự động khi mở/build. Nếu cần, chạy **Restore NuGet Packages**.
5. Build bằng Ctrl+Shift+B, sau đó F5. Màn đăng nhập kiểm tra kết nối database và hiển thị hướng dẫn tiếng Việt nếu server/database không truy cập được.

Project hiện dùng `net8.0-windows`, `Microsoft.Data.SqlClient` 7.0.1, `System.Configuration.ConfigurationManager` 8.0.1 và `PlatformTarget=AnyCPU` (`Prefer32Bit=false`). Không chạy hoặc nạp `Microsoft.Data.SqlClient.dll` trực tiếp từ Windows PowerShell 5.1 hoặc host .NET Framework; chạy ứng dụng bằng F5 trong Visual Studio, `dotnet run --project PetManagementSystem/PetManagementSystem.csproj`, hoặc file `PetManagementSystem.exe` trong thư mục build. Nếu chuyển project sang .NET Framework 4.8, dùng provider `System.Data.SqlClient` và đổi các `using Microsoft.Data.SqlClient`/PackageReference tương ứng; không đổi riêng namespace mà giữ package cũ.

Form đăng nhập sẽ test connection và kiểm tra bảng/cột `Users`/`Customers`. Nếu thiếu schema, chạy lại file SQL trong SSMS trên database `PetManagementDB`; script không tự cấp quyền tạo bảng cho tài khoản app.

## Tài khoản demo

| Khu vực | Tài khoản | Mật khẩu |
| --- | --- | --- |
| Quản trị | `admin` | `PawCare123!` |
| Nhân viên | `staff` | `Staff123!` |
| Khách hàng | `0901234567` hoặc `CUS001` | `Customer123!` |

Khách hàng mới chọn **Đăng ký tài khoản khách hàng** ở màn đăng nhập. Số điện thoại hiện có được liên kết với hồ sơ Customer đó nếu chưa có account; số điện thoại mới sẽ tạo hồ sơ và account trong cùng transaction.

Mật khẩu trong database demo được lưu dưới dạng SHA-256. Đây là cơ chế phù hợp cho đồ án/demo; ứng dụng triển khai thực tế nên chuyển sang password hashing có salt và work factor như PBKDF2, bcrypt hoặc Argon2.

## Cấu trúc dữ liệu

`Database/PetManagementDB.sql` là schema/seed chính. `Helpers/DbHelper.cs` đọc connection string, tạo `SqlConnection`, hỗ trợ parameterized commands và test kết nối. Các DAL truy vấn SQL Server; tạo hóa đơn và chi tiết hóa đơn dùng cùng một `SqlTransaction` để rollback đồng bộ khi có lỗi.

Portal khách hàng có thể gửi hồ sơ thú cưng ở trạng thái `Chờ duyệt`; Admin/Staff duyệt thành `Đã duyệt` hoặc từ chối kèm lý do. Màn quản lý hóa đơn tạo chi tiết trong transaction và tự tải lại danh sách sau khi lưu.
