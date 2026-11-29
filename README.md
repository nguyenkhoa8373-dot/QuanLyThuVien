# Hệ Thống Quản Lý Thư Viện (C# WPF - Mô hình 3 tầng)

Ứng dụng quản lý thư viện xây dựng bằng **C# WPF (.NET 10.0)** theo kiến trúc 3 tầng (`GUI` - `BLL` - `DAL` + `DTO`), kết nối cơ sở dữ liệu **SQL Server**.

## 1. Yêu cầu môi trường
- **Visual Studio 2022 / 2026** (hỗ trợ **.NET 10.0 SDK**).
- **SQL Server** (2019 / 2022 / 2025) và **SQL Server Management Studio (SSMS)**.

## 2. Hướng dẫn cài đặt & chạy ứng dụng

### Bước 1: Khởi tạo cơ sở dữ liệu
1. Mở **SQL Server Management Studio (SSMS)**.
2. Mở file `QuanLyThuVienDB.sql` trong thư mục gốc của dự án và bấm **Execute (F5)** để tự động tạo database `QuanLyThuVienDB` cùng dữ liệu mẫu.

### Bước 2: Kiểm tra chuỗi kết nối SQL Server
- Mở file `QuanLyThuVien.DAL/DatabaseHelper.cs`.
- Chuỗi kết nối mặc định đang cấu hình cho SQL Server Express với Windows Authentication:
  ```csharp
  Server=.\SQLEXPRESS;Database=QuanLyThuVienDB;Trusted_Connection=True;TrustServerCertificate=True;
