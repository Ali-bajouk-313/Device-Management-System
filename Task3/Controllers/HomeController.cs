using System.Web.Mvc;

namespace Task3.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult Client()
        {
            return View();
        }

        public ActionResult Phone()
        {
            return View();
        }
        public ActionResult Reservations()
        {
            return View();
        }
        public ActionResult Test()
        {
            // Return a view or something else
            return View();
        }

        public ActionResult ClientTypeReport()
        {
            return View();
        }
        public ActionResult PhoneNumberStatusReport()
        {
            return View();
        }
        public ActionResult Login()
        {
            return View();
        }

    }
}
