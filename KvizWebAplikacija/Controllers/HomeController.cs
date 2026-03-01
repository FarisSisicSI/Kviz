using System.Diagnostics;
using KvizWebAplikacija.Models;
using Microsoft.AspNetCore.Mvc;

namespace KvizWebAplikacija.Controllers
{
    public class HomeController : Controller
    {
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Index()
        {
            var korisnikId = HttpContext.Session.GetInt32("KorisnikId");
            var uloga = HttpContext.Session.GetInt32("Uloga");

            if (korisnikId != null && uloga != null)
            {
                if (uloga == 1)
                    return RedirectToAction("AdminDashboard", "AdminDashboard");
                else if (uloga == 2)
                    return RedirectToAction("KorisnikDashboard", "KorisnikDashboard");
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult LoginStatus()
        {
            return PartialView("_LoginStatus");
        }

    }
}
