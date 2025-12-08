# PHK Bookstore

Full-featured online bookstore and stationery e-commerce platform built with ASP.NET MVC 5, Entity Framework, and Tailwind CSS.

![PHK Bookstore](images/PHK.png)

## Description

PHK Bookstore is a comprehensive e-commerce web application for selling books and stationery products. The platform provides a complete shopping experience with user authentication, product catalog, shopping cart, order management, and a powerful admin dashboard.

PHK stands for:
- Passion - Đam mê với sách và tri thức
- Humanity - Nhân văn và kết nối
- Knowledge - Tri thức và phát triển

## Features

### Customer Features
- User Authentication - Login, register, profile management with ASP.NET Identity
- Product Catalog - Browse books and stationery with advanced filtering
- Smart Search - Real-time autocomplete search with suggestions
- Shopping Cart - Add, update, remove items with real-time price calculation
- Checkout System - Complete order processing with order confirmation
- Order Management - View order history, track orders, cancel orders
- Profile Management - Edit personal information, manage account
- Discount System - Active discounts and promotional pricing
- Responsive Design - Fully responsive for mobile, tablet, and desktop

### Admin Features
- Admin Dashboard - Overview of sales, orders, and statistics
- Book Management - Full CRUD operations for books
- Product Management - Manage stationery and other products
- Author Management - Add, edit, delete authors
- Category Management - Organize books and products by categories
- Discount Management - Create and manage promotional campaigns
- Order Management - View, update order status, print invoices
- User Management - Manage customer accounts and roles
- Banner Management - Upload and schedule promotional banners

## Tech Stack

### Backend
- Framework: ASP.NET MVC 5
- Language: C# (.NET Framework 4.x)
- ORM: Entity Framework 6 (Code First)
- Database: SQL Server
- Authentication: ASP.NET Identity 2.0
- API: RESTful API for books

### Frontend
- CSS Framework: Tailwind CSS
- JavaScript: jQuery
- Icons: Font Awesome 6
- UI Components: Custom components with glassmorphism effects

## Database Schema

### Main Tables
- Books - Book information, pricing, categories
- Products - Stationery and other products
- Authors - Author details and biographies
- Categories - Book genres and product categories
- Discounts - Promotional campaigns
- Cart - Shopping cart items
- Orders - Customer orders
- OrderDetails - Order line items
- AspNetUsers - User accounts (Identity)

## Installation

### Prerequisites
- Visual Studio 2019 or later
- SQL Server 2016 or later
- .NET Framework 4.x
- IIS Express (included with Visual Studio)

### Setup Steps

1. Clone the repository
   ```bash
   git clone [repository-url]
   cd phk-bookstore-aspnet-mvc
   ```

2. Open in Visual Studio
   - Open DA-LTW.sln in Visual Studio

3. Update Database Connection
   - Open Web.config
   - Update the connection string to point to your SQL Server instance:
     ```xml
     <connectionStrings>
       <add name="BookstoreContext" 
            connectionString="Data Source=YOUR_SERVER;Initial Catalog=BookstoreDB;Integrated Security=True" 
            providerName="System.Data.SqlClient" />
     </connectionStrings>
     ```

4. Apply Database Migrations
   - Open Package Manager Console in Visual Studio
   - Run the following commands:
     ```powershell
     Update-Database
     ```

5. Build and Run
   - Build the solution (Ctrl + Shift + B)
   - Run the project (F5 or Ctrl + F5)

## Default Accounts

After running migrations, you can create an admin account:

Admin Account:
- Email: admin@bookstore.com
- Password: Admin@123

Test User:
- Email: user@bookstore.com
- Password: User@123

## Screenshots

### Homepage
![Homepage](screenshots/homepage.png)

### Product Catalog
![Books Page](screenshots/books.png)

### Shopping Cart
![Cart](screenshots/cart.png)

### Admin Dashboard
![Admin Panel](screenshots/admin.png)

## Project Structure

```
DA-LTW/
├── Controllers/          # MVC Controllers
│   ├── AccountController.cs
│   ├── BooksController.cs
│   ├── ProductsController.cs
│   ├── CartsController.cs
│   └── HomeController.cs
├── Models/              # Data models and DTOs
│   ├── Book.cs
│   ├── Product.cs
│   ├── Order.cs
│   └── BookstoreContext.cs
├── Views/               # Razor views
│   ├── Home/
│   ├── Books/
│   ├── Products/
│   ├── Account/
│   └── Shared/
├── Areas/              # Admin area
│   └── Admin/
│       ├── Controllers/
│       └── Views/
├── Content/            # CSS files
├── Scripts/            # JavaScript files
├── Migrations/         # EF migrations
└── Web.config         # Configuration
```

## Configuration

### Email Settings (Optional)
To enable email notifications, update Web.config:
```xml
<appSettings>
  <add key="SmtpServer" value="smtp.gmail.com" />
  <add key="SmtpPort" value="587" />
  <add key="SmtpUsername" value="your-email@gmail.com" />
  <add key="SmtpPassword" value="your-password" />
</appSettings>
```

### Tailwind CSS
The project uses Tailwind CSS via CDN. For custom builds, you can:
1. Install Tailwind CSS locally
2. Configure tailwind.config.js
3. Build CSS with your custom theme

## Testing

The application includes:
- Manual testing scenarios
- Admin panel testing workflows
- Cart and checkout flow validation
- User authentication testing

## API Documentation

### Books API

Get All Books
```
GET /api/books
```

Get Book by ID
```
GET /api/books/{id}
```

Create Book (Admin only)
```
POST /api/books
Content-Type: application/json

{
  "title": "Book Title",
  "author": "Author Name",
  "price": 150000,
  "categoryId": 1
}
```

## Contributing

This is a school project, but contributions are welcome!

1. Fork the repository
2. Create your feature branch (git checkout -b feature/AmazingFeature)
3. Commit your changes (git commit -m 'Add some AmazingFeature')
4. Push to the branch (git push origin feature/AmazingFeature)
5. Open a Pull Request

## Team Members

- Nguyễn Duy Phát - Team Leader - UI/UX & Frontend Enhancement
- Diệp Thái Khang - Features & Backend Logic
- Vũ Duy Hưng - Admin Panel & Reports

## License

This project is licensed under the MIT License - see the LICENSE file for details.

## Acknowledgments

- Tailwind CSS for the amazing utility-first CSS framework
- Font Awesome for the icon library
- ASP.NET MVC team for the robust framework
- Our instructor for guidance and support

---

Made with love by PHK Team
