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
    public class AuthorsController : Controller
    {
        private BookstoreContext db = new BookstoreContext();

        // GET: Authors
        public ActionResult Index()
        {
            // Load cart count for header badge
            if (User?.Identity != null && User.Identity.IsAuthenticated)
            {
                var userId = User.Identity.GetUserId();
                var cartCount = db.Carts.Where(c => c.UserId == userId).Sum(c => (int?)c.Quantity) ?? 0;
                Session["CartCount"] = cartCount;
            }

            // Get all authors with their books
            var authors = db.Authors
                .Include(a => a.Books)
                .OrderBy(a => a.Name)
                .ToList();

            // Create a dictionary with book counts for each author
            var authorBookCounts = authors.ToDictionary(
                a => a.AuthorID,
                a => a.Books != null ? a.Books.Count : 0
            );

            ViewBag.AuthorBookCounts = authorBookCounts;

            return View(authors);
        }

        // GET: Authors/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }
            Author author = db.Authors.Include(a => a.Books).FirstOrDefault(a => a.AuthorID == id);
            if (author == null)
            {
                return HttpNotFound();
            }

            // Load cart count
            if (User?.Identity != null && User.Identity.IsAuthenticated)
            {
                var userId = User.Identity.GetUserId();
                var cartCount = db.Carts.Where(c => c.UserId == userId).Sum(c => (int?)c.Quantity) ?? 0;
                Session["CartCount"] = cartCount;
            }

            // Get other authors for carousel
            var otherAuthors = db.Authors
                .Where(a => a.AuthorID != id)
                .OrderBy(x => Guid.NewGuid()) // Randomize
                .Take(10)
                .ToList();
            ViewBag.OtherAuthors = otherAuthors;

            // Calculate price info for books with discounts
            var today = DateTime.Now;
            var priceInfoDict = new Dictionary<int, DA_LTW.Helpers.BookPriceInfo>();
            
            if (author.Books != null)
            {
                foreach (var book in author.Books)
                {
                    // Load discounts for this book
                    var bookWithDiscounts = db.Books
                        .Include(b => b.Discounts)
                        .FirstOrDefault(b => b.BookID == book.BookID);
                    
                    if (bookWithDiscounts != null && bookWithDiscounts.Discounts != null)
                    {
                        // Get the best active discount
                        var activeDiscount = bookWithDiscounts.Discounts
                            .Where(d => d.IsActive && 
                                       d.StartDate.Date <= today &&
                                       d.EndDate.Date >= today)
                            .OrderByDescending(d => d.DiscountPercent)
                            .FirstOrDefault();
                        
                        var priceInfo = DA_LTW.Helpers.BookPriceInfo.Calculate(book, activeDiscount);
                        priceInfoDict[book.BookID] = priceInfo;
                    }
                    else
                    {
                        // No discounts
                        var priceInfo = DA_LTW.Helpers.BookPriceInfo.Calculate(book, null);
                        priceInfoDict[book.BookID] = priceInfo;
                    }
                }
            }
            
            ViewBag.PriceInfo = priceInfoDict;

            return View(author);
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
