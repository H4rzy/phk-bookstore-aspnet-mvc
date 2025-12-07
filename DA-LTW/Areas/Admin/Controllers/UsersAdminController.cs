using System;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Web.Mvc;
using DA_LTW.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;

namespace DA_LTW.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    public class UsersAdminController : Controller
    {
        private ApplicationDbContext db = new ApplicationDbContext();
        private BookstoreContext bookDb = new BookstoreContext();

        // GET: Admin/UsersAdmin
        public ActionResult Index()
        {
            var users = db.Users.ToList();
            var userRoles = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.List<string>>();

            var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(db));
            var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(db));

            foreach (var user in users)
            {
                var roles = userManager.GetRoles(user.Id).ToList();
                userRoles[user.Id] = roles;
            }

            ViewBag.UserRoles = userRoles;
            return View(users);
        }

        // GET: Admin/UsersAdmin/Details/5
        public ActionResult Details(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }

            // Get user roles
            var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(db));
            ViewBag.Roles = userManager.GetRoles(user.Id);

            // Get user order history
            var orders = bookDb.Orders
                .Where(o => o.UserId == id)
                .OrderByDescending(o => o.OrderDate)
                .ToList();

            ViewBag.Orders = orders;
            ViewBag.TotalOrders = orders.Count;
            ViewBag.TotalSpent = orders.Where(o => o.Status != "Cancelled").Sum(o => (decimal?)o.TotalAmount) ?? 0;

            return View(user);
        }

        // GET: Admin/UsersAdmin/EditRole/5
        public ActionResult EditRole(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }

            var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(db));
            var currentRoles = userManager.GetRoles(user.Id);

            ViewBag.CurrentRoles = currentRoles;
            ViewBag.AllRoles = db.Roles.ToList();

            return View(user);
        }

        // POST: Admin/UsersAdmin/EditRole/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> EditRole(string id, string[] selectedRoles)
        {
            if (string.IsNullOrEmpty(id))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }

            var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(db));
            var currentRoles = userManager.GetRoles(user.Id);

            // Remove all current roles
            await userManager.RemoveFromRolesAsync(user.Id, currentRoles.ToArray());

            // Add selected roles
            if (selectedRoles != null && selectedRoles.Length > 0)
            {
                await userManager.AddToRolesAsync(user.Id, selectedRoles);
            }

            TempData["SuccessMessage"] = "Đã cập nhật vai trò người dùng thành công!";
            return RedirectToAction("Index");
        }

        // GET: Admin/UsersAdmin/Edit/5
        public ActionResult Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }

            var model = new EditUserViewModel
            {
                Id = user.Id,
                UserName = user.UserName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                FullName = user.FullName,
                Address = user.Address
            };

            return View(model);
        }

        // POST: Admin/UsersAdmin/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(EditUserViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = db.Users.Find(model.Id);
                if (user == null)
                {
                    return HttpNotFound();
                }

                var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(db));

                // Check if email is changed and unique
                if (user.Email != model.Email)
                {
                    var existingUser = await userManager.FindByEmailAsync(model.Email);
                    if (existingUser != null && existingUser.Id != user.Id)
                    {
                        ModelState.AddModelError("Email", "Email này đã được sử dụng bởi người dùng khác");
                        return View(model);
                    }
                    user.Email = model.Email;
                }

                user.PhoneNumber = model.PhoneNumber;
                user.FullName = model.FullName;
                user.Address = model.Address;

                var result = await userManager.UpdateAsync(user);
                if (result.Succeeded)
                {
                    TempData["SuccessMessage"] = "Đã cập nhật thông tin người dùng thành công!";
                    return RedirectToAction("Index");
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError("", error);
                }
            }

            return View(model);
        }

        // GET: Admin/UsersAdmin/ChangePassword/5
        public ActionResult ChangePassword(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }

            var model = new ChangePasswordViewModel
            {
                UserId = user.Id,
                UserName = user.UserName
            };

            return View(model);
        }

        // POST: Admin/UsersAdmin/ChangePassword/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (ModelState.IsValid)
            {
                var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(db));
                var user = await userManager.FindByIdAsync(model.UserId);

                if (user == null)
                {
                    return HttpNotFound();
                }

                // Remove old password and add new one (admin privilege)
                var removeResult = await userManager.RemovePasswordAsync(user.Id);
                if (removeResult.Succeeded)
                {
                    var addResult = await userManager.AddPasswordAsync(user.Id, model.NewPassword);
                    if (addResult.Succeeded)
                    {
                        TempData["SuccessMessage"] = "Đã thay đổi mật khẩu thành công!";
                        return RedirectToAction("Details", new { id = model.UserId });
                    }

                    foreach (var error in addResult.Errors)
                    {
                        ModelState.AddModelError("", error);
                    }
                }
                else
                {
                    foreach (var error in removeResult.Errors)
                    {
                        ModelState.AddModelError("", error);
                    }
                }
            }

            return View(model);
        }

        // GET: Admin/UsersAdmin/Delete/5
        public ActionResult Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }

            var user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }

            // Check if trying to delete current user
            var currentUserId = User.Identity.GetUserId();
            if (user.Id == currentUserId)
            {
                TempData["ErrorMessage"] = "Bạn không thể xóa chính mình!";
                return RedirectToAction("Index");
            }

            // Get user roles and order count
            var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(db));
            ViewBag.Roles = userManager.GetRoles(user.Id);

            var orderCount = bookDb.Orders.Count(o => o.UserId == id);
            ViewBag.OrderCount = orderCount;

            return View(user);
        }

        // POST: Admin/UsersAdmin/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(string id)
        {
            var user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }

            // Check if trying to delete current user
            var currentUserId = User.Identity.GetUserId();
            if (user.Id == currentUserId)
            {
                TempData["ErrorMessage"] = "Bạn không thể xóa chính mình!";
                return RedirectToAction("Index");
            }

            var userManager = new UserManager<ApplicationUser>(new UserStore<ApplicationUser>(db));
            var result = await userManager.DeleteAsync(user);

            if (result.Succeeded)
            {
                TempData["SuccessMessage"] = $"Đã xóa người dùng {user.UserName} thành công!";
            }
            else
            {
                TempData["ErrorMessage"] = "Có lỗi xảy ra khi xóa người dùng: " + string.Join(", ", result.Errors);
            }

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
                bookDb.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
