# 📚 SCRIPT THUYẾT TRÌNH - HỆ THỐNG WEBSITE NHÀ SÁCH PHK
## Đồ Án Môn Lập Trình Web ASP.NET MVC

---

## I. GIỚI THIỆU DỰ ÁN (3-4 phút)

### 1.1. Chào mừng và Giới thiệu
> **Script:**
> 
> "Xin chào quý thầy cô và các bạn! Hôm nay nhóm em xin được trình bày đồ án môn **Lập Trình Web** với đề tài: **Hệ Thống Website Quản Lý Nhà Sách PHK** - một ứng dụng web được xây dựng trên nền tảng **ASP.NET MVC Framework**.

### 1.2. Mục tiêu của dự án
> **Script:**
> 
> "Mục tiêu của đồ án là xây dựng một hệ thống website quản lý nhà sách hoàn chỉnh với hai vai trò chính:
> 
> - **Khách hàng**: Có thể duyệt sách, tìm kiếm, thêm vào giỏ hàng và đặt hàng
> - **Quản trị viên**: Quản lý sản phẩm, đơn hàng, người dùng, và các chương trình khuyến mãi
> 
> Dự án không chỉ bán sách mà còn cung cấp văn phòng phẩm, đồ chơi, và các sản phẩm liên quan khác."

### 1.3. Điểm nổi bật
> **Script:**
> 
> "Những điểm nổi bật của hệ thống:
> 
> - ✅ **Kiến trúc MVC**: Tách biệt dữ liệu, logic nghiệp vụ và giao diện
> - ✅ **Entity Framework Code-First**: Quản lý database hiện đại và linh hoạt
> - ✅ **ASP.NET Identity**: Bảo mật tài khoản và phân quyền người dùng
> - ✅ **Responsive Design**: Giao diện thân thiện trên mọi thiết bị
> - ✅ **Hệ thống giảm giá**: Quản lý chương trình khuyến mãi linh hoạt"

---

## II. CÔNG NGHỆ VÀ KIẾN TRÚC HỆ THỐNG (5-6 phút)

### 2.1. Technology Stack
> **Script:**
> 
> "Dự án được xây dựng với các công nghệ sau:

#### **Backend:**
- **ASP.NET MVC 5.2.9**: Framework chính cho ứng dụng web
- **Entity Framework 6.5.1**: ORM cho Code-First database
- **ASP.NET Identity 2.2.4**: Quản lý authentication và authorization
- **OWIN 4.2.3**: Middleware cho authentication pipeline
- **.NET Framework 4.8**: Platform runtime

#### **Frontend:**
- **Bootstrap 5**: Framework CSS responsive
- **jQuery 3.7.1**: Thư viện JavaScript
- **Razor View Engine**: Template engine của ASP.NET MVC

#### **Database:**
- **SQL Server LocalDB**: Cho môi trường development
- **SQL Server**: Cho môi trường production khi deploy

#### **Các thư viện hỗ trợ:**
- **PagedList.Mvc**: Phân trang dữ liệu
- **Newtonsoft.Json**: Xử lý JSON data
- **Web API**: RESTful API cho tương tác với external systems"

### 2.2. Kiến trúc MVC
> **Script:**
> 
> "Dự án tuân thủ kiến trúc **Model-View-Controller** chuẩn:

#### **Models (16 Models):**
- **Book, Author, Category, BookGenre**: Quản lý sách và phân loại
- **Product, ProductCategory, ProductBrand**: Quản lý văn phòng phẩm
- **Cart, Order, OrderDetail**: Quản lý đơn hàng
- **Discount**: Quản lý chương trình giảm giá
- **ApplicationUser**: Quản lý người dùng (kế thừa từ IdentityUser)

#### **Controllers (15 Controllers):**

**User Controllers (6):**
- `HomeController`: Trang chủ, hiển thị sản phẩm nổi bật
- `BooksController`: Danh sách, tìm kiếm, chi tiết sách
- `ProductsController`: Danh sách văn phòng phẩm
- `AuthorsController`: Danh sách tác giả
- `CartsController`: Giỏ hàng và thanh toán
- `AccountController`: Đăng ký, đăng nhập, quản lý profile

