using QCCircleProject.Context;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace QCCircleProject.Utilities
{
    // Re-checks a signed-in user on every request, so a ban, deactivation,
    // role change or menu change takes effect at once.
    // It does not require login; each action still needs its own login check.
    public class ActiveUserFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var http = filterContext.HttpContext;
            if (filterContext.IsChildAction || http.Session == null || MySession.Current.UserNo <= 0)
            {
                return;
            }

            if (IsStillAllowed(MySession.Current))
            {
                return;
            }

            http.Session.Clear();
            http.Session.Abandon();

            if (http.Request.IsAjaxRequest() || http.Request.HttpMethod == "POST")
            {
                filterContext.Result = new JsonResult
                {
                    Data = new { error = true, message = "Your access has changed. Please sign in again." },
                    JsonRequestBehavior = JsonRequestBehavior.AllowGet
                };
            }
            else
            {
                filterContext.Result = new RedirectResult("~/admin/sign_in");
            }
        }

        private static bool IsStillAllowed(MySession session)
        {
            int userNo = session.UserNo;
            using (var db = new QCCircleProjectDBcontext())
            {
                var user = db.Users
                    .Where(u => u.UserNo == userNo)
                    .Select(u => new
                    {
                        u.UserStatus,
                        u.UserRoleId,
                        Menus = u.EnrollMenus.Select(m => m.MenuItem.MenuItemShortName)
                    })
                    .SingleOrDefault();

                if (user == null || user.UserStatus != UserStatus.active || user.UserRoleId != session.UserRoleId)
                {
                    return false;
                }

                var sessionMenus = session.NavList as IEnumerable<string>;
                return sessionMenus != null && new HashSet<string>(sessionMenus).SetEquals(user.Menus);
            }
        }
    }
}
