using System.Web;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using System.Web.SessionState;
using System.Web.Routing;

public class SessionEnabledAttribute : ActionFilterAttribute, IRequiresSessionState
{
    // This interface is marker to enable session state for Web API
}
