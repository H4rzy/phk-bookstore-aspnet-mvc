# 🎯 SCRIPT DEMO CHI TIẾT - HƯỚNG DẪN TỪNG CLICK

## PHẦN 1: DEMO LUỒNG KHÁCH HÀNG

### 🏠 BƯỚC 1: TRANG CHỦ
**URL**: `https://localhost:44365/`

> **Nội dung nói:**
> "Đây là trang chủ của website. Ở đây chúng ta có thể thấy..."

**Các thành phần trên trang:**
1. **Header (Thanh menu trên)**
   - Logo "PHK Bookstore" bên trái → Click vào sẽ quay về trang chủ
   - Menu: "Sách" | "Văn phòng phẩm" | "Tác giả" | "Về chúng tôi"
   - Bên phải: Icon giỏ hàng (có số badge), nút "Đăng nhập" | "Đăng ký"

2. **Banner chính** (Hero section)
   - Hình ảnh lớn giới thiệu nhà sách

3. **Sách mới nhất** (5 cuốn)
   - Hiển thị: Ảnh bìa, Tên sách, Tác giả, Giá
   - Mỗi sách có nút "Xem chi tiết"

4. **Carousel tác giả** 
   - Danh sách tác giả nổi bật với ảnh đại diện

5. **Sách đang giảm giá** (Sale section)
   - 10 sách có discount
   - Hiển thị giá gốc (gạch ngang) và giá sale
   - Label "Giảm X%"

6. **Sản phẩm văn phòng phẩm**
   - 10 sản phẩm khuyến mãi

---

### 📚 BƯỚC 2: XEM DANH SÁCH SÁCH
**Từ trang chủ → Click "Sách" trên menu**
**URL chuyển sang**: `https://localhost:44365/Books`

> **Nội dung nói:**
> "Click vào menu Sách, trang sẽ chuyển đến danh sách tất cả sách trong hệ thống..."

**Các thành phần:**
1. **Breadcrumb**: Trang chủ > Sách
2. **Bộ lọc bên trái**:
   - Tìm kiếm theo tên sách (Search box)
   - Filter theo thể loại (dropdown)
   - Filter theo tác giả (dropdown)
   - Nút "Áp dụng" để lọc

3. **Danh sách sách** (Grid layout):
   - Mỗi sách hiển thị: Ảnh, Tên, Tác giả, Giá, Nút "Chi tiết"
   - Pagination ở dưới: Trang 1, 2, 3... (mỗi trang 12 sách)

**Demo thao tác:**
- Click vào dropdown "Thể loại" → Chọn "Văn học" → Click "Áp dụng"
- Danh sách sẽ chỉ hiển thị sách thuộc thể loại Văn học

---

### 🔍 BƯỚC 3: XEM CHI TIẾT SÁCH
**Từ danh sách sách → Click nút "Chi tiết" của một cuốn sách**
**URL**: `https://localhost:44365/Books/Details/5` (ví dụ BookID = 5)

> **Nội dung nói:**
> "Click vào nút Chi tiết, chúng ta sẽ thấy đầy đủ thông tin về cuốn sách này..."

**Thông tin hiển thị:**
1. **Ảnh bìa sách** (bên trái, lớn)
2. **Thông tin chi tiết** (bên phải):
   - Tiêu đề sách
   - Tác giả (có link click được)
   - Thể loại
   - Giá gốc: 150,000 VNĐ
   - Giảm giá: 20% → Giá sau giảm: **120,000 VNĐ**
   - Tồn kho: 25 cuốn
   - ISBN: 978-xxx-xxx
   - Ngày xuất bản: 15/10/2023

3. **Mô tả sách** (phía dưới)
   - Đoạn văn giới thiệu nội dung

4. **Nút hành động**:
   - "Thêm vào giỏ hàng" (màu xanh, nổi bật)
   - "Quay lại danh sách"

**Demo thao tác:**
- Click "Thêm vào giỏ hàng"
- Thông báo: "Đã thêm vào giỏ hàng"
- Icon giỏ hàng trên header tăng số: 0 → 1

---

### 🛒 BƯỚC 4: XEM GIỎ HÀNG
**Click vào icon giỏ hàng trên header**
**URL**: `https://localhost:44365/Carts`

