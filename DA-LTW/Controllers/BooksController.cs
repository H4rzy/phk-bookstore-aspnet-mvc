using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using DA_LTW.Models;
using Microsoft.AspNet.Identity;

namespace DA_LTW.Controllers
{
    public class BooksController : Controller
    {
        private BookstoreContext db = new BookstoreContext();

        // GET: Books
        public ActionResult Index(string searchString, int? categoryId, int? authorId, int? genreId, int? minPrice, int? maxPrice, bool? onSale, string sortBy, int page = 1, int pageSize = 20)
        {
            // Load cart count for header badge
            if (User?.Identity != null && User.Identity.IsAuthenticated)
            {
                var userId = User.Identity.GetUserId();
                var cartCount = db.Carts.Where(c => c.UserId == userId).Sum(c => (int?)c.Quantity) ?? 0;
                Session["CartCount"] = cartCount;
            }

            

            // Get all books with related data
            var books = db.Books
                .Include(b => b.Category)
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .Include(b => b.Discounts)
                .AsQueryable();

            // Filter by sale books (books with active discounts)
            if (onSale.HasValue && onSale.Value)
            {
                var today = DateTime.Today;
                books = books.Where(b => b.Discounts.Any(d => 
                    d.IsActive && 
                    DbFunctions.TruncateTime(d.StartDate) <= today &&
                    DbFunctions.TruncateTime(d.EndDate) >= today));
                ViewBag.OnSale = true;
            }

            // Filter by search string
            if (!string.IsNullOrEmpty(searchString))
            {
                books = books.Where(b => b.Title.Contains(searchString) || 
                                    (b.Author != null && b.Author.Name.Contains(searchString)) || 
                                    b.Description.Contains(searchString));
                ViewBag.CurrentFilter = searchString;
            }

            // Filter by category
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                books = books.Where(b => b.CategoryId == categoryId.Value);
                ViewBag.CurrentCategory = categoryId.Value;
            }

            // Filter by author
            if (authorId.HasValue && authorId.Value > 0)
            {
                books = books.Where(b => b.AuthorID == authorId.Value);
                ViewBag.CurrentAuthor = authorId.Value;
                // Add author name for autocomplete input persistence
                var selectedAuthor = db.Authors.Find(authorId.Value);
                ViewBag.CurrentAuthorName = selectedAuthor?.Name ?? "";
            }

            // Filter by genre
            if (genreId.HasValue && genreId.Value > 0)
            {
                books = books.Where(b => b.GenreId == genreId.Value);
                ViewBag.CurrentGenre = genreId.Value;
            }

            // Filter by price range
            if (minPrice.HasValue)
            {
                books = books.Where(b => b.Price >= minPrice.Value);
                ViewBag.MinPrice = minPrice.Value;
            }

            if (maxPrice.HasValue)
            {
                books = books.Where(b => b.Price <= maxPrice.Value);
                ViewBag.MaxPrice = maxPrice.Value;
            }

            // Populate dropdowns
            // Filter categories by genre if genre is selected
            var categoriesQuery = db.Categories.Include(c => c.Genre).AsQueryable();
            if (genreId.HasValue && genreId.Value > 0)
            {
                categoriesQuery = categoriesQuery.Where(c => c.GenreId == genreId.Value);
            }
            ViewBag.Categories = new SelectList(categoriesQuery.OrderBy(c => c.Name), "CategoryId", "Name", categoryId);
            
            ViewBag.Authors = new SelectList(db.Authors.OrderBy(a => a.Name), "AuthorID", "Name", authorId);
            ViewBag.Genres = new SelectList(db.BookGenres.OrderBy(g => g.Name), "GenreId", "Name", genreId);

            // Apply sorting
            IOrderedQueryable<Book> orderedBooks;
            switch (sortBy)
            {
                case "price_asc":
                    orderedBooks = books.OrderBy(b => b.Price);
                    break;
                case "price_desc":
                    orderedBooks = books.OrderByDescending(b => b.Price);
                    break;
                case "newest":
                    orderedBooks = books.OrderByDescending(b => b.BookID);
                    break;
                case "title_desc":
                    orderedBooks = books.OrderByDescending(b => b.Title);
                    break;
                case "title_asc":
                default:
                    orderedBooks = books.OrderBy(b => b.Title);
                    sortBy = "title_asc"; // Set default
                    break;
            }
            
            ViewBag.CurrentSort = sortBy;
            
            // Get total count for pagination (materializes the count query)
            int totalBooks = orderedBooks.Count();
            
            // Calculate pagination (all operations here are in-memory, not LINQ to Entities)
            int totalPages = totalBooks > 0 ? (totalBooks + pageSize - 1) / pageSize : 1; // Integer division ceiling
            page = Math.Max(1, Math.Min(page, totalPages)); // Ensure page is in valid range
            
            // Get book list with pagination
            var bookList = orderedBooks
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            // Pass pagination info to view
            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalBooks = totalBooks;

            // Create discount dictionary and price info for active discounts
            var today2 = DateTime.Today;
            var discountDict = new Dictionary<int, Discount>();
            var priceInfoDict = new Dictionary<int, DA_LTW.Helpers.BookPriceInfo>();
            
            foreach (var book in bookList)
            {
                var activeDiscount = book.Discounts
                    .Where(d => d.IsActive && d.StartDate <= DateTime.Now && d.EndDate >= DateTime.Now)
                    .OrderByDescending(d => d.DiscountPercent)
                    .FirstOrDefault();
                
                if (activeDiscount != null)
                {
                    discountDict[book.BookID] = activeDiscount;
                }
                
                // Calculate price info for each book
                priceInfoDict[book.BookID] = DA_LTW.Helpers.BookPriceInfo.Calculate(book, activeDiscount);
            }
            
