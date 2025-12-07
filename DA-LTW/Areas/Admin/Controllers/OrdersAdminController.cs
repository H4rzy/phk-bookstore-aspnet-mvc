using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web.Mvc;
using DA_LTW.Models;

namespace DA_LTW.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class OrdersAdminController : Controller
    {
        private BookstoreContext db = new BookstoreContext();

        // GET: Admin/OrdersAdmin
        public ActionResult Index(string status, DateTime? fromDate, DateTime? toDate)
        {
            var orders = db.Orders.AsQueryable();

            // Filter by status
            if (!string.IsNullOrEmpty(status))
            {
                orders = orders.Where(o => o.Status == status);
                ViewBag.Status = status;
            }

            // Filter by date range
            if (fromDate.HasValue)
            {
                orders = orders.Where(o => o.OrderDate >= fromDate.Value);
                ViewBag.FromDate = fromDate.Value.ToString("yyyy-MM-dd");
            }

            if (toDate.HasValue)
            {
                var endDate = toDate.Value.AddDays(1);
                orders = orders.Where(o => o.OrderDate < endDate);
                ViewBag.ToDate = toDate.Value.ToString("yyyy-MM-dd");
            }

            // Prepare status list for dropdown
            ViewBag.StatusList = new SelectList(new[]
            {
                new { Value = "Pending", Text = "Đang chờ" },
                new { Value = "Processing", Text = "Đang xử lý" },
                new { Value = "Shipped", Text = "Đã gửi hàng" },
                new { Value = "Delivered", Text = "Đã giao hàng" },
                new { Value = "Cancelled", Text = "Đã hủy" }
            }, "Value", "Text");

            return View(orders.OrderByDescending(o => o.OrderDate).ToList());
        }

        // GET: Admin/OrdersAdmin/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            Order order = db.Orders
                .Include(o => o.OrderDetails.Select(od => od.Book))
                .Include(o => o.OrderDetails.Select(od => od.Product))
                .FirstOrDefault(o => o.OrderId == id);

            if (order == null)
            {
                return HttpNotFound();
            }

            // Status list for update
            ViewBag.StatusList = new SelectList(new[]
            {
                new { Value = "Pending", Text = "Đang chờ" },
                new { Value = "Processing", Text = "Đang xử lý" },
                new { Value = "Shipped", Text = "Đã gửi hàng" },
                new { Value = "Delivered", Text = "Đã giao hàng" },
                new { Value = "Cancelled", Text = "Đã hủy" }
            }, "Value", "Text", order.Status);

            return View(order);
        }

        // POST: Admin/OrdersAdmin/UpdateStatus/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateStatus(int id, string status)
        {
            var order = db.Orders.Find(id);
            if (order == null)
            {
                return HttpNotFound();
            }

            order.Status = status;
            db.Entry(order).State = EntityState.Modified;
            db.SaveChanges();

            TempData["SuccessMessage"] = "Đã cập nhật trạng thái đơn hàng thành công!";
            return RedirectToAction("Details", new { id = id });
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
