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
    public class HomeController : Controller
    {
        private BookstoreContext db = new BookstoreContext();

        // GET: Home
        public ActionResult Index()
        {
            // Load cart count for header badge
            if (User.Identity.IsAuthenticated)
            {
                var userId = User.Identity.GetUserId();
                var cartCount = db.Carts.Where(c => c.UserId == userId).Sum(c => (int?)c.Quantity) ?? 0;
                Session["CartCount"] = cartCount;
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
            ViewBag.Authors = authors;

            // Get brands for carousel
            var brands = db.ProductBrands
                .Include(b => b.Products)
                .Where(b => b.IsActive)
                .OrderBy(b => b.Name)
                .ToList();
            ViewBag.Brands = brands;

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
