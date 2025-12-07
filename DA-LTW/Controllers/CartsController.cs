using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using DA_LTW.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;

namespace DA_LTW.Controllers
{
    [Authorize]
    public class CartsController : Controller
    {
        private BookstoreContext db = new BookstoreContext();

        // GET: Carts
        public ActionResult Index()
        {
            string userId = User.Identity.GetUserId();
            var cartItems = db.Carts
                .Include(c => c.Book)
                .Include(c => c.Book.Author)
                .Include(c => c.Book.Category)
                .Include(c => c.Product)
                .Include(c => c.Product.Category)
                .Include(c => c.Product.Brand)
                .Where(c => c.UserId == userId)
                .ToList();

            // Check if user has set address for delivery
            var userManager = HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            var user = userManager.FindById(userId);
            ViewBag.HasAddress = !string.IsNullOrWhiteSpace(user?.Address);

            return View(cartItems);
        }

        // POST: Carts/AddToCart
        [HttpPost]
        public ActionResult AddToCart(int bookId, int quantity = 1)
        {
            if (!Request.IsAuthenticated)
            {
                if (Request.IsAjaxRequest())
                {
                    return Json(new { success = false, message = "Vui lòng đăng nhập để thêm vào giỏ hàng!" });
                }
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để thêm vào giỏ hàng!";
                return RedirectToAction("Login", "Account");
            }

            var userId = User.Identity.GetUserId();
            var book = db.Books.Find(bookId);

            if (book == null)
            {
                if (Request.IsAjaxRequest())
                {
                    return Json(new { success = false, message = "Không tìm thấy sách!" });
                }
                TempData["ErrorMessage"] = "Không tìm thấy sách!";
                return RedirectToAction("Index", "Books");
            }

            // Check stock
            if (book.Stock < quantity)
            {
                if (Request.IsAjaxRequest())
                {
                    return Json(new { success = false, message = "Sách không đủ tồn kho!" });
                }
                TempData["ErrorMessage"] = "Sách không đủ tồn kho!";
                return RedirectToAction("Details", "Books", new { id = bookId });
            }

            var cartItem = db.Carts.FirstOrDefault(c => c.UserId == userId && c.BookID == bookId);

            if (cartItem != null)
            {
                cartItem.Quantity += quantity;
            }
            else
            {
                cartItem = new Cart
                {
                    UserId = userId,
                    BookID = bookId,
                    Quantity = quantity
                };
                db.Carts.Add(cartItem);
            }

            db.SaveChanges();

            // Update cart count in session
            var cartCount = db.Carts.Where(c => c.UserId == userId).Sum(c => (int?)c.Quantity) ?? 0;
            Session["CartCount"] = cartCount;

            if (Request.IsAjaxRequest())
            {
                return Json(new { success = true, message = "Đã thêm sách vào giỏ hàng!", cartCount = cartCount });
            }

            TempData["SuccessMessage"] = "Đã thêm sách vào giỏ hàng!";
            return RedirectToAction("Index");
        }

        // POST: Carts/AddProductToCart
        [HttpPost]
        public ActionResult AddProductToCart(int productId, int quantity = 1)
        {
            if (!Request.IsAuthenticated)
            {
                if (Request.IsAjaxRequest())
                {
                    return Json(new { success = false, message = "Vui lòng đăng nhập để thêm vào giỏ hàng!" });
                }
                TempData["ErrorMessage"] = "Vui lòng đăng nhập để thêm vào giỏ hàng!";
                return RedirectToAction("Login", "Account");
            }

            var userId = User.Identity.GetUserId();
            var product = db.Products.Find(productId);

            if (product == null)
            {
                if (Request.IsAjaxRequest())
                {
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm!" });
                }
                TempData["ErrorMessage"] = "Không tìm thấy sản phẩm!";
                return RedirectToAction("Index", "Products");
            }

            // Check stock
            if (product.Stock < quantity)
            {
                if (Request.IsAjaxRequest())
                {
                    return Json(new { success = false, message = "Sản phẩm không đủ tồn kho!" });
                }
                TempData["ErrorMessage"] = "Sản phẩm không đủ tồn kho!";
                return RedirectToAction("Details", "Products", new { id = productId });
            }

            var cartItem = db.Carts.FirstOrDefault(c => c.UserId == userId && c.ProductID == productId);

            if (cartItem != null)
            {
                cartItem.Quantity += quantity;
            }
            else
            {
                cartItem = new Cart
                {
                    UserId = userId,
                    ProductID = productId,
                    Quantity = quantity
                };
                db.Carts.Add(cartItem);
            }

            db.SaveChanges();

            // Update cart count in session
            var cartCount = db.Carts.Where(c => c.UserId == userId).Sum(c => (int?)c.Quantity) ?? 0;
            Session["CartCount"] = cartCount;

            if (Request.IsAjaxRequest())
            {
                return Json(new { success = true, message = "Đã thêm sản phẩm vào giỏ hàng!", cartCount = cartCount });
            }

            TempData["SuccessMessage"] = "Đã thêm sản phẩm vào giỏ hàng!";
            return RedirectToAction("Index");
        }