**Admin Controllers (9):**
- `HomeAdminController`: Dashboard quản trị
- `BooksAdminController`: CRUD sách
- `AuthorsAdminController`: CRUD tác giả
- `CategoriesAdminController`: CRUD thể loại
- `ProductsAdminController`: CRUD sản phẩm
- `DiscountsAdminController`: CRUD khuyến mãi
- `OrdersAdminController`: Quản lý đơn hàng
- `UsersAdminController`: Quản lý người dùng và phân quyền
- `AdminHomeController`: Trang admin area

#### **Views:**
- **Razor Views**: Sử dụng C# trong HTML
- **Layout Pages**: `_Layout.cshtml` (user), `AdminLayoutPage.cshtml` (admin)
- **Partial Views**: Tái sử dụng component UI
- **Strongly-typed Views**: Binding với Model

### 2.3. Database Design - Code First Approach
> **Script:**
> 
> "Chúng em sử dụng **Entity Framework Code-First** approach:

**Quy trình:**
1. Định nghĩa Models trong code C#
2. DbContext (`BookstoreContext`) quản lý các DbSet
3. Migrations tự động tạo và update database schema
4. Seed data trong `Configuration.cs`

**Các bảng chính:**
- `Books`: Lưu thông tin sách (BookID, Title, Price, Stock, Image, ISBN...)
- `Authors`: Thông tin tác giả (AuthorID, Name, Biography, Image)
- `Categories`: Phân loại sách (CategoryId, Name)
- `Products`: Văn phòng phẩm (ProductID, Name, Price, Stock...)
- `Carts`: Giỏ hàng (CartId, UserId, BookId/ProductId, Quantity)
- `Orders`: Đơn hàng (OrderId, UserId, TotalAmount, Status...)
- `OrderDetails`: Chi tiết đơn hàng (OrderDetailId, OrderId, BookId/ProductId...)
- `Discounts`: Khuyến mãi (DiscountId, BookId, DiscountPercent, StartDate, EndDate...)
- `AspNetUsers`: Người dùng (kế thừa từ ASP.NET Identity)
- `AspNetRoles`: Vai trò (Admin, Customer...)

**Relationships:**
- Book ↔ Author: Many-to-One
- Book ↔ Category: Many-to-One
- Book ↔ Discount: One-to-Many
- Product ↔ ProductCategory: Many-to-One
- Product ↔ ProductBrand: Many-to-One
- Order ↔ OrderDetail: One-to-Many
- User ↔ Cart: One-to-Many
- User ↔ Order: One-to-Many"

### 2.4. Authentication & Authorization
> **Script:**
> 
> "Hệ thống bảo mật sử dụng **ASP.NET Identity**:

- **Cookie-based Authentication** với OWIN middleware
- **Password Hashing**: Mã hóa mật khẩu tự động
- **Role-based Authorization**: Phân quyền Admin/Customer
- **Action Filters**: `[Authorize]`, `[AllowAnonymous]`
- **User Management**: Chỉnh sửa profile, đổi password, quản lý đơn hàng
- **Session Management**: Lưu trữ CartCount, UserId"

---

## III. CÁC TÍNH NĂNG CHÍNH (7-8 phút)

### 3.1. Tính năng dành cho KHÁCH HÀNG

#### **3.1.1. Trang chủ (HomeController.Index)**
> **Script:**
> 
> "Trang chủ hiển thị:
> - **5 sách mới nhất**: Sắp xếp theo BookID giảm dần
> - **Carousel tác giả**: Hiển thị danh sách tác giả nổi bật
> - **Carousel thương hiệu**: Hiển thị các brand văn phòng phẩm
> - **10 sách đang giảm giá**: Sách có discount đang active
> - **10 sản phẩm khuyến mãi**: Văn phòng phẩm đang sale
> - **Xử lý lỗi database**: Hiển thị trang lỗi thân thiện nếu không kết nối được DB"

