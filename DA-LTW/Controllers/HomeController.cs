using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DA_LTW.Models;
using Microsoft.AspNet.Identity;

namespace DA_LTW.Controllers
{
    [AllowAnonymous]
    public class HomeController : Controller
    {
        private BookstoreContext db = new BookstoreContext();

        // GET: Home
        public ActionResult Index()
        {
            try
            {
                // Load cart count for header badge - with defensive null checks
                if (User?.Identity?.IsAuthenticated == true)
                {
                    try
                    {
                        var userId = User.Identity.GetUserId();
                        if (!string.IsNullOrEmpty(userId))
                        {
                            var cartCount = db.Carts.Where(c => c.UserId == userId).Sum(c => (int?)c.Quantity) ?? 0;
                            Session["CartCount"] = cartCount;
                        }
                    }
                    catch
                    {
                        // Ignore cart count errors - not critical
                        Session["CartCount"] = 0;
                    }
                }

                // Get featured/latest books for home page (5 newest by BookID)
                var featuredBooks = db.Books
                    .Include(b => b.Category)
                    .Include(b => b.Author)
                    .OrderByDescending(b => b.BookID)
                    .Take(5)
                    .ToList();

                // Get authors for carousel
                var authors = db.Authors
                    .Include(a => a.Books)
                    .OrderBy(a => a.Name)
                    .ToList();
                ViewBag.Authors = authors ?? new List<Author>();

                // Get brands for carousel
                var brands = db.ProductBrands
                    .Include(b => b.Products)
                    .Where(b => b.IsActive)
                    .OrderBy(b => b.Name)
                    .ToList();
                ViewBag.Brands = brands ?? new List<ProductBrand>();

                // Get books with active discounts for sale section
                var booksWithDiscounts = db.Books
                    .Include(b => b.Category)
                    .Include(b => b.Author)
                    .Include(b => b.Discounts)
                    .Where(b => b.Discounts.Any(d => d.IsActive))
                    .OrderByDescending(b => b.PublicationDate)
                    .Take(10)
                    .ToList();

                // Create discount dictionary and price info
                var discountDict = new Dictionary<int, Discount>();
                var priceInfoDict = new Dictionary<int, DA_LTW.Helpers.BookPriceInfo>();
                
                var today = DateTime.Today;
                foreach (var book in booksWithDiscounts)
                {
                    // Get the best active discount (highest percent) that's currently valid
                    var activeDiscount = book.Discounts
                        .Where(d => d.IsActive && 
                                   d.StartDate.Date <= today &&
                                   d.EndDate.Date >= today)
                        .OrderByDescending(d => d.DiscountPercent)
                        .FirstOrDefault();
                    
                    if (activeDiscount != null)
                    {
                        discountDict[book.BookID] = activeDiscount;
                    }
                    
                    priceInfoDict[book.BookID] = DA_LTW.Helpers.BookPriceInfo.Calculate(book, activeDiscount);
                }

                ViewBag.SaleBooks = booksWithDiscounts;
                ViewBag.Discounts = discountDict;
                ViewBag.PriceInfo = priceInfoDict;

                // Get products (stationery, figures, bookmarks, toys)
                var products = db.Products
                    .Include(p => p.Category)
                    .Where(p => p.IsActive)
                    .OrderByDescending(p => p.CreatedDate)
                    .Take(10)
                    .ToList();
                ViewBag.Products = products;
                
                // Get products with discounts for promo section
                var saleProducts = db.Products
                    .Include(p => p.Category)
                    .Where(p => p.IsActive && p.DiscountPercent.HasValue && p.DiscountPercent > 0)
                    .OrderByDescending(p => p.DiscountPercent)
                    .Take(10)
                    .ToList();
                ViewBag.SaleProducts = saleProducts;

                return View(featuredBooks);
            }
            catch (Exception ex)
            {
                // Return HTML error page instead of View to avoid redirect
                return Content($@"
<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Lỗi Kết Nối Database - PHK Bookstore</title>
    <style>
        body {{ font-family: 'Segoe UI', Arial, sans-serif; background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); min-height: 100vh; padding: 20px; }}
        .container {{ max-width: 700px; margin: 50px auto; background: white; border-radius: 15px; box-shadow: 0 10px 40px rgba(0,0,0,0.2); overflow: hidden; }}
        .header {{ background: #e74c3c; color: white; padding: 30px; text-align: center; }}
        .header h1 {{ margin: 0; font-size: 28px; }}
        .content {{ padding: 30px; }}
        .error-msg {{ background: #fff3cd; border-left: 4px solid #ffc107; padding: 15px; margin: 20px 0; border-radius: 5px; }}
        .details {{ background: #f8f9fa; padding: 15px; border-radius: 5px; margin: 20px 0; font-family: 'Courier New', monospace; font-size: 13px; word-break: break-all; }}
        .steps {{ background: #e8f4f8; padding: 20px; border-radius: 5px; margin: 20px 0; }}
        .steps ol {{ margin: 10px 0; padding-left: 20px; }}
        .steps li {{ margin: 8px 0; }}
        .actions {{ text-align: center; margin-top: 30px; }}
        .btn {{ display: inline-block; padding: 12px 30px; background: #3498db; color: white; text-decoration: none; border-radius: 5px; margin: 5px; transition: all 0.3s; }}
        .btn:hover {{ background: #2980b9; transform: translateY(-2px); box-shadow: 0 5px 15px rgba(0,0,0,0.2); }}
        .btn-success {{ background: #27ae60; }}
        .btn-success:hover {{ background: #229954; }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>
            <h1>⚠️ Lỗi Kết Nối Database</h1>
        </div>
        <div class='content'>
            <div class='error-msg'>
                <strong>Thông báo:</strong> Không thể kết nối đến cơ sở dữ liệu. Website đang gặp sự cố khi truy cập database.
            </div>
            
            <div class='details'>
                <strong>Chi tiết kỹ thuật:</strong><br><br>
                {System.Web.HttpUtility.HtmlEncode(ex.Message)}
                <br><br>
                <strong>Connection String trong Web.config:</strong> Vui lòng kiểm tra cấu hình
            </div>
            
            <div class='steps'>
                <h3>🔧 Các Bước Khắc Phục:</h3>
                <ol>
                    <li>Kiểm tra <strong>connection string</strong> trong Web.config có đúng không</li>
                    <li>Đảm bảo <strong>SQL Server</strong> đang chạy và accessible</li>
                    <li>Verify <strong>database đã được tạo</strong> (chạy migrations nếu chưa)</li>
                    <li>Kiểm tra hosting có <strong>hỗ trợ SQL Server</strong> không</li>
                    <li>Test connection string bằng SQL Server Management Studio</li>
                </ol>
            </div>
            
            <div class='actions'>
                <a href='/Home/Test' class='btn btn-success'>✅ Test MVC Routing</a>
                <a href='/test.html' class='btn'>📄 Test Static HTML</a>
            </div>
        </div>
    </div>
</body>
</html>", "text/html");
            }
        }

        // GET: Home/About
        public ActionResult About()
        {
            ViewBag.Message = "Trang giới thiệu về nhà sách.";
            return View();
        }

        // GET: Home/Contact
        public ActionResult Contact()
        {
            ViewBag.Message = "Trang liên hệ.";
            return View();
        }

        // GET: Home/Team
        public ActionResult Team()
        {
            ViewBag.Message = "Thành viên nhóm và phân công công việc.";
            return View();
        }

        // GET: Home/Test - Simple test action without database dependency
        public ActionResult Test()
        {
            return Content("MVC is working! Server time: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