> **Nội dung nói:**
> "Bây giờ click vào icon giỏ hàng, chúng ta sẽ thấy những sản phẩm đã thêm..."

**Giao diện giỏ hàng:**
1. **Tiêu đề**: "Giỏ hàng của bạn"
2. **Bảng danh sách items**:

| Hình ảnh | Tên sản phẩm | Đơn giá | Số lượng | Thành tiền | Xóa |
|----------|--------------|---------|----------|------------|-----|
| [Ảnh] | Sách ABC | 120,000đ | [1] [+] [-] | 120,000đ | [X] |

3. **Chức năng**:
   - Nút [+]: Tăng số lượng
   - Nút [-]: Giảm số lượng
   - Nút [X]: Xóa khỏi giỏ
   - Số lượng tự động cập nhật qua AJAX

4. **Tổng kết** (bên phải):
   - Tạm tính: 120,000đ
   - **Tổng cộng: 120,000đ**
   - Nút "Tiếp tục mua hàng" | "Thanh toán"

**Demo thao tác:**
- Click nút [+] → Số lượng tăng 1→2, Thành tiền: 240,000đ
- Click nút [-] → Số lượng giảm 2→1
- Click "Thanh toán"

---

### 💳 BƯỚC 5: THANH TOÁN
**Từ giỏ hàng → Click "Thanh toán"**

⚠️ **LƯU Ý**: Nếu chưa đăng nhập → Redirect về trang Login

**URL**: `https://localhost:44365/Carts/Checkout`

> **Nội dung nói:**
> "Trang thanh toán yêu cầu nhập thông tin giao hàng..."

**Form nhập thông tin:**
1. **Thông tin người nhận**:
   - Tên người nhận: [____]
   - Số điện thoại: [____]
   - Địa chỉ giao hàng: [____________________]

2. **Thông tin đơn hàng** (bên phải):
   - Danh sách sản phẩm đã chọn
   - Tổng tiền: 240,000đ

3. **Nút hành động**:
   - "Quay lại giỏ hàng" | "Đặt hàng"

**Demo thao tác:**
- Nhập: Tên: "Nguyễn Văn A"
- SĐT: "0912345678"
- Địa chỉ: "123 Đường ABC, Quận 1, TP.HCM"
- Click "Đặt hàng"
- Chuyển đến trang xác nhận

---

### ✅ BƯỚC 6: XÁC NHẬN ĐƠN HÀNG
**URL**: `https://localhost:44365/Carts/OrderConfirmation/15` (OrderId = 15)

> **Nội dung nói:**
> "Đơn hàng đã được tạo thành công! Đây là thông tin đơn hàng..."

**Hiển thị:**
- ✅ Icon thành công
- "Cảm ơn bạn đã đặt hàng!"
- Mã đơn hàng: #15
- Ngày đặt: 15/12/2025 20:30
- Tổng tiền: 240,000đ
- Trạng thái: Đang xử lý
- Thông tin giao hàng
- Danh sách sản phẩm

**Nút**: "Về trang chủ" | "Xem đơn hàng của tôi"

---

### 👤 BƯỚC 7: ĐĂNG KÝ TÀI KHOẢN
**Click "Đăng ký" trên header**
**URL**: `https://localhost:44365/Account/Register`

> **Nội dung nói:**
> "Để sử dụng đầy đủ tính năng, chúng ta cần đăng ký tài khoản..."

**Form đăng ký:**
1. Email: [____@gmail.com]
2. Mật khẩu: [____] (tối thiểu 6 ký tự, có chữ hoa, số, ký tự đặc biệt)
3. Xác nhận mật khẩu: [____]
4. Số điện thoại: [____]
5. Địa chỉ: [____]
6. Nút "Đăng ký"

**Demo:**
- Nhập đầy đủ thông tin
- Click "Đăng ký"
- Tự động đăng nhập và quay về trang chủ
- Header thay đổi: Hiển thị "Xin chào, user@gmail.com" thay vì "Đăng nhập"

---

### 🔐 BƯỚC 8: ĐĂNG NHẬP
**Click "Đăng nhập" trên header**
**URL**: `https://localhost:44365/Account/Login`

**Form:**
1. Email: [____]
2. Mật khẩu: [____]
3. ☐ Ghi nhớ đăng nhập
4. Nút "Đăng nhập"
5. Link: "Chưa có tài khoản? Đăng ký ngay"