            ViewBag.Discounts = discountDict;
            ViewBag.PriceInfo = priceInfoDict;

            // Get the 10 newest books based on BookID (last 10 IDs)
            var newestBookIds = db.Books
                .OrderByDescending(b => b.BookID)
                .Take(10)
                .Select(b => b.BookID)
                .ToList();
            ViewBag.NewestBookIds = newestBookIds;

            return View(bookList);
        }

        // GET: Books/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Book book = db.Books
                .Include(b => b.Category)
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .Include(b => b.Discounts)
                .FirstOrDefault(b => b.BookID == id);

            if (book == null)
            {
                return HttpNotFound();
            }

            // Get active discount for this book
            var today = DateTime.Today;
            var activeDiscount = book.Discounts
                .Where(d => d.IsActive && 
                           d.StartDate.Date <= today &&
                           d.EndDate.Date >= today)
                .OrderByDescending(d => d.DiscountPercent)
                .FirstOrDefault();
            
            // Calculate price info
            var priceInfo = DA_LTW.Helpers.BookPriceInfo.Calculate(book, activeDiscount);
            ViewBag.PriceInfo = priceInfo;

            // Load ALL similar books from same genre (exclude current book)
            var similarBooks = db.Books
                .Include(b => b.Category)
                .Include(b => b.Author)
                .Include(b => b.Genre)
                .Where(b => b.GenreId == book.GenreId && b.BookID != id)
                .OrderBy(b => b.Title) // Sort by title
                .ToList(); // Get ALL books from same genre

            ViewBag.SimilarBooks = similarBooks;

            return View(book);
        }

        // GET: Books/Search
        public ActionResult Search(string searchString)
        {
            var books = db.Books.Include(b => b.Category).Include(b => b.Author).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                books = books.Where(b => b.Title.Contains(searchString) ||
                                        (b.Author != null && b.Author.Name.Contains(searchString)) ||
                                        b.Description.Contains(searchString) ||
                                        b.ISBN.Contains(searchString));
            }

            ViewBag.SearchString = searchString;
            return View(books.ToList());
        }

        // GET: Books/SearchSuggestions
        [HttpGet]
        public JsonResult SearchSuggestions(string query)
        {
            // Return empty results if query is too short
            if (string.IsNullOrEmpty(query) || query.Length < 2)
            {
                return Json(new { results = new List<object>() }, JsonRequestBehavior.AllowGet);
            }

            try
            {
                // Search for books matching the query (limit to 5 results)
                var bookResults = db.Books
                    .Include(b => b.Author)
                    .Where(b => b.Title.Contains(query) ||
                               (b.Author != null && b.Author.Name.Contains(query)))
                    .OrderBy(b => b.Title)
                    .Take(5)
                    .Select(b => new
                    {
                        id = b.BookID,
                        title = b.Title,
                        image = b.Image,
                        price = b.Price,
                        author = b.Author != null ? b.Author.Name : "",
                        type = "book"
                    })
                    .ToList();

                // Search for products matching the query (limit to 3 results)
                var productResults = db.Products
                    .Include(p => p.Brand)
                    .Include(p => p.Category)
                    .Where(p => p.Name.Contains(query) ||
                               (p.Brand != null && p.Brand.Name.Contains(query)) ||
                               (p.Category != null && p.Category.Name.Contains(query)))
                    .OrderBy(p => p.Name)
                    .Take(3)
                    .Select(p => new
                    {
                        id = p.ProductID,
                        title = p.Name,
                        image = p.Image,
                        price = p.Price,
                        author = p.Brand != null ? p.Brand.Name : "",
                        type = "product"
                    })
                    .ToList();

                // Combine results
                var combinedResults = new List<object>();
                combinedResults.AddRange(bookResults);
                combinedResults.AddRange(productResults);

                return Json(new { success = true, results = combinedResults }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: Books/AuthorSuggestions
        [HttpGet]
        public JsonResult AuthorSuggestions(string query, int? genreId)
        {
            // Return empty results if query is too short
            if (string.IsNullOrEmpty(query) || query.Length < 2)
            {
                return Json(new { results = new List<object>() }, JsonRequestBehavior.AllowGet);
            }

            try
            {
                // Get books query filtered by genre if provided
                var booksQuery = db.Books.Include(b => b.Author).AsQueryable();
                
                if (genreId.HasValue && genreId.Value > 0)
                {
                    booksQuery = booksQuery.Where(b => b.GenreId == genreId.Value);
                }
                
                // Get distinct authors from filtered books
                var results = booksQuery
                    .Where(b => b.Author != null && b.Author.Name.Contains(query))
                    .Select(b => b.Author)
                    .Distinct()
                    .OrderBy(a => a.Name)
                    .Take(10)
                    .Select(a => new
                    {
                        id = a.AuthorID,
                        name = a.Name
                    })
                    .ToList();

                return Json(new { success = true, results = results }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: Books/GetCategoriesByGenre
        [HttpGet]
        public JsonResult GetCategoriesByGenre(int? genreId)
        {
            try
            {
                var categories = db.Categories
                    .Include(c => c.Genre)
                    .AsQueryable();
                
                if (genreId.HasValue && genreId.Value > 0)
                {
                    categories = categories.Where(c => c.GenreId == genreId.Value);
                }
                
                var results = categories
                    .OrderBy(c => c.Name)
                    .Select(c => new
                    {
                        id = c.CategoryId,
                        name = c.Name
                    })
                    .ToList();
                
                return Json(new { success = true, results = results }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // GET: Books/ApiDemo
        public ActionResult ApiDemo()
        {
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