        // POST: Carts/UpdateQuantity
        [HttpPost]
        public ActionResult UpdateQuantity(int cartId, int quantity)
        {
            string userId = User.Identity.GetUserId();
            var cartItem = db.Carts
                .Include(c => c.Book)
                .Include(c => c.Product)
                .FirstOrDefault(c => c.Id == cartId && c.UserId == userId);

            if (cartItem == null)
            {
                TempData["ErrorMessage"] = "Item không tồn tại trong giỏ hàng.";
                return RedirectToAction("Index");
            }

            if (quantity <= 0)
            {
                TempData["ErrorMessage"] = "Số lượng phải lớn hơn 0.";
                return RedirectToAction("Index");
            }

            // Check stock based on item type (Book or Product)
            int availableStock = 0;
            if (cartItem.BookID.HasValue && cartItem.Book != null)
            {
                availableStock = cartItem.Book.Stock;
            }
            else if (cartItem.ProductID.HasValue && cartItem.Product != null)
            {
                availableStock = cartItem.Product.Stock;
            }

            if (quantity > availableStock)
            {
                TempData["ErrorMessage"] = "Không đủ hàng trong kho.";
                return RedirectToAction("Index");
            }

            cartItem.Quantity = quantity;
            db.SaveChanges();

            // Update cart count in session
            var cartCount = db.Carts.Where(c => c.UserId == userId).Sum(c => (int?)c.Quantity) ?? 0;
            Session["CartCount"] = cartCount;

            if (Request.IsAjaxRequest())
            {
                return Json(new { success = true, message = "Đã cập nhật số lượng!" });
            }

            TempData["SuccessMessage"] = "Đã cập nhật số lượng.";
            return RedirectToAction("Index");
        }

        // POST: Carts/RemoveFromCart/5
        [HttpPost]
        public ActionResult RemoveFromCart(int id)
        {
            string userId = User.Identity.GetUserId();
            var cartItem = db.Carts.FirstOrDefault(c => c.Id == id && c.UserId == userId);

            if (cartItem == null)
            {
                if (Request.IsAjaxRequest())
                {
                    return Json(new { success = false, message = "Item không tồn tại trong giỏ hàng." });
                }
                TempData["ErrorMessage"] = "Item không tồn tại trong giỏ hàng.";
                return RedirectToAction("Index");
            }

            db.Carts.Remove(cartItem);
            db.SaveChanges();

            // Update cart count in session
            var cartCount = db.Carts.Where(c => c.UserId == userId).Sum(c => (int?)c.Quantity) ?? 0;
            Session["CartCount"] = cartCount;

            if (Request.IsAjaxRequest())
            {
                return Json(new { success = true, message = "Đã xóa sách khỏi giỏ hàng!" });
            }

            TempData["SuccessMessage"] = "Đã xóa sách khỏi giỏ hàng.";
            return RedirectToAction("Index");
        }

        // POST: Carts/ClearCart
        [HttpPost]
        public ActionResult ClearCart()
        {
            string userId = User.Identity.GetUserId();
            var cartItems = db.Carts.Where(c => c.UserId == userId);

            db.Carts.RemoveRange(cartItems);
            db.SaveChanges();

            TempData["SuccessMessage"] = "Đã xóa tất cả sách khỏi giỏ hàng.";
            return RedirectToAction("Index");
        }

        // GET: Carts/Checkout
        public ActionResult Checkout()
        {
            string userId = User.Identity.GetUserId();
            var cartItems = db.Carts
                .Include(c => c.Book)
                .Include(c => c.Book.Author)
                .Include(c => c.Book.Category)
                .Include(c => c.Book.Discounts)
                .Include(c => c.Product)
                .Include(c => c.Product.Category)
                .Include(c => c.Product.Brand)
                .Where(c => c.UserId == userId)
                .ToList();

            if (!cartItems.Any())
            {
                TempData["ErrorMessage"] = "Giỏ hàng của bạn đang trống!";
                return RedirectToAction("Index");
            }

            // Pass cart items to view
            ViewBag.CartItems = cartItems;

            // Create new order with user info pre-filled
            var userManager = HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            var user = userManager.FindById(userId);

            var order = new Order
            {
                RecipientName = user?.UserName,
                PhoneNumber = user?.PhoneNumber,
                ShippingAddress = user?.Address
            };

            return View(order);
        }

