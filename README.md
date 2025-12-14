# # PHK Bookstore - ASP.NET MVC

Website bán sách và văn phòng phẩm được xây dựng bằng ASP.NET MVC Framework với Entity Framework Code First.

## 📖 Giới Thiệu

Project quản lý cửa hàng sách trực tuyến với đầy đủ chức năng:
- **Khách hàng**: Xem sách, tìm kiếm, đặt hàng, quản lý tài khoản
- **Admin**: Quản lý sách, tác giả, thể loại, đơn hàng, sản phẩm, khuyến mãi

## ✨ Tính Năng Chính

### Khách Hàng
- 🔍 Tìm kiếm và lọc sách theo thể loại, tác giả
- 📚 Xem chi tiết sách và sản phẩm
- 🛒 Giỏ hàng và đặt hàng
- 👤 Đăng ký, đăng nhập, quản lý profile
- 📦 Theo dõi đơn hàng

### Admin
- 📖 Quản lý sách (CRUD)
- ✍️ Quản lý tác giả và thể loại
- 🏷️ Quản lý sản phẩm văn phòng phẩm
- 💰 Quản lý khuyến mãi
- 📊 Quản lý đơn hàng
- 👥 Quản lý người dùng

## 🛠️ Tech Stack

- **Framework**: ASP.NET MVC 5.2.9
- **ORM**: Entity Framework 6.5.1 (Code First)
- **Database**: SQL Server / LocalDB
- **Authentication**: ASP.NET Identity
- **Frontend**: Bootstrap 5, jQuery
- **Language**: C# (.NET Framework 4.8)

## 🚀 Quick Start

### Setup Nhanh

1. **Clone repository**
   ```bash
   git clone <repository-url>
   cd DA-LTW
   ```

2. **Mở trong Visual Studio**
   - Mở file `DA-LTW.sln`
   - Packages sẽ tự động restore

3. **Cấu hình database** (nếu cần)
   - Mở `DA-LTW\Web.config`
   - Update connection string nếu không dùng LocalDB

4. **Chạy project**
   - Nhấn F5 trong Visual Studio
   - Hoặc Ctrl+F5 (run without debugging)

### Setup Chi Tiết

📘 **Xem hướng dẫn đầy đủ tại [SETUP.md](SETUP.md)**

## 📁 Cấu Trúc Project

```
DA-LTW/
├── Areas/Admin/          # Admin area
├── Controllers/          # MVC Controllers  
├── Models/              # Entity models & ViewModels
├── Views/               # Razor views
├── Migrations/          # EF Code First Migrations
├── Content/             # CSS, images
└── Scripts/             # JavaScript files
```

## 🔧 Yêu Cầu Hệ Thống

- Visual Studio 2019/2022
- .NET Framework 4.8
- SQL Server (LocalDB/Express/Developer)

## 📝 License

Xem file [LICENSE.txt](LICENSE.txt)

## 👥 Team

Project được phát triển bởi nhóm sinh viên.

---

💡 **Cần hỗ trợ?** Xem [SETUP.md](SETUP.md) để biết hướng dẫn chi tiết và troubleshooting.