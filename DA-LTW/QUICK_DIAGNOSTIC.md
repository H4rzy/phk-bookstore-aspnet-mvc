# Quick Diagnostic Checklist

## 🔍 Xác Định Vấn Đề Nhanh

### Bước 1: Xác nhận đã re-publish chưa?

**Sau khi tôi fix Web.config, bạn CÓ re-publish lại từ Visual Studio chưa?**

- [ ] Chưa publish → **Action:** Publish ngay với Release mode
- [ ] Đã publish → Tiếp tục bước 2

---

### Bước 2: Upload test-check.html

1. Upload file `test-check.html` (vừa tạo) lên hosting
2. Truy cập: `http://duyphat-001-site1.ntempurl.com/test-check.html`

**Kết quả:**
- ✅ Nếu LOAD → Files đã upload OK, vấn đề là MVC/Database
- ❌ Nếu 500/404 → Files chưa upload hoặc IIS issue

---

### Bước 3: Test ASP.NET runtime

Truy cập: `http://duyphat-001-site1.ntempurl.com/test-minimal.aspx`

**Kết quả:**
- ✅ Nếu LOAD → ASP.NET OK, vấn đề là database
- ❌ Nếu 500 → Web.config có lỗi hoặc ASP.NET không chạy

---

### Bước 4: Test Homepage

Truy cập: `http://duyphat-001-site1.ntempurl.com/`

**Kết quả:**
- ✅ Nếu LOAD → Everything works!
- ❌ Nếu 500 → Database connection issue

---

## 🎯 Các Tình Huống & Giải Pháp

### Tình Huống A: test-check.html LOAD, test-minimal.aspx bị 500
**Vấn đề:** Web.config syntax error hoặc ASP.NET không được cấu hình đúng

**Giải pháp:**
1. Check Web.config syntax (XML well-formed không)
2. Verify .NET Framework 4.8 trong hosting panel
3. Kiểm tra lại có publish đúng file không

### Tình Huống B: test-minimal.aspx LOAD, homepage bị 500
**Vấn đề:** Database connection hoặc database không có tables

**Giải pháp:**
1. Upload `test-database.aspx`
2. Xem error cụ thể
3. Chạy SQL script từ `DATABASE_MIGRATION_GUIDE.md`

### Tình Huống C: Tất cả đều bị 500
**Vấn đề:** Files chưa upload hoặc hosting issue nghiêm trọng

**Giải pháp:**
1. Verify FTP connection
2. Check file permissions trên hosting
3. Contact hosting support

---

## 📋 Information Tôi Cần

Để giúp bạn chính xác, vui lòng cho tôi biết:

1. **Đã re-publish chưa?** Yes/No
2. **test-check.html** → Load được không?
3. **test-minimal.aspx** → Load được không?
4. **Homepage /** → Load được không?
5. **Hôm qua khi chạy tốt:**
   - Database có data không? (books, categories)
   - Hay homepage trống nhưng load được?

---

## ⚡ Quick Actions

### Nếu chưa re-publish:
```
1. Visual Studio → Right-click DA-LTW project
2. Publish → Select Release
3. Publish
4. Wait for completion
5. Test lại
```

### Nếu đã publish mà vẫn lỗi:
```bash
1. Upload test-check.html
2. Test từng trang theo thứ tự
3. Report kết quả
```