#### **3.1.2. Danh sách và Tìm kiếm Sách (BooksController)**
> **Script:**
> 
> "Chức năng:
> - **Index**: Hiển thị tất cả sách với pagination (PagedList)
> - **Search**: Tìm kiếm theo keyword, lọc theo category, author, genre
> - **Details**: Xem chi tiết sách, tính giá sau discount, kiểm tra stock
> - **Validation**: Kiểm tra giá phải chia hết cho 100 (custom attribute)
> - **Add to Cart**: Thêm sách vào giỏ hàng trực tiếp từ trang detail"

#### **3.1.3. Tác giả (AuthorsController)**
> **Script:**
> 
> "Chức năng:
> - **Index**: Danh sách tác giả với ảnh, tên, số lượng sách
> - **Details**: Xem tiểu sử tác giả và danh sách các sách của tác giả đó
> - **Defensive null checks**: Xử lý an toàn khi User.Identity có thể null"

#### **3.1.4. Sản phẩm (ProductsController)**
> **Script:**
> 
> "Chức năng:
> - **Index**: Danh sách văn phòng phẩm, đồ chơi, bookmark...
> - **Lọc theo category và brand**
> - **Details**: Xem chi tiết sản phẩm, giá discount
> - **Add to Cart**: Thêm vào giỏ hàng"

#### **3.1.5. Giỏ hàng & Thanh toán (CartsController)**
> **Script:**
> 
> "Chức năng đầy đủ:
> - **Index**: Hiển thị giỏ hàng với Books và Products
> - **AddToCart**: Thêm sách/sản phẩm (tạo mới hoặc tăng quantity)
> - **UpdateQuantity**: Cập nhật số lượng (AJAX)
> - **RemoveFromCart**: Xóa item khỏi giỏ
> - **Checkout**: Form nhập thông tin giao hàng
>   - Tên người nhận
>   - Số điện thoại
>   - Địa chỉ giao hàng
>   - Tính tổng tiền (giá sau discount)
> - **ProcessOrder**: Xử lý thanh toán
>   - Tạo Order và OrderDetails
>   - Trừ stock sách/sản phẩm
>   - Xóa giỏ hàng
>   - Redirect đến OrderConfirmation
> - **OrderConfirmation**: Hiển thị thông tin đơn hàng vừa tạo"

#### **3.1.6. Quản lý Tài khoản (AccountController)**
> **Script:**
> 
> "Tính năng:
> - **Register**: Đăng ký tài khoản mới (tự động assign role 'Customer')
> - **Login**: Đăng nhập (cookie authentication)
> - **Logout**: Đăng xuất
> - **EditProfile**: Chỉnh sửa thông tin cá nhân (Email, PhoneNumber, Address...)
> - **MyOrders**: Xem danh sách đơn hàng của mình
> - **OrderDetails**: Xem chi tiết từng đơn hàng
> - **Password validation**: Bắt buộc chữ hoa, chữ thường, số, ký tự đặc biệt"

### 3.2. Tính năng dành cho ADMIN

#### **3.2.1. Dashboard Admin (HomeAdminController)**
> **Script:**
> 
> "Trang tổng quan:
> - Thống kê số lượng sách, đơn hàng, người dùng
> - Doanh thu trong tháng
> - Sản phẩm sắp hết hàng
> - Đơn hàng mới nhất
> - Yêu cầu đăng nhập với role 'Admin'"

#### **3.2.2. Quản lý Sách (BooksAdminController)**
> **Script:**
> 
> "CRUD đầy đủ:
> - **Index**: Danh sách tất cả sách với pagination
> - **Create**: Thêm sách mới
>   - Form validation
>   - Upload hình ảnh
>   - Chọn Author, Category, Genre
> - **Edit**: Sửa thông tin sách
> - **Delete**: Xóa sách (cascade xóa discounts liên quan)
> - **Details**: Xem chi tiết với giá discount"

#### **3.2.3. Quản lý Tác giả (AuthorsAdminController)**
> **Script:**
> 
> "CRUD tác giả:
> - Thêm, sửa, xóa tác giả
> - Upload ảnh tác giả
> - Kiểm tra không xóa tác giả có sách liên kết"

