using System;
using System.Web.Mvc;
using DA_LTW.Models;
using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.Owin;
using System.Web;

namespace DA_LTW.Filters
{
    public class UserInfoActionFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // Defensive null checks to prevent NullReferenceException
            if (filterContext?.HttpContext?.User?.Identity != null && 
                filterContext.HttpContext.User.Identity.IsAuthenticated)
            {
                try
                {
                    var userManager = filterContext.HttpContext.GetOwinContext()?.GetUserManager<ApplicationUserManager>();
                    if (userManager != null)
                    {
                        var userId = filterContext.HttpContext.User.Identity.GetUserId();
                        if (!string.IsNullOrEmpty(userId))
                        {
                            var user = userManager.FindById(userId);
                            if (user != null)
                            {
                                filterContext.Controller.ViewBag.UserFullName = user.FullName;
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    // Log but don't throw - this is not critical
                    System.Diagnostics.Debug.WriteLine($"UserInfoActionFilter error: {ex.Message}");
                }
            }

            base.OnActionExecuting(filterContext);
        }
    }
}
