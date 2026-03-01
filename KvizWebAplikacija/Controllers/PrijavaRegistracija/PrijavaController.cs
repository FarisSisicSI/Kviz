using KvizWebAplikacija.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KvizWebAplikacija.Controllers.PrijavaRegistracija
{
    public class PrijavaController : Controller
    {
        private readonly AppDbContext _context;

        public PrijavaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Index()
        {
            if (HttpContext.Session.GetInt32("KorisnikId") != null)
            {
                int uloga = HttpContext.Session.GetInt32("Uloga").Value;

                if (uloga == 1)
                    return RedirectToAction("AdminDashboard", "AdminDashboard");
                else if (uloga == 2)
                    return RedirectToAction("KorisnikDashboard", "KorisnikDashboard");
                else
                    return RedirectToAction("Index", "Home");
            }

            return View();
        }

        [HttpPost]
        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Index(string email, string lozinka)
        {
            var korisnik = _context.Korisnik
                .FirstOrDefault(k => k.Email == email && k.Lozinka == lozinka);

            if (korisnik == null)
            {
                ViewBag.Greska = "Pogrešan email ili lozinka.";
                return View();
            }

            HttpContext.Session.SetInt32("KorisnikId", korisnik.Id);
            HttpContext.Session.SetString("Ime", korisnik.Ime);
            HttpContext.Session.SetInt32("Uloga", korisnik.IdUloga);

            if (korisnik.IdUloga == 1)
                return RedirectToAction("AdminDashboard", "AdminDashboard");
            else if (korisnik.IdUloga == 2)
                return RedirectToAction("KorisnikDashboard", "KorisnikDashboard");
            else
                return RedirectToAction("Index", "Home");
        }

        public IActionResult Odjava()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Prijava");
        }

    }
}