#### **3.2.4. Quản lý Thể loại (CategoriesAdminController)**
> **Script:**
> 
> "CRUD category:
> - Quản lý Categories cho sách
> - Kiểm tra không xóa category có sách"

#### **3.2.5. Quản lý Sản phẩm (ProductsAdminController)**
> **Script:**
> 
> "CRUD sản phẩm văn phòng phẩm:
> - Thêm, sửa, xóa sản phẩm
> - Quản lý ProductCategory và ProductBrand
> - Set discount percent trực tiếp trên sản phẩm
> - Toggle IsActive status"

#### **3.2.6. Quản lý Khuyến mãi (DiscountsAdminController)**
> **Script:**
> 
> "CRUD discounts:
> - Tạo chương trình giảm giá cho sách
> - Set discount percent (0-99%)
> - Thiết lập StartDate và EndDate
> - Toggle IsActive
> - Một sách có thể có nhiều discount (chọn discount tốt nhất)"

#### **3.2.7. Quản lý Đơn hàng (OrdersAdminController)**
> **Script:**
> 
> "Quản lý orders:
> - **Index**: Danh sách tất cả đơn hàng
> - **Details**: Chi tiết đơn hàng, danh sách items
> - **Update Status**: Thay đổi trạng thái (Pending → Processing → Shipped → Delivered)
> - **Cancel Order**: Hủy đơn hàng (hoàn stock)"

#### **3.2.8. Quản lý Người dùng (UsersAdminController)**
> **Script:**
> 
> "Quản lý users:
> - **Index**: Danh sách tất cả người dùng
> - **Details**: Xem thông tin user, orders history
> - **EditRole**: Gán/bỏ role (Admin, Customer)
> - **Edit**: Sửa thông tin user (Email, PhoneNumber...)
> - **ChangePassword**: Đổi password cho user
> - **Delete**: Xóa user (kiểm tra có orders không)"

### 3.3. Tính năng Bổ sung

#### **3.3.1. API Endpoints (BooksAPIController)**
> **Script:**
> 
> "RESTful API cho external systems:
> - `GET /api/books`: Lấy danh sách sách (JSON)
> - `GET /api/books/{id}`: Lấy chi tiết sách
> - `POST /api/books`: Thêm sách mới (Admin only)
> - `PUT /api/books/{id}`: Cập nhật sách
> - `DELETE /api/books/{id}`: Xóa sách"

#### **3.3.2. Helper Classes**
> **Script:**
> 
> "Các helper class hỗ trợ:
> - **BookPriceInfo**: Tính toán giá discount, final price, amount saved
> - **UserInfoActionFilter**: Global filter load cart count cho header badge
> - **DatabaseInitializer**: Seed data khi khởi tạo database lần đầu"

#### **3.3.3. Custom Validation**
> **Script:**
> 
> "Custom attributes:
> - **PriceDivisibleBy100Attribute**: Validate giá sách phải chia hết cho 100
> - Data Annotations cho Models (Required, MaxLength, Range, DataType...)"

---

## IV. DEMO CHỨC NĂNG (10-12 phút)

### 4.1. Demo User Flow
> **Script:**
> 
> "Bây giờ em xin demo luồng sử dụng của khách hàng:

**Bước 1: Trang chủ**
- Truy cập `https://localhost:44365/`
- Xem sách mới nhất, sách giảm giá
- Scroll xuống xem tác giả, thương hiệu

**Bước 2: Đăng ký tài khoản**
- Click 'Đăng ký'
- Nhập Email, Password, Confirm Password, PhoneNumber, Address
- Submit → Tự động tạo tài khoản với role 'Customer'

**Bước 3: Đăng nhập**
- Nhập Email và Password
- Đăng nhập thành công → Hiển thị tên người dùng trên header

**Bước 4: Duyệt sách**
- Click 'Sách' trên menu
- Xem danh sách sách với pagination
- Click 'Chi tiết' để xem thông tin sách
- Xem giá gốc, giá discount, số lượng tồn

**Bước 5: Tìm kiếm**
- Nhập keyword, chọn thể loại, tác giả
- Kết quả tìm kiếm hiển thị

