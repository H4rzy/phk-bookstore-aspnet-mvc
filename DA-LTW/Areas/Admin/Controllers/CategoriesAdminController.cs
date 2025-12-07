using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using DA_LTW.Models;

namespace DA_LTW.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class CategoriesAdminController : Controller
    {
        private BookstoreContext db = new BookstoreContext();

        // GET: Admin/CategoriesAdmin
        public ActionResult Index()
        {
            var categories = db.Categories
                .Select(c => new
                {
                    Category = c,
                    BookCount = c.Books.Count()
                })
                .ToList()
                .Select(x => new
                {
                    x.Category,
                    x.BookCount
                });

            return View(db.Categories.ToList());
        }

        // GET: Admin/CategoriesAdmin/Create
        public ActionResult Create()
        {
            ViewBag.GenreId = new SelectList(db.BookGenres.OrderBy(g => g.Name), "GenreId", "Name");
            return View();
        }

        // POST: Admin/CategoriesAdmin/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "CategoryId,Name,GenreId")] Category category)
        {
            if (ModelState.IsValid)
            {
                db.Categories.Add(category);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Đã thêm thể loại thành công!";
                return RedirectToAction("Index");
            }

            ViewBag.GenreId = new SelectList(db.BookGenres.OrderBy(g => g.Name), "GenreId", "Name", category.GenreId);
            return View(category);
        }

        // GET: Admin/CategoriesAdmin/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            
            Category category = db.Categories.Find(id);
            
            if (category == null)
            {
                return HttpNotFound();
            }
            
            ViewBag.GenreId = new SelectList(db.BookGenres.OrderBy(g => g.Name), "GenreId", "Name", category.GenreId);
            return View(category);
        }

        // POST: Admin/CategoriesAdmin/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "CategoryId,Name,GenreId")] Category category)
        {
            if (ModelState.IsValid)
            {
                db.Entry(category).State = EntityState.Modified;
                db.SaveChanges();
                TempData["SuccessMessage"] = "Đã cập nhật thể loại thành công!";
                return RedirectToAction("Index");
            }
            
            ViewBag.GenreId = new SelectList(db.BookGenres.OrderBy(g => g.Name), "GenreId", "Name", category.GenreId);
            return View(category);
        }

        // GET: Admin/CategoriesAdmin/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            
            Category category = db.Categories
                .Include(c => c.Genre)
                .FirstOrDefault(c => c.CategoryId == id);
            
            if (category == null)
            {
                return HttpNotFound();
            }
            
            // Check if category has books
            int bookCount = db.Books.Count(b => b.CategoryId == id);
            ViewBag.BookCount = bookCount;
            
            return View(category);
        }

        // POST: Admin/CategoriesAdmin/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            // Check if category has books
            int bookCount = db.Books.Count(b => b.CategoryId == id);
            
            if (bookCount > 0)
            {
                TempData["ErrorMessage"] = $"Không thể xóa thể loại này vì có {bookCount} sách đang sử dụng!";
                return RedirectToAction("Index");
            }
            
            Category category = db.Categories.Find(id);
            db.Categories.Remove(category);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Đã xóa thể loại thành công!";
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
