using Microsoft.AspNetCore.Mvc;

namespace CalcDemo.Controllers
{
    public class CalciController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(Models.Calci calci, string b1)
        {
            if (b1 == "Add")
            {
                ViewBag.Result = calci.X + calci.Y;
            }
            else if (b1 == "Sub")
            {
                ViewBag.Result = calci.X - calci.Y;
            }
            else if (b1 == "Mul")
            {
                ViewBag.Result = calci.X * calci.Y;
            }
            else if (b1 == "Div")
            {
                if (calci.Y != 0)
                {
                    ViewBag.Result = calci.X / calci.Y;
                }
                else
                {
                    ViewBag.Result = "Cannot divide by zero";
                }
            }
            return View();
        }
    }
}
