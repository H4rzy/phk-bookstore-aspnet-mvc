using System;
using System.Linq;
using System.Threading.Tasks;
using System.Web;
using System.Web.Mvc;
using DA_LTW.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using Microsoft.Owin.Security;

namespace DA_LTW.Controllers
{
    /// <summary>
    /// AccountController - Xử lý đăng nhập, đăng ký, và quản lý tài khoản
    /// TẤT CẢ các action public (Login, Register) đều có [AllowAnonymous]
    /// </summary>
    [AllowAnonymous] // Mặc định cho phép anonymous truy cập toàn bộ controller
    public class AccountController : Controller
    {
        private ApplicationSignInManager _signInManager;
        private ApplicationUserManager _userManager;

        public AccountController()
        {
        }

        public AccountController(ApplicationUserManager userManager, ApplicationSignInManager signInManager)
        {
            UserManager = userManager;
            SignInManager = signInManager;
        }

        public ApplicationSignInManager SignInManager
        {
            get
            {
                return _signInManager ?? HttpContext.GetOwinContext().Get<ApplicationSignInManager>();
            }
            private set
            {
                _signInManager = value;
            }
        }

        public ApplicationUserManager UserManager
        {
            get
            {
                return _userManager ?? HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
            }
            private set
            {
                _userManager = value;
            }
        }

        private IAuthenticationManager AuthenticationManager
        {
            get
            {
                return HttpContext.GetOwinContext().Authentication;
            }
        }

        // ============================================
        // LOGIN - GET
        // ============================================
        [HttpGet]
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            // Defensive null checks
            if (User?.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            
            // Simplified returnUrl handling - just pass through
            ViewBag.ReturnUrl = returnUrl;
            
            return View();
        }

        // ============================================
        // LOGIN - POST
        // ============================================
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Login(LoginViewModel model, string returnUrl)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var result = await SignInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, shouldLockout: false);
                
                switch (result)
                {
                    case SignInStatus.Success:
                        // Redirect an toàn - tránh redirect loop
                        return SafeRedirect(returnUrl);
                        
                    case SignInStatus.LockedOut:
                        return View("Lockout");
                        
                    case SignInStatus.RequiresVerification:
                        return RedirectToAction("SendCode", new { ReturnUrl = returnUrl, RememberMe = model.RememberMe });
                        
                    case SignInStatus.Failure:
                    default:
                        ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
                        return View(model);
                }
            }
            catch (Exception ex)
            {
                // Log error và hiển thị message
                System.Diagnostics.Debug.WriteLine($"Login error: {ex.Message}");
                ModelState.AddModelError("", "Có lỗi xảy ra khi đăng nhập. Vui lòng thử lại.");
                return View(model);
            }
        }

        // ============================================
        // REGISTER - GET
        // ============================================
        [HttpGet]
        [AllowAnonymous]
        public ActionResult Register()
        {
            // Defensive null checks
            if (User?.Identity?.IsAuthenticated == true)
            {
                return RedirectToAction("Index", "Home");
            }
            
            return View();
        }

        // ============================================
        // REGISTER - POST
        // ============================================
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    var user = new ApplicationUser 
                    { 
                        UserName = model.Email, 
                        Email = model.Email,
                        FullName = model.FullName,
                        PhoneNumber = model.PhoneNumber
                    };
                    
                    var result = await UserManager.CreateAsync(user, model.Password);
                    
                    if (result.Succeeded)
                    {
                        // Add user to "User" role by default
                        await UserManager.AddToRoleAsync(user.Id, "User");
                        
                        await SignInManager.SignInAsync(user, isPersistent: false, rememberBrowser: false);

                        return RedirectToAction("Index", "Home");
                    }
                    AddErrors(result);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Register error: {ex.Message}");
                    ModelState.AddModelError("", "Có lỗi xảy ra khi đăng ký. Vui lòng thử lại.");
                }
            }

            return View(model);
        }

        // ============================================
        // EDIT PROFILE - Yêu cầu đăng nhập
        // ============================================
        [Authorize]
        public async Task<ActionResult> EditProfile()
        {
            var userId = User.Identity.GetUserId();
            var user = await UserManager.FindByIdAsync(userId);

            if (user == null)
            {
                return HttpNotFound();
            }

            var model = new EditProfileViewModel
            {
                FullName = user.FullName,
                PhoneNumber = user.PhoneNumber,
                Address = user.Address
            };

            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditProfile(EditProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var userId = User.Identity.GetUserId();
            var user = await UserManager.FindByIdAsync(userId);

            if (user == null)
            {
                return HttpNotFound();
            }

            user.FullName = model.FullName;
            user.PhoneNumber = model.PhoneNumber;
            user.Address = model.Address;

            var result = await UserManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = "Cập nhật thông tin thành công!";
                return RedirectToAction("EditProfile");
            }

            AddErrors(result);
            return View(model);
        }

        // ============================================
        // MY ORDERS - Yêu cầu đăng nhập
        // ============================================
        [Authorize]
        public ActionResult MyOrders()
        {
            var userId = User.Identity.GetUserId();
            using (var db = new BookstoreContext())
            {
                var orders = db.Orders
                    .Where(o => o.UserId == userId)
                    .OrderByDescending(o => o.OrderDate)
                    .ToList();
                
                return View(orders);
            }
        }

        // ============================================
        // ORDER DETAILS - Yêu cầu đăng nhập
        // ============================================
        [Authorize]
        public ActionResult OrderDetails(int? orderId)
        {
            if (orderId == null)
            {
                return RedirectToAction("MyOrders");
            }

            var userId = User.Identity.GetUserId();
            using (var db = new BookstoreContext())
            {
                var order = db.Orders
                    .Include("OrderDetails.Book")
                    .Include("OrderDetails.Product")
                    .FirstOrDefault(o => o.OrderId == orderId && o.UserId == userId);

                if (order == null)
                {
                    TempData["ErrorMessage"] = "Không tìm thấy đơn hàng hoặc bạn không có quyền xem đơn hàng này.";
                    return RedirectToAction("MyOrders");
                }

                return View(order);
            }
        }

        // ============================================
        // CANCEL ORDER - Yêu cầu đăng nhập
        // ============================================
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public ActionResult CancelOrder(int orderId)
        {
            var userId = User.Identity.GetUserId();
            using (var db = new BookstoreContext())
            {
                var order = db.Orders
                    .Include("OrderDetails")
                    .FirstOrDefault(o => o.OrderId == orderId && o.UserId == userId);

                if (order == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy đơn hàng." });
                }

                if (order.Status != "Pending" && order.Status != "Confirmed")
                {
                    return Json(new { success = false, message = "Không thể hủy đơn hàng ở trạng thái này." });
                }

                order.Status = "Cancelled";

                foreach (var item in order.OrderDetails)
                {
                    if (item.BookID.HasValue)
                    {
                        var book = db.Books.Find(item.BookID.Value);
                        if (book != null)
                        {
                            book.Stock += item.Quantity;
                        }
                    }
                    else if (item.ProductID.HasValue)
                    {
                        var product = db.Products.Find(item.ProductID.Value);
                        if (product != null)
                        {
                            product.Stock += item.Quantity;
                        }
                    }
                }

                db.SaveChanges();

                return Json(new { success = true, message = "Đã hủy đơn hàng thành công." });
            }
        }

        // ============================================
        // LOG OFF
        // ============================================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LogOff()
        {
            AuthenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            
            Session.Remove("CartCount");
            Session.Remove("Cart");
            
            return RedirectToAction("Index", "Home");
        }

        // ============================================
        // HELPER METHODS
        // ============================================
        
        /// <summary>
        /// Kiểm tra xem returnUrl có hợp lệ không
        /// QUAN TRỌNG: Tránh redirect loop bằng cách loại bỏ các URL liên quan đến Account
        /// </summary>
        private bool IsValidReturnUrl(string returnUrl)
        {
            if (string.IsNullOrEmpty(returnUrl))
                return false;
            
            // Defensive null check for Url helper
            if (Url == null)
                return false;
                
            // Phải là URL local
            if (!Url.IsLocalUrl(returnUrl))
                return false;
            
            // KHÔNG cho phép redirect về các trang Account (tránh loop)
            var lowerUrl = returnUrl.ToLowerInvariant();
            if (lowerUrl.Contains("/account/login") || 
                lowerUrl.Contains("/account/register") ||
                lowerUrl.Contains("/account/logoff"))
            {
                return false;
            }
            
            return true;
        }
        
        /// <summary>
        /// Redirect an toàn - luôn fallback về Home nếu returnUrl không hợp lệ
        /// </summary>
        private ActionResult SafeRedirect(string returnUrl)
        {
            try
            {
                if (IsValidReturnUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SafeRedirect error: {ex.Message}");
            }
            
            // Mặc định về trang chủ
            return RedirectToAction("Index", "Home");
        }

        private void AddErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError("", error);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_userManager != null)
                {
                    _userManager.Dispose();
                    _userManager = null;
                }

                if (_signInManager != null)
                {
                    _signInManager.Dispose();
                    _signInManager = null;
                }
            }

            base.Dispose(disposing);
        }
    }
}
