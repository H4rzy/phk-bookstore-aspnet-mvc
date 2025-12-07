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
            if (filterContext.HttpContext.User.Identity.IsAuthenticated)
            {
                var userManager = filterContext.HttpContext.GetOwinContext().GetUserManager<ApplicationUserManager>();
                var userId = filterContext.HttpContext.User.Identity.GetUserId();
                var user = userManager.FindById(userId);

                if (user != null)
                {
                    filterContext.Controller.ViewBag.UserFullName = user.FullName;
                }
            }

            base.OnActionExecuting(filterContext);
        }
    }
}