**Bước 6: Thêm vào giỏ hàng**
- Click 'Thêm vào giỏ' ở trang chi tiết
- Badge giỏ hàng tăng số lượng

**Bước 7: Xem giỏ hàng**
- Click icon giỏ hàng
- Xem danh sách items, tăng/giảm quantity
- Xóa item không muốn mua
- Xem tổng tiền

**Bước 8: Thanh toán**
- Click 'Thanh toán'
- Nhập thông tin giao hàng (tên, SĐT, địa chỉ)
- Click 'Đặt hàng'
- Hiển thị trang xác nhận đơn hàng

**Bước 9: Xem đơn hàng của tôi**
- Click 'Đơn hàng của tôi' trong menu
- Xem danh sách đơn hàng (OrderId, OrderDate, TotalAmount, Status)
- Click 'Chi tiết' xem items trong đơn hàng"

### 4.2. Demo Admin Flow
> **Script:**
> 
> "Tiếp theo em demo chức năng Admin:

**Bước 1: Đăng nhập Admin**
- Đăng xuất tài khoản customer
- Đăng nhập bằng tài khoản Admin (có role 'Admin')

**Bước 2: Truy cập Admin Area**
- URL: `https://localhost:44365/Admin`
- Hiển thị Dashboard với statistics

**Bước 3: Quản lý Sách**
- Click 'Quản lý Sách'
- Thêm sách mới:
  - Nhập Title, Price (phải chia hết 100), Stock, ISBN
  - Upload Image
  - Chọn Author, Category, Genre
  - Submit
- Sửa sách: Click 'Edit', thay đổi thông tin, Save
- Xóa sách: Click 'Delete', Confirm

**Bước 4: Quản lý Khuyến mãi**
- Click 'Khuyến mãi'
- Tạo discount mới:
  - Chọn sách
  - Nhập Discount Percent (0-99)
  - Chọn StartDate, EndDate
  - Set IsActive = true
  - Submit
- Kích hoạt/vô hiệu hóa discount

**Bước 5: Quản lý Đơn hàng**
- Click 'Đơn hàng'
- Xem danh sách orders
- Click 'Chi tiết' xem items
- Update status: Pending → Processing → Shipped → Delivered

**Bước 6: Quản lý Người dùng**
- Click 'Người dùng'
- Xem danh sách users
- Gán role Admin cho user
- Đổi password, sửa thông tin

**Bước 7: Quản lý Sản phẩm**
- Thêm văn phòng phẩm mới
- Set discount percent trực tiếp
- Toggle IsActive"

### 4.3. Demo Các Tính năng Đặc biệt
> **Script:**
> 
> "Một số điểm đặc biệt:

**1. Xử lý Discount:**
- Một sách có nhiều discount → Tự động chọn discount có DiscountPercent cao nhất
- Chỉ áp dụng discount đang active và trong khoảng thời gian

**2. Quản lý Stock:**
- Khi đặt hàng tự động trừ Stock
- Không cho đặt hàng nếu Stock = 0

**3. Error Handling:**
- Trang lỗi database thân thiện với hướng dẫn fix
- Defensive null checks tránh NullReferenceException

**4. Area-based Architecture:**
- Admin area tách biệt hoàn toàn
- Layout riêng cho Admin và User
- Route: `/Admin/ControllerName/Action`"

---

## V. CẤU HÌNH VÀ DEPLOYMENT (3-4 phút)

### 5.1. Cấu hình Development
> **Script:**
> 
> "**Web.config cho Development:**

```xml
<connectionStrings>
  <add name=\"BookstoreContext\" 
       connectionString=\"Data Source=(LocalDB)\\MSSQLLocalDB;
                         AttachDbFilename=|DataDirectory|\\BookstoreDB_CodeFirst.mdf;
                         Integrated Security=True\" 
       providerName=\"System.Data.SqlClient\" />
</connectionStrings>
```

**Chạy Migrations:**
```powershell
Enable-Migrations
Add-Migration InitialCreate
Update-Database
```

**Run locally:**
- IIS Express trên `https://localhost:44365/`
- Tự động restore NuGet packages
- Build project → F5 để chạy"

