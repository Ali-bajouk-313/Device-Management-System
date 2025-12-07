using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;

namespace Task3.Filters
{
    public class SessionFilter : ActionFilterAttribute
    {
        public override void OnActionExecuting(HttpActionContext actionContext)
        {
            var session = HttpContext.Current.Session;
            // This just forces session to be available
        }
    }
}
