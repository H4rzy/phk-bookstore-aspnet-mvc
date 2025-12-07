using System;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using DA_LTW.Models;

namespace DA_LTW.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HomeAdminController : Controller
    {
        private BookstoreContext db = new BookstoreContext();
        private ApplicationDbContext userDb = new ApplicationDbContext();

        // GET: Admin/HomeAdmin
        public ActionResult Index()
        {
            // Statistics - Books & Products
            ViewBag.TotalBooks = db.Books.Count();
            ViewBag.TotalProducts = db.Products.Count();
            ViewBag.TotalCategories = db.Categories.Count();
            ViewBag.TotalAuthors = db.Authors.Count();
            
            // Orders & Users
            ViewBag.TotalOrders = db.Orders.Count();
            ViewBag.TotalUsers = userDb.Users.Count();
            
            // Revenue
            ViewBag.TotalRevenue = db.Orders
                .Where(o => o.Status != "Cancelled")
                .Sum(o => (decimal?)o.TotalAmount) ?? 0;
            
            // Pending orders count
            ViewBag.PendingOrders = db.Orders.Count(o => o.Status == "Pending");
            
            // Discounts
            var now = DateTime.Now;
            ViewBag.TotalDiscounts = db.Discounts.Count();
            ViewBag.ActiveDiscounts = db.Discounts.Count(d => d.IsActive && d.StartDate <= now && d.EndDate >= now);
            
            // Recent orders (last 10)
            var recentOrders = db.Orders
                .OrderByDescending(o => o.OrderDate)
                .Take(10)
                .ToList();
            
            // Low stock items (books and products with stock <= 5)
            ViewBag.LowStockBooks = db.Books
                .Include(b => b.Author)
                .Include(b => b.Category)
                .Where(b => b.Stock <= 5)
                .OrderBy(b => b.Stock)
                .Take(10)
                .ToList();
                
            ViewBag.LowStockProducts = db.Products
                .Include(p => p.Category)
                .Include(p => p.Brand)
                .Where(p => p.Stock <= 5)
                .OrderBy(p => p.Stock)
                .Take(10)
                .ToList();
            
            return View(recentOrders);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
                userDb.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
