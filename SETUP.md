# Hướng Dẫn Setup Project - PHK Bookstore

Hướng dẫn setup project ASP.NET MVC Bookstore trên máy mới.

## Prerequisites (Yêu cầu)

Trước khi bắt đầu, đảm bảo máy của bạn đã cài đặt:

1. **Visual Studio 2019/2022**
   - Workload: ASP.NET and web development
   - Workload: Data storage and processing

2. **SQL Server** (một trong các option sau):
   - SQL Server LocalDB (đi cùng với Visual Studio)
   - SQL Server Express
   - SQL Server Developer Edition

3. **.NET Framework 4.8**
   - Thường đi kèm với Visual Studio

## Các Bước Setup

### 1. Clone Repository

```bash
git clone <repository-url>
cd DA-LTW
```

### 2. Restore NuGet Packages

Mở solution trong Visual Studio, packages sẽ tự động restore. Hoặc chạy:

```bash
nuget restore DA-LTW.sln
```

### 3. Cấu Hình Connection String

**Option A: Sử dụng LocalDB (Khuyến nghị cho development)**

File `Web.config` mặc định đã được cấu hình cho LocalDB. Nếu Visual Studio của bạn có LocalDB, bạn có thể skip bước này.

**Option B: Sử dụng SQL Server khác**

1. Mở file `DA-LTW\Web.config`
2. Tìm section `<connectionStrings>`
3. Cập nhật connection string phù hợp với SQL Server của bạn:

```xml
<!-- Ví dụ với SQL Server Express -->
<add name="BookstoreContext" 
     connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=BookstoreDB_CodeFirst;Integrated Security=True" 
     providerName="System.Data.SqlClient" />
```

**Xem file `Web.config.template` để biết thêm các option cấu hình.**

### 4. Tạo Database

Project sử dụng Entity Framework Code First với Migrations.

**Cách 1: Tự động tạo khi chạy lần đầu**

Database sẽ tự động được tạo khi bạn chạy project lần đầu.

**Cách 2: Tạo thủ công bằng Package Manager Console**

1. Trong Visual Studio, mở **Tools > NuGet Package Manager > Package Manager Console**
2. Chạy lệnh:

```powershell
Update-Database
```

### 5. Build Solution

```bash
# Trong Visual Studio
Build > Build Solution (Ctrl+Shift+B)
```

Hoặc dùng command line:

```bash
msbuild DA-LTW.sln /t:Build /p:Configuration=Release
```

### 6. Chạy Project

1. Trong Visual Studio, nhấn **F5** hoặc **Ctrl+F5**
2. Browser sẽ tự động mở tại `https://localhost:44365/`

## Kiểm Tra Setup

Sau khi chạy project, kiểm tra:

- [ ] Trang chủ load thành công
- [ ] Có thể xem danh sách sách
- [ ] Database được tạo với sample data
- [ ] Có thể đăng ký/đăng nhập

## Xử Lý Lỗi Thường Gặp

### Lỗi: "Could not find a part of the path 'bin\roslyn\csc.exe'"

**Giải pháp:**
1. Xóa thư mục `bin` và `obj`
2. Clean solution và rebuild

```bash
# Trong Package Manager Console
dotnet clean
dotnet build
```

### Lỗi: Database connection failed

**Giải pháp:**
1. Kiểm tra SQL Server service đang chạy:
   - Mở **Services** (services.msc)
   - Tìm "SQL Server" và đảm bảo status là "Running"

2. Kiểm tra connection string trong `Web.config`

3. Test connection bằng SQL Server Management Studio (SSMS)

### Lỗi: Package restore failed

**Giải pháp:**
1. Xóa thư mục `packages`
2. Trong Visual Studio: **Tools > Options > NuGet Package Manager > General**
3. Click **Clear All NuGet Cache(s)**
4. Rebuild solution

### Lỗi: Migration failed

**Giải pháp:**

```powershell
# Trong Package Manager Console
# Xem các migrations
Get-Migrations

# Drop database và tạo lại
Drop-Database
Update-Database
```

## Cấu Trúc Project

```
DA-LTW/
├── DA-LTW/                    # Main project folder
│   ├── Areas/
│   │   └── Admin/            # Admin area
│   ├── Controllers/          # MVC Controllers
│   ├── Models/               # Entity models
│   ├── Views/                # Razor views
│   ├── Content/              # CSS, images
│   ├── Scripts/              # JavaScript
│   ├── Migrations/           # EF Migrations
│   └── Web.config            # Configuration
├── packages/                 # NuGet packages (auto-generated)
├── DA-LTW.sln               # Solution file
└── README.md                # Project overview
```

## Tài Liệu Thêm

- [Entity Framework Documentation](https://docs.microsoft.com/en-us/ef/)
- [ASP.NET MVC Documentation](https://docs.microsoft.com/en-us/aspnet/mvc/)

## Liên Hệ & Hỗ Trợ

Nếu gặp vấn đề, vui lòng:
1. Check lại các bước setup
2. Xem phần "Xử Lý Lỗi Thường Gặp"
3. Liên hệ team member

---

**Chúc bạn code vui vẻ! 🚀**
