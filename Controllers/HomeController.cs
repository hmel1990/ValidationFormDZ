using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ValidationFormDZ.Models;

namespace ValidationFormDZ.Controllers
{
    public class HomeController : Controller
    {
      
        public IActionResult Index(Person person)
        {
            if (ModelState.IsValid)
            {
                return Content ("Ok");
            }
            return View(person);
        }

        [AcceptVerbs("GET", "POST")]
        [AllowAnonymous]
        public IActionResult IsUserNamelInUse(string userName)
        {
            if (userName.Equals("Alex"))
            {
                return Json($"UserName {userName} уже используется");
            }
            return Json(true);
        }

    }
}