### 5.2. Cấu hình Production
> **Script:**
> 
> "**Web.Release.config cho Production:**

Sử dụng XML Transform để thay đổi connection string khi publish:

```xml
<connectionStrings>
  <add name=\"BookstoreContext\" 
       connectionString=\"SERVER_PRO_CONNECTION_STRING_HERE\" 
       xdt:Transform=\"SetAttributes\" 
       xdt:Locator=\"Match(name)\"/>
</connectionStrings>
```

**Publish:**
- Click chuột phải project → Publish
- Chọn profile: FTP hoặc Web Deploy
- Deploy lên hosting (ví dụ: ntempurl.com, SmarterASP.NET...)
- Run migrations trên server production"

### 5.3. Lưu ý về Security
> **Script:**
> 
> "Các biện pháp bảo mật:
- Password được hash tự động bởi ASP.NET Identity
- Cookie authentication với secure flags
- CSRF protection với `@Html.AntiForgeryToken()`
- SQL Injection prevention với Entity Framework parameterized queries
- Role-based authorization với `[Authorize(Roles = \"Admin\")]`
- Input validation với Data Annotations"

---

## VI. KẾT QUẢ ĐẠT ĐƯỢC VÀ HẠNH CHẠN (3-4 phút)

### 6.1. Kết quả đạt được
> **Script:**
> 
> "Nhóm em đã hoàn thành:

✅ **100% chức năng cơ bản:**
- Đầy đủ CRUD cho tất cả entities
- Authentication & Authorization hoàn chỉnh
- Shopping cart & Checkout flow
- Order management

✅ **Tính năng nâng cao:**
- Hệ thống discount linh hoạt
- Admin dashboard với statistics
- RESTful API endpoints
- Seed data tự động
- Custom validation attributes
- Error handling toàn diện

✅ **UI/UX:**
- Responsive design với Bootstrap 5
- User-friendly navigation
- Tách biệt Admin/User layout
- Pagination cho danh sách dài

✅ **Database:**
- Code-First với 20+ migrations
- Proper relationships và constraints
- Seed data đầy đủ cho demo

✅ **Deployment:**
- Đã deploy thành công lên hosting
- Hướng dẫn setup đầy đủ trong README"

### 6.2. Khó khăn gặp phải
> **Script:**
> 
> "Trong quá trình làm, nhóm em gặp một số khó khăn:

❌ **Vấn đề 1**: NullReferenceException khi truy cập `User.Identity`
→ **Giải pháp**: Thêm defensive null checks `User?.Identity?.IsAuthenticated`

❌ **Vấn đề 2**: Connection string khác nhau giữa local và hosting
→ **Giải pháp**: Sử dụng Web.Release.config Transform

❌ **Vấn đề 3**: Discount logic phức tạp (nhiều discount cho 1 sách)
→ **Giải pháp**: Tạo computed properties trong Model và BookPriceInfo helper

❌ **Vấn đề 4**: Stock management khi có nhiều user đặt hàng cùng lúc
→ **Giải pháp**: Transaction trong ProcessOrder method

❌ **Vấn đề 5**: Admin area routing conflicts
→ **Giải pháp**: Đăng ký AdminAreaRegistration với proper route order"

### 6.3. Hướng phát triển
> **Script:**
> 
> "Nếu có thời gian, nhóm em muốn phát triển thêm:

🔮 **Tương lai:**
- Payment gateway integration (VNPay, Momo...)
- Email notification cho order confirmation
- Real-time inventory updates với SignalR
- Review & Rating system cho sách
- Wishlist feature
- Advanced search với filters
- Export orders to Excel/PDF
- Dashboard analytics với charts (Chart.js)
- Multi-language support (i18n)
- Mobile app với Xamarin/MAUI"

---

## VII. KẾT LUẬN (2-3 phút)

### 7.1. Tổng kết
> **Script:**
> 
> "Qua đồ án này, nhóm em đã:

📚 **Kiến thức đạt được:**
- Nắm vững kiến trúc MVC pattern
- Thành thạo Entity Framework Code-First
- Hiểu sâu về ASP.NET Identity
- Kỹ năng thiết kế database
- Front-end development với Razor và Bootstrap
- Deployment và hosting ASP.NET app