---

### 📦 BƯỚC 9: XEM ĐƠN HÀNG CỦA TÔI
**Sau khi đăng nhập → Click "Đơn hàng của tôi" trong menu dropdown user**
**URL**: `https://localhost:44365/Account/MyOrders`

> **Nội dung nói:**
> "Tại đây có thể xem tất cả đơn hàng đã đặt..."

**Bảng đơn hàng:**

| Mã ĐH | Ngày đặt | Tổng tiền | Trạng thái | Chi tiết |
|-------|----------|-----------|------------|----------|
| #15 | 15/12/2025 | 240,000đ | Đang xử lý | [Xem] |
| #14 | 10/12/2025 | 350,000đ | Đã giao | [Xem] |

**Click "Xem"** → Chuyển đến trang chi tiết đơn hàng

---

## PHẦN 2: DEMO LUỒNG ADMIN

### 🔑 BƯỚC 1: ĐĂNG NHẬP ADMIN
**Đăng xuất tài khoản customer → Đăng nhập tài khoản admin**

> **Nội dung nói:**
> "Bây giờ tôi sẽ đăng nhập bằng tài khoản admin để truy cập trang quản trị..."

**Sau khi đăng nhập admin, menu xuất hiện thêm**: "Quản trị"

---

### 🎛️ BƯỚC 2: VÀO TRANG ADMIN
**Click "Quản trị" trên menu**
**URL**: `https://localhost:44365/Admin`

> **Nội dung nói:**
> "Đây là trang Dashboard của admin, hiển thị thống kê tổng quan..."

**Dashboard hiển thị:**
1. **4 Cards thống kê**:
   - 📚 Tổng sách: 150
   - 📦 Đơn hàng: 45
   - 👥 Người dùng: 120
   - 💰 Doanh thu tháng: 50,000,000đ

2. **Menu bên trái**:
   - 📊 Dashboard
   - 📚 Quản lý Sách
   - ✍️ Quản lý Tác giả
   - 📂 Quản lý Thể loại
   - 📦 Quản lý Sản phẩm
   - 🎁 Quản lý Khuyến mãi
   - 🛒 Quản lý Đơn hàng
   - 👥 Quản lý Người dùng

---

### 📚 BƯỚC 3: QUẢN LÝ SÁCH
**Click "Quản lý Sách" menu bên trái**
**URL**: `https://localhost:44365/Admin/BooksAdmin`

> **Nội dung nói:**
> "Trang quản lý sách cho phép thêm, sửa, xóa sách..."

**Giao diện:**
1. **Nút "Thêm sách mới"** (màu xanh, góc phải)
2. **Bảng danh sách sách**:

| ID | Ảnh | Tiêu đề | Tác giả | Giá | Tồn kho | Hành động |
|----|-----|---------|---------|-----|---------|-----------|
| 5 | [img] | Sách ABC | Nguyễn Văn A | 150,000đ | 25 | [Sửa] [Xóa] [Chi tiết] |

3. **Pagination** ở dưới

---

### ➕ BƯỚC 4: THÊM SÁCH MỚI
**Click nút "Thêm sách mới"**
**URL**: `https://localhost:44365/Admin/BooksAdmin/Create`

**Form thêm sách:**
1. Tiêu đề: [____]
2. Tác giả: [Dropdown chọn]
3. Thể loại: [Dropdown chọn]
4. Giá: [____] (phải chia hết 100)
5. Tồn kho: [____]
6. ISBN: [____]
7. Ngày xuất bản: [Date picker]
8. Hình ảnh: [File upload]
9. Mô tả: [Text area]
10. Nút "Lưu" | "Hủy"

**Demo:**
- Nhập tất cả thông tin
- Upload ảnh
- Click "Lưu"
- Quay về danh sách, sách mới xuất hiện

---

### 🎁 BƯỚC 5: QUẢN LÝ KHUYẾN MÃI
**Click "Quản lý Khuyến mãi"**
**URL**: `https://localhost:44365/Admin/DiscountsAdmin`

**Giao diện:**
1. Nút "Tạo khuyến mãi mới"
2. **Bảng danh sách discount**:

