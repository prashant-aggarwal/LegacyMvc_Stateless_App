using Microsoft.AspNetCore.Mvc;


namespace AwsModernizationPoc.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            ViewBag.Title = "Home Page";
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "AWS Modernization POC Application";
            return View();
        }
    }
}