💪 **Kỹ năng phát triển:**
- Làm việc nhóm với Git/GitHub
- Quản lý project và phân chia công việc
- Debug và troubleshooting
- Đọc documentation và học hỏi
- Code review và refactoring

🎯 **Sản phẩm:**
- Một website hoàn chỉnh, có thể sử dụng thực tế
- Code clean, có structure tốt
- Documentation đầy đủ
- Đã deploy thành công lên hosting"

### 7.2. Lời cảm ơn
> **Script:**
> 
> "Nhóm em xin chân thành cảm ơn:
- **Quý thầy cô** đã hướng dẫn và truyền đạt kiến thức trong suốt môn học
- **Các bạn** đã lắng nghe bài thuyết trình
- **Các thành viên trong nhóm** đã cùng nhau cố gắng hoàn thành đồ án

Em xin kết thúc phần thuyết trình và sẵn sàng trả lời các câu hỏi của quý thầy cô!"

---

## VIII. PHỤ LỤC - CÂU HỎI DỰ ĐOÁN & TRẢ LỜI

### Q1: Tại sao chọn ASP.NET MVC thay vì ASP.NET Core MVC?
> **Trả lời:**
> 
> "Nhóm em chọn ASP.NET MVC Framework vì:
> - Đây là yêu cầu của môn học
> - Tài liệu và examples phong phú hơn
> - Tương thích tốt với hosting miễn phí như SmarterASP.NET
> - Đủ mạnh cho quy mô dự án hiện tại
> 
> Tuy nhiên em nhận thức được ASP.NET Core là future, có performance tốt hơn và cross-platform."

### Q2: Entity Framework Code-First có ưu điểm gì so với Database-First?
> **Trả lời:**
> 
> "**Code-First advantages:**
> - Developer-centric: Code là single source of truth
> - Version control friendly: DB schema được track qua migrations
> - Dễ dàng rollback/upgrade schema
> - Tự động generate database
> - Linh hoạt trong development
> 
> **Database-First advantages:**
> - Tốt cho legacy databases
> - DBA có full control
> 
> Với dự án mới, Code-First phù hợp hơn."

### Q3: Làm thế nào để handle concurrent updates (race condition)?
> **Trả lời:**
> 
> "Hiện tại em sử dụng:
> - Entity Framework tracking changes tự động
> - Transaction trong ProcessOrder để ensure consistency
> - Kiểm tra Stock trước khi commit order
> 
> **Cải tiến có thể làm:**
> - Implement optimistic concurrency với `[Timestamp]` attribute
> - Locking mechanisms
> - Queue-based order processing"

### Q4: Có implement caching không?
> **Trả lời:**
> 
> "Hiện tại chưa implement caching do:
> - Quy mô dự án nhỏ
> - Data thay đổi thường xuyên (stock, orders)
> 
> **Có thể caching:**
> - Author list (ít thay đổi) → OutputCache
> - Category list → MemoryCache
> - Frequently accessed books → Redis Cache"

### Q5: Security measures nào được implement?
> **Trả lời:**
> 
> "**Security đã implement:**
> - ASP.NET Identity với password hashing (PBKDF2)
> - Cookie authentication với HttpOnly flag
> - Role-based authorization
> - AntiForgeryToken cho forms
> - Entity Framework parameterized queries (chống SQL Injection)
> - Input validation với Data Annotations
> - HTTPS trong production (SSL certificate)
> 
> **Có thể cải thiện:**
> - Two-factor authentication
> - Account lockout after failed attempts
> - CAPTCHA cho registration
> - Content Security Policy headers"

### Q6: Tại sao không dùng Repository Pattern?
> **Trả lời:**
> 
> "Nhóm em không implement Repository Pattern vì:
> - DbContext đã là một unit of work và repository
> - Dự án nhỏ, không cần abstraction layer thêm
> - Giữ code đơn giản, dễ maintain
> 
> Với dự án lớn hơn, em sẽ consider:
> - Generic Repository Pattern
> - Unit of Work Pattern
> - Dependency Injection với interfaces
> - Dễ testing và mocking"

