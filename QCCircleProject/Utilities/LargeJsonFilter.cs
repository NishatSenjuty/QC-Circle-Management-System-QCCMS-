using System.Web.Mvc;

namespace QCCircleProject.Utilities
{
    public class LargeJsonFilter : ActionFilterAttribute
    {
        public override void OnResultExecuting(ResultExecutingContext filterContext)
        {
            var json = filterContext.Result as JsonResult;
            if (json != null)
            {
                json.MaxJsonLength = int.MaxValue;
            }
        }
    }
}