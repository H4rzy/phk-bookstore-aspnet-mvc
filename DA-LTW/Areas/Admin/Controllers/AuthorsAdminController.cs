using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using DA_LTW.Models;

namespace DA_LTW.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AuthorsAdminController : Controller
    {
        private BookstoreContext db = new BookstoreContext();

        public ActionResult Index()
        {
            return View(db.Authors.ToList());
        }

        // GET: Admin/AuthorsAdmin/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Author author = db.Authors
                .Include(a => a.Books)
                .FirstOrDefault(a => a.AuthorID == id);

            if (author == null)
            {
                return HttpNotFound();
            }

            return View(author);
        }

        // GET: Admin/AuthorsAdmin/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/AuthorsAdmin/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "AuthorID,Name,Biography,Image")] Author author)
        {
            if (ModelState.IsValid)
            {
                db.Authors.Add(author);
                db.SaveChanges();
                TempData["SuccessMessage"] = "Đã thêm tác giả thành công!";
                return RedirectToAction("Index");
            }

            return View(author);
        }

        // GET: Admin/AuthorsAdmin/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            
            Author author = db.Authors.Find(id);
            
            if (author == null)
            {
                return HttpNotFound();
            }
            
            return View(author);
        }

        // POST: Admin/AuthorsAdmin/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "AuthorID,Name,Biography,Image")] Author author)
        {
            if (ModelState.IsValid)
            {
                db.Entry(author).State = EntityState.Modified;
                db.SaveChanges();
                TempData["SuccessMessage"] = "Đã cập nhật tác giả thành công!";
                return RedirectToAction("Index");
            }
            
            return View(author);
        }

        // GET: Admin/AuthorsAdmin/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            
            Author author = db.Authors.Find(id);
            
            if (author == null)
            {
                return HttpNotFound();
            }
            
            // Check if author has books
            int bookCount = db.Books.Count(b => b.AuthorID == id);
            ViewBag.BookCount = bookCount;
            
            return View(author);
        }

        // POST: Admin/AuthorsAdmin/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            // Check if author has books
            int bookCount = db.Books.Count(b => b.AuthorID == id);
            
            if (bookCount > 0)
            {
                TempData["ErrorMessage"] = $"Không thể xóa tác giả này vì có {bookCount} sách đang sử dụng!";
                return RedirectToAction("Index");
            }
            
            Author author = db.Authors.Find(id);
            db.Authors.Remove(author);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Đã xóa tác giả thành công!";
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
