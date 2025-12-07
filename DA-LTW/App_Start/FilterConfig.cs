using System.Web;
using System.Web.Mvc;
using DA_LTW.Filters;

namespace DA_LTW
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
            filters.Add(new UserInfoActionFilter());
        }
    }
}
