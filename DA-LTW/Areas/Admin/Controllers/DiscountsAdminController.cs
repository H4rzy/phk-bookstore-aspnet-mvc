using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using DA_LTW.Models;

namespace DA_LTW.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class DiscountsAdminController : Controller
    {
        private BookstoreContext db = new BookstoreContext();

        // GET: Admin/DiscountsAdmin
        public ActionResult Index(bool? isActive)
        {
            var discounts = db.Discounts
                .Include(d => d.Book)
                .AsQueryable();

            // Filter by active status
            if (isActive.HasValue)
            {
                if (isActive.Value)
                {
                    // Show only active discounts
                    var now = DateTime.Now;
                    discounts = discounts.Where(d => d.IsActive && d.StartDate <= now && d.EndDate >= now);
                }
                else
                {
                    // Show inactive discounts
                    var now = DateTime.Now;
                    discounts = discounts.Where(d => !d.IsActive || d.StartDate > now || d.EndDate < now);
                }
                ViewBag.IsActive = isActive.Value;
            }

            return View(discounts.OrderByDescending(d => d.StartDate).ToList());
        }

        // GET: Admin/DiscountsAdmin/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Discount discount = db.Discounts
                .Include(d => d.Book)
                .FirstOrDefault(d => d.DiscountID == id);

            if (discount == null)
            {
                return HttpNotFound();
            }

            return View(discount);
        }

        // GET: Admin/DiscountsAdmin/Create
        public ActionResult Create(int? bookId)
        {
            ViewBag.BookID = new SelectList(db.Books.OrderBy(b => b.Title), "BookID", "Title");
            
            // Set default values
            var discount = new Discount
            {
                StartDate = DateTime.Now,
                EndDate = DateTime.Now.AddMonths(1),
                IsActive = true
            };
            
            // If bookId is provided, load book details for pre-selection
            if (bookId.HasValue)
            {
                var book = db.Books.Find(bookId.Value);
                if (book != null)
                {
                    ViewBag.PreselectedBookId = book.BookID;
                    ViewBag.PreselectedBookTitle = book.Title;
                    ViewBag.PreselectedBookImage = book.Image;
                    ViewBag.PreselectedBookPrice = book.Price;
                }
            }
            
            return View(discount);
        }

        // GET: Admin/DiscountsAdmin/CheckExistingDiscount
        [HttpGet]
        public JsonResult CheckExistingDiscount(int bookId)
        {
            try
            {
                var now = DateTime.Now;
                var existingDiscounts = db.Discounts
                    .Where(d => d.BookID == bookId && d.IsActive && d.EndDate >= now)
                    .OrderByDescending(d => d.StartDate)
                    .Select(d => new
                    {
                        discountId = d.DiscountID,
                        discountPercent = d.DiscountPercent,
                        startDate = d.StartDate,
                        endDate = d.EndDate,
                        isCurrentlyValid = d.StartDate <= now && d.EndDate >= now
                    })
                    .ToList();

                if (existingDiscounts.Any())
                {
                    return Json(new
                    {
                        success = true,
                        hasDiscount = true,
                        discounts = existingDiscounts
                    }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { success = true, hasDiscount = false }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        // POST: Admin/DiscountsAdmin/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "DiscountID,BookID,DiscountPercent,StartDate,EndDate,IsActive")] Discount discount, bool replaceExisting = false)
        {
            // Custom validation for dates
            if (discount.EndDate <= discount.StartDate)
            {
                ModelState.AddModelError("EndDate", "Ngày kết thúc phải sau ngày bắt đầu");
            }

            if (ModelState.IsValid)
            {
                // Only check for existing discount if a specific book is selected
                if (discount.BookID.HasValue)
                {
                    var now = DateTime.Now;
                    // Check if book already has active discounts
                    var existingDiscounts = db.Discounts
                        .Where(d => d.BookID == discount.BookID && d.IsActive && d.EndDate >= now)
                        .ToList();

                    if (existingDiscounts.Any())
                    {
                        if (replaceExisting)
                        {
                            // Delete existing discounts
                            foreach (var existing in existingDiscounts)
                            {
                                db.Discounts.Remove(existing);
                            }
                            db.SaveChanges();
                            
                            // Add new discount
                            db.Discounts.Add(discount);
                            db.SaveChanges();
                            TempData["SuccessMessage"] = $"Đã thay thế {existingDiscounts.Count} khuyến mãi cũ và thêm khuyến mãi mới thành công!";
                            return RedirectToAction("Index");
                        }
                        else
                        {
                            ModelState.AddModelError("BookID", "Sách này đã có khuyến mãi. Vui lòng chọn 'Thay thế khuyến mãi cũ' nếu muốn thay đổi.");
                        }
                    }
                    else
                    {
                        // No existing discount, add new one
                        db.Discounts.Add(discount);
                        db.SaveChanges();
                        TempData["SuccessMessage"] = "Đã thêm khuyến mãi thành công!";
                        return RedirectToAction("Index");
                    }
                }
                else
                {
                    // General discount (no specific book), no conflict check needed
                    db.Discounts.Add(discount);
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Đã thêm khuyến mãi chung thành công!";
                    return RedirectToAction("Index");
                }
            }

            ViewBag.BookID = new SelectList(db.Books.OrderBy(b => b.Title), "BookID", "Title", discount.BookID);
            return View(discount);
        }

        // GET: Admin/DiscountsAdmin/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Discount discount = db.Discounts.Find(id);

            if (discount == null)
            {
                return HttpNotFound();
            }

            ViewBag.BookID = new SelectList(db.Books.OrderBy(b => b.Title), "BookID", "Title", discount.BookID);
            return View(discount);
        }

        // POST: Admin/DiscountsAdmin/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "DiscountID,BookID,DiscountPercent,StartDate,EndDate,IsActive")] Discount discount)
        {
            // Custom validation for dates
            if (discount.EndDate <= discount.StartDate)
            {
                ModelState.AddModelError("EndDate", "Ngày kết thúc phải sau ngày bắt đầu");
            }

            if (ModelState.IsValid)
            {
                // Check if book already has another active discount in the same period
                var existingDiscount = db.Discounts
                    .Where(d => d.BookID == discount.BookID && d.IsActive && d.DiscountID != discount.DiscountID)
                    .Where(d => (d.StartDate <= discount.EndDate && d.EndDate >= discount.StartDate))
                    .FirstOrDefault();

                if (existingDiscount != null)
                {
                    ModelState.AddModelError("BookID", "Sách này đã có khuyến mãi khác trong khoảng thời gian này");
                }
                else
                {
                    db.Entry(discount).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["SuccessMessage"] = "Đã cập nhật khuyến mãi thành công!";
                    return RedirectToAction("Index");
                }
            }

            ViewBag.BookID = new SelectList(db.Books.OrderBy(b => b.Title), "BookID", "Title", discount.BookID);
            return View(discount);
        }

        // GET: Admin/DiscountsAdmin/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Discount discount = db.Discounts
                .Include(d => d.Book)
                .FirstOrDefault(d => d.DiscountID == id);

            if (discount == null)
            {
                return HttpNotFound();
            }

            return View(discount);
        }

        // POST: Admin/DiscountsAdmin/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Discount discount = db.Discounts.Find(id);
            db.Discounts.Remove(discount);
            db.SaveChanges();
            TempData["SuccessMessage"] = "Đã xóa khuyến mãi thành công!";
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
