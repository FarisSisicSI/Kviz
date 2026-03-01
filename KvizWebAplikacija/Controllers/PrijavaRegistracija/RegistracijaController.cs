using KvizWebAplikacija.Models;
using Microsoft.AspNetCore.Mvc;

namespace KvizWebAplikacija.Controllers.PrijavaRegistracija
{
    public class RegistracijaController : Controller
    {
        private readonly AppDbContext _context;

        public RegistracijaController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(Korisnik korisnik, string potvrdaLozinke)
        {
            // 1. Lozinke se moraju poklapati
            if (korisnik.Lozinka != potvrdaLozinke)
            {
                ModelState.AddModelError("Lozinka", "Lozinke se ne podudaraju.");
                return View(korisnik);
            }

            // 2. Email mora biti jedinstven
            if (_context.Korisnik.Any(x => x.Email == korisnik.Email))
            {
                ModelState.AddModelError("Email", "Ovaj email je već registrovan.");
                return View(korisnik);
            }

            korisnik.IdUloga = 2;

            _context.Korisnik.Add(korisnik);
            _context.SaveChanges();

            return RedirectToAction("Index", "Home");
        }

    }
}
