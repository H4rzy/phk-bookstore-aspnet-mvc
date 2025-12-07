using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using DA_LTW.Models;

namespace DA_LTW.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class BooksAdminController : Controller
    {
        private BookstoreContext db = new BookstoreContext();

        // GET: Admin/BooksAdmin
        public ActionResult Index(string searchString, int? categoryId, int? authorId)
        {
            var books = db.Books.Include(b => b.Category).Include(b => b.Author).AsQueryable();

            // Search
            if (!string.IsNullOrEmpty(searchString))
            {
                books = books.Where(b => b.Title.Contains(searchString) || 
                                        b.ISBN.Contains(searchString));
                ViewBag.SearchString = searchString;
            }

            // Filter by category
            if (categoryId.HasValue && categoryId.Value > 0)
            {
                books = books.Where(b => b.CategoryId == categoryId.Value);
                ViewBag.CategoryId = categoryId.Value;
            }

            // Filter by author
            if (authorId.HasValue && authorId.Value > 0)
            {
                books = books.Where(b => b.AuthorID == authorId.Value);
                ViewBag.AuthorId = authorId.Value;
            }

            // Dropdowns
            ViewBag.Categories = new SelectList(db.Categories.OrderBy(c => c.Name), "CategoryId", "Name");
            ViewBag.Authors = new SelectList(db.Authors.OrderBy(a => a.Name), "AuthorID", "Name");

            return View(books.OrderBy(b => b.Title).ToList());
        }

        // GET: Admin/BooksAdmin/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            
            Book book = db.Books
                .Include(b => b.Category)
                .Include(b => b.Author)
                .FirstOrDefault(b => b.BookID == id);
            
            if (book == null)
            {
                return HttpNotFound();
            }
            
            return View(book);
        }

        // GET: Admin/BooksAdmin/Create
        public ActionResult Create()
        {
            ViewBag.CategoryId = new SelectList(db.Categories.OrderBy(c => c.Name), "CategoryId", "Name");
            ViewBag.Authors = db.Authors.OrderBy(a => a.Name).Select(a => a.Name).ToList();
            return View();
        }

        // POST: Admin/BooksAdmin/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "BookID,Title,Price,Image,Description,Stock,PublicationDate,ISBN,CategoryId")] Book book, string authorName)
        {
            if (ModelState.IsValid)
            {
                // Handle author - create if doesn't exist
                if (!string.IsNullOrWhiteSpace(authorName))
                {
                    var author = db.Authors.FirstOrDefault(a => a.Name.Equals(authorName, StringComparison.OrdinalIgnoreCase));
                    if (author == null)
                    {
                        author = new Author { Name = authorName.Trim() };
                        db.Authors.Add(author);
                        db.SaveChanges();
                    }
                    book.AuthorID = author.AuthorID;
                }
                
                db.Books.Add(book);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Đã thêm sách thành công!";
                return RedirectToAction("Index");
            }

            ViewBag.CategoryId = new SelectList(db.Categories.OrderBy(c => c.Name), "CategoryId", "Name", book.CategoryId);
            ViewBag.Authors = db.Authors.OrderBy(a => a.Name).Select(a => a.Name).ToList();
            return View(book);
        }

        // GET: Admin/BooksAdmin/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            
            Book book = db.Books.Find(id);
            
            if (book == null)
            {
                return HttpNotFound();
            }
            
            ViewBag.CategoryId = new SelectList(db.Categories.OrderBy(c => c.Name), "CategoryId", "Name", book.CategoryId);
            ViewBag.AuthorID = new SelectList(db.Authors.OrderBy(a => a.Name), "AuthorID", "Name", book.AuthorID);
            ViewBag.GenreId = new SelectList(db.BookGenres.OrderBy(g => g.Name), "GenreId", "Name", book.GenreId);
            
            // Load discounts for this book
            ViewBag.Discounts = db.Discounts
                .Where(d => d.BookID == id)
                .OrderByDescending(d => d.StartDate)
                .ToList();
            
            // Load available discounts (BookID = null) that can be assigned
            ViewBag.AvailableDiscounts = new SelectList(
                db.Discounts
                    .Where(d => d.BookID == null && d.IsActive)
                    .OrderByDescending(d => d.StartDate)
                    .ToList(),
                "DiscountID",
                "DiscountPercent"
            );
            
            return View(book);
        }

        // POST: Admin/BooksAdmin/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "BookID,Title,Price,Image,Description,Stock,PublicationDate,ISBN,AuthorID,CategoryId,GenreId")] Book book, int? selectedDiscountId)
        {
            if (ModelState.IsValid)
            {
                db.Entry(book).State = EntityState.Modified;
                db.SaveChanges();
                
                // Assign selected discount to this book if one was chosen
                if (selectedDiscountId.HasValue)
                {
                    var discount = db.Discounts.Find(selectedDiscountId.Value);
                    if (discount != null && discount.BookID == null)
                    {
                        discount.BookID = book.BookID;
                        db.Entry(discount).State = EntityState.Modified;
                        db.SaveChanges();
                        TempData["SuccessMessage"] = "Đã cập nhật sách và gán khuyến mãi thành công!";
                    }
                    else
                    {
                        TempData["SuccessMessage"] = "Đã cập nhật sách thành công!";
                    }
                }
                else
                {
                    TempData["SuccessMessage"] = "Đã cập nhật sách thành công!";
                }
                
                return RedirectToAction("Index");
            }
            
            ViewBag.CategoryId = new SelectList(db.Categories.OrderBy(c => c.Name), "CategoryId", "Name", book.CategoryId);
            ViewBag.AuthorID = new SelectList(db.Authors.OrderBy(a => a.Name), "AuthorID", "Name", book.AuthorID);
            ViewBag.GenreId = new SelectList(db.BookGenres.OrderBy(g => g.Name), "GenreId", "Name", book.GenreId);
            
            // Reload available discounts for form re-display
            ViewBag.AvailableDiscounts = new SelectList(
                db.Discounts
                    .Where(d => d.BookID == null && d.IsActive)
                    .OrderByDescending(d => d.StartDate)
                    .ToList(),
                "DiscountID",
                "DiscountPercent"
            );
            
            return View(book);
        }

        // GET: Admin/BooksAdmin/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            
            Book book = db.Books
                .Include(b => b.Category)
                .Include(b => b.Author)
                .FirstOrDefault(b => b.BookID == id);
            
            if (book == null)
            {
                return HttpNotFound();
            }
            
            return View(book);
        }

        // POST: Admin/BooksAdmin/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Book book = db.Books.Find(id);
            db.Books.Remove(book);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Đã xóa sách thành công!";
            return RedirectToAction("Index");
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