### Q7: Testing strategy là gì?
> **Trả lời:**
> 
> "Nhóm em đã test:
> - **Manual testing**: Test từng chức năng trên UI
> - **Integration testing**: Test end-to-end flows (register → login → add to cart → checkout)
> - **Browser testing**: Test trên Chrome, Edge, Firefox
> - **Responsive testing**: Test trên mobile, tablet
> 
> **Chưa implement:**
> - Unit tests (nên dùng xUnit, Moq)
> - Automated UI tests (Selenium)
> - Load testing (để test concurrent users)
> 
> Đây là điểm cần cải thiện trong tương lai."

### Q8: Làm thế nào để scale application này?
> **Trả lời:**
> 
> "**Vertical scaling:**
> - Tăng server resources (CPU, RAM)
> - Optimize queries với indexes
> - Implement caching
> 
> **Horizontal scaling:**
> - Load balancer trước multiple web servers
> - Separate database server
> - Session state trong SQL Server hoặc Redis (thay vì InProc)
> - CDN cho static files (images, CSS, JS)
> 
> **Architecture changes:**
> - Microservices cho từng domain (Catalog, Order, Payment...)
> - Message queue cho async processing (RabbitMQ, Azure Service Bus)
> - Containerization với Docker
> - Kubernetes cho orchestration"

---

## IX. CHECKLIST TRƯỚC KHI THUYẾT TRÌNH

### Chuẩn bị kỹ thuật:
- [ ] Kiểm tra project build thành công
- [ ] Database có seed data đầy đủ
- [ ] Tạo sẵn 2 accounts: Admin và Customer
- [ ] Làm sạch giỏ hàng và orders cũ để demo
- [ ] Test tất cả chức năng một lần cuối
- [ ] Chuẩn bị slides PowerPoint (nếu cần)
- [ ] Screenshot các trang chính để backup
- [ ] Đảm bảo internet connection ổn định (nếu demo live)

### Chuẩn bị thuyết trình:
- [ ] Đọc script nhiều lần cho thuộc
- [ ] Luyện tập trước gương hoặc quay video
- [ ] Tính thời gian (đảm bảo không quá 30 phút)
- [ ] Chuẩn bị trả lời câu hỏi
- [ ] Chia role trong nhóm (ai nói phần nào, ai demo)
- [ ] Dress code chỉnh tề

### Trong khi thuyết trình:
- [ ] Nói rõ ràng, không quá nhanh
- [ ] Nhìn vào audience, không chỉ nhìn màn hình
- [ ] Tự tin, nở lời mỉm
- [ ] Demo từ từ, giải thích từng bước
- [ ] Nếu lỗi technical, xin lỗi và dùng backup (screenshot)
- [ ] Kết thúc với câu hỏi: "Em sẵn sàng trả lời câu hỏi của quý thầy cô!"

---

## X. TIPS THUYẾT TRÌNH HAY

### 1. Mở đầu ấn tượng
- Bắt đầu bằng một con số hoặc fact thú vị
- Ví dụ: "Theo thống kê, thị trường sách online Việt Nam tăng 40% mỗi năm..."

### 2. Storytelling
- Kể câu chuyện về quá trình làm dự án
- Ví dụ: "Ban đầu nhóm em gặp khó khăn khi..., nhưng sau khi nghiên cứu... em đã tìm ra giải pháp..."

### 3. Demo hiệu quả
- Chuẩn bị data đẹp (sách có ảnh đẹp, tên hay)
- Demo theo user journey thực tế
- Highlight những điểm đặc biệt

### 4. Tương tác
- Đặt câu hỏi rhetorical: "Các bạn có bao giờ mua sách online không?"
- Eye contact với audience

### 5. Kết thúc mạnh mẽ
- Nhắc lại key takeaways
- Call-to-action: "Em mong nhận được góp ý từ quý thầy cô để cải thiện dự án"

---

**CHÚC CÁC BẠN THUYẾT TRÌNH THÀNH CÔNG! 🎉📚💻**