| ID | Sách | % Giảm | Từ ngày | Đến ngày | Kích hoạt | Hành động |
|----|------|--------|---------|----------|-----------|-----------|
| 10 | Sách ABC | 20% | 01/12/2025 | 31/12/2025 | ✅ | [Sửa] [Xóa] |

**Tạo discount:**
- Click "Tạo khuyến mãi mới"
- Chọn sách (dropdown)
- Nhập % giảm: 20
- Chọn ngày bắt đầu: 01/12/2025
- Chọn ngày kết thúc: 31/12/2025
- Tick ✅ "Kích hoạt"
- Click "Lưu"

---

### 🛒 BƯỚC 6: QUẢN LÝ ĐƠN HÀNG
**Click "Quản lý Đơn hàng"**
**URL**: `https://localhost:44365/Admin/OrdersAdmin`

**Bảng đơn hàng:**

| Mã ĐH | Khách hàng | Ngày đặt | Tổng tiền | Trạng thái | Chi tiết |
|-------|------------|----------|-----------|------------|----------|
| #15 | user@gmail.com | 15/12/2025 | 240,000đ | Pending | [Xem] |

**Click "Xem" chi tiết đơn:**
- Thông tin khách hàng
- Địa chỉ giao hàng
- Danh sách sản phẩm
- **Dropdown cập nhật trạng thái**:
  - Pending → Processing → Shipped → Delivered
- Nút "Cập nhật trạng thái"

---

### 👥 BƯỚC 7: QUẢN LÝ NGƯỜI DÙNG
**Click "Quản lý Người dùng"**
**URL**: `https://localhost:44365/Admin/UsersAdmin`

**Bảng:**

| Email | Số ĐT | Vai trò | Ngày tạo | Hành động|
|-------|-------|---------|----------|----------|
| user@gmail.com | 0912345678 | Customer | 15/12/2025 | [Chi tiết] [Phân quyền] [Xóa] |

**Click "Phân quyền":**
- ☐ Admin
- ☑ Customer
- Nút "Lưu"

---

## TÓM TẮT NAVIGATION MAP

```
TRANG CHỦ (/)
├─ Click "Sách" → Danh sách sách (/Books)
│  └─ Click "Chi tiết" → Chi tiết sách (/Books/Details/5)
│     └─ Click "Thêm vào giỏ" → (Badge +1)
│
├─ Click "Văn phòng phẩm" → Danh sách sản phẩm (/Products)
│
├─ Click "Tác giả" → Danh sách tác giả (/Authors)
│  └─ Click tác giả → Chi tiết tác giả & sách của tác giả
│
├─ Click Icon giỏ hàng → Giỏ hàng (/Carts)
│  └─ Click "Thanh toán" → Checkout (/Carts/Checkout)
│     └─ Click "Đặt hàng" → Xác nhận (/Carts/OrderConfirmation/15)
│
├─ Click "Đăng ký" → Form đăng ký (/Account/Register)
│
├─ Click "Đăng nhập" → Form đăng nhập (/Account/Login)
│  └─ Đăng nhập thành công → Menu thay đổi
│     ├─ "Đơn hàng của tôi" → MyOrders (/Account/MyOrders)
│     ├─ "Sửa thông tin" → Edit Profile (/Account/EditProfile)
│     └─ "Đăng xuất" → Logout
│
└─ Click "Quản trị" (Admin only) → Admin Dashboard (/Admin)
   ├─ Quản lý Sách → /Admin/BooksAdmin
   ├─ Quản lý Tác giả → /Admin/AuthorsAdmin
   ├─ Quản lý Khuyến mãi → /Admin/DiscountsAdmin
   ├─ Quản lý Đơn hàng → /Admin/OrdersAdmin
   └─ Quản lý Người dùng → /Admin/UsersAdmin
```

---

## TIPS KHI DEMO

1. **Nói rõ ràng từng thao tác**: "Bây giờ tôi click vào nút này..."
2. **Giải thích kết quả**: "Sau khi click, trang chuyển đến..."
3. **Highlight điểm đặc biệt**: "Chú ý ở đây, số lượng giỏ hàng tự động tăng..."
4. **Scroll từ từ**: Cho audience thấy toàn bộ trang
5. **Zoom in khi cần**: Nếu chữ nhỏ, zoom trình duyệt lên 125%

**CHÚC BẠN DEMO THÀNH CÔNG! 🎉**
