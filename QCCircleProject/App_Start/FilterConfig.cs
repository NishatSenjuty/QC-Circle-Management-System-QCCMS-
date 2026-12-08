using System.Web;
using System.Web.Mvc;

namespace QCCircleProject
{
    public class FilterConfig
    {
        public static void RegisterGlobalFilters(GlobalFilterCollection filters)
        {
            filters.Add(new HandleErrorAttribute());
            filters.Add(new QCCircleProject.Utilities.ActiveUserFilter());
            filters.Add(new QCCircleProject.Utilities.LargeJsonFilter());
        }
    }
}
