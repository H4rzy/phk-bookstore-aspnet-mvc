using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Routing;
using DA_LTW.Models;

namespace DA_LTW
{
    public class MvcApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            // Disable automatic database initialization and model checking
            Database.SetInitializer<BookstoreContext>(null);
            
            AreaRegistration.RegisterAllAreas();
            
            // Web API Configuration - MUST be registered BEFORE MVC routes
            GlobalConfiguration.Configure(WebApiConfig.Register);
            
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
        }
    }
}
