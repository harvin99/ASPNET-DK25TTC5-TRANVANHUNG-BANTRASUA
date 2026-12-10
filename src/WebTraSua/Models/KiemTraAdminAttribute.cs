using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace WebTraSua.Models
{
    /// <summary>
    /// Chỉ cho phép quản trị viên đã đăng nhập. Gắn ở cấp Controller nên mọi action đều được bảo vệ,
    /// trừ action có [AllowAnonymous] (trang đăng nhập).
    /// </summary>
    public class KiemTraAdminAttribute : AuthorizeAttribute
    {
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            return httpContext.Session != null && httpContext.Session["Admin"] != null;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            filterContext.Result = new RedirectToRouteResult(
                new RouteValueDictionary(new { controller = "Admin", action = "Login" }));
        }
    }
}