        // POST: Carts/ProcessCheckout
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ProcessCheckout(Order order)
        {
            try
            {
                string userId = User.Identity.GetUserId();

                // Get cart items with discount data
                var cartItems = db.Carts
                    .Include(c => c.Book)
                    .Include(c => c.Book.Discounts)
                    .Include(c => c.Product)
                    .Where(c => c.UserId == userId)
                    .ToList();

                if (!cartItems.Any())
                {
                    TempData["ErrorMessage"] = "Giỏ hàng của bạn đang trống!";
                    return RedirectToAction("Index");
                }

                // Remove validation errors for fields that will be set by the controller
                ModelState.Remove("UserId");
                ModelState.Remove("OrderDate");
                ModelState.Remove("TotalAmount");
                ModelState.Remove("Status");

                if (!ModelState.IsValid)
                {
                    ViewBag.CartItems = cartItems;
                    return View("Checkout", order);
                }

                // Create order - Calculate total using FinalPrice (with discounts)
                decimal totalAmount = 0;
                foreach (var item in cartItems)
                {
                    if (item.BookID.HasValue && item.Book != null)
                    {
                        totalAmount += item.Quantity * item.Book.FinalPrice;
                    }
                    else if (item.ProductID.HasValue && item.Product != null)
                    {
                        totalAmount += item.Quantity * item.Product.FinalPrice;
                    }
                }

                order.UserId = userId;
                order.OrderDate = DateTime.Now;
                order.TotalAmount = totalAmount;
                order.Status = "Pending";

                db.Orders.Add(order);
                db.SaveChanges();

                // Create order details - Use FinalPrice (with discounts)
                foreach (var cartItem in cartItems)
                {
                    var orderDetail = new OrderDetail
                    {
                        OrderId = order.OrderId,
                        BookID = cartItem.BookID,
                        ProductID = cartItem.ProductID,
                        Quantity = cartItem.Quantity,
                        Price = cartItem.BookID.HasValue ? cartItem.Book.FinalPrice : cartItem.Product.FinalPrice
                    };

                    db.OrderDetails.Add(orderDetail);

                    // Update stock
                    if (cartItem.BookID.HasValue && cartItem.Book != null)
                    {
                        cartItem.Book.Stock -= cartItem.Quantity;
                    }
                    else if (cartItem.ProductID.HasValue && cartItem.Product != null)
                    {
                        cartItem.Product.Stock -= cartItem.Quantity;
                    }
                }

                // Clear cart
                db.Carts.RemoveRange(cartItems);
                db.SaveChanges();

                // Update cart count in session
                Session["CartCount"] = 0;

                TempData["SuccessMessage"] = "Đặt hàng thành công!";
                return RedirectToAction("OrderConfirmation", new { id = order.OrderId });
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                // Database validation error
                var errorMessages = ex.EntityValidationErrors
                    .SelectMany(x => x.ValidationErrors)
                    .Select(x => x.ErrorMessage);
                
                var fullErrorMessage = string.Join("; ", errorMessages);
                TempData["ErrorMessage"] = "Lỗi validation: " + fullErrorMessage;
                
                ViewBag.CartItems = db.Carts
                    .Include(c => c.Book)
                    .Include(c => c.Book.Discounts)
                    .Include(c => c.Product)
                    .Where(c => c.UserId == User.Identity.GetUserId())
                    .ToList();
                
                return View("Checkout", order);
            }
            catch (System.InvalidOperationException ex)
            {
                // Model/Database mismatch error
                if (ex.Message.Contains("model backing"))
                {
                    TempData["ErrorMessage"] = "Lỗi database: Cấu trúc database cần được cập nhật. Vui lòng liên hệ admin hoặc chạy migration.";
                }
                else
                {
                    TempData["ErrorMessage"] = "Lỗi hệ thống: " + ex.Message;
                }
                
                ViewBag.CartItems = db.Carts
                    .Include(c => c.Book)
                    .Include(c => c.Book.Discounts)
                    .Include(c => c.Product)
                    .Where(c => c.UserId == User.Identity.GetUserId())
                    .ToList();
                
                return View("Checkout", order);
            }
            catch (Exception ex)
            {
                // General error
                TempData["ErrorMessage"] = "Đã xảy ra lỗi khi đặt hàng: " + ex.Message;
                
                ViewBag.CartItems = db.Carts
                    .Include(c => c.Book)
                    .Include(c => c.Book.Discounts)
                    .Include(c => c.Product)
                    .Where(c => c.UserId == User.Identity.GetUserId())
                    .ToList();
                
                return View("Checkout", order);
            }
        }

        // GET: Carts/OrderConfirmation
        public ActionResult OrderConfirmation(int id)
        {
            string userId = User.Identity.GetUserId();
            var order = db.Orders
                .Include(o => o.OrderDetails)
                .Include(o => o.OrderDetails.Select(od => od.Book))
                .Include(o => o.OrderDetails.Select(od => od.Product))
                .FirstOrDefault(o => o.OrderId == id && o.UserId == userId);

            if (order == null)
            {
                // TEMPORARY: Create mock order for testing UI
                order = new Order
                {
                    OrderId = id,
                    UserId = userId,
                    OrderDate = DateTime.Now,
                    TotalAmount = 250000,
                    Status = "Pending",
                    RecipientName = "Nguyễn Văn A (TEST)",
                    PhoneNumber = "0123456789",
                    ShippingAddress = "123 Nguyễn Huệ, Quận 1, TP.HCM",
                    OrderDetails = new List<OrderDetail>
                    {
                        new OrderDetail
                        {
                            OrderDetailId = 1,
                            Quantity = 2,
                            Price = 125000,
                            Book = new Book { Title = "Sách Test 1", Price = 125000 }
                        }
                    }
                };
                
                ViewBag.IsTestOrder = true; // Flag to show this is test data
            }

            return View(order);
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
