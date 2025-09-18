using System;
using Microsoft.AspNetCore.Mvc;


namespace Northwind.Web.Controllers
{
    [ApiController]
    public class HomeController : Controller
    {
        public ActionResult Index() {
            return View();
        }
    }
}
