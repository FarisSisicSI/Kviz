using KvizWebAplikacija.Filters;
using KvizWebAplikacija.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KvizWebAplikacija.Controllers.Dashboard
{
    [UlogaAuthorize(2)]
    public class KorisnikDashboardController : Controller
    {
        private readonly AppDbContext _context;

        public KorisnikDashboardController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult KorisnikDashboard()
        {
            var kategorije = _context.Kategorije.ToList();
            return View("~/Views/Dashboard/KorisnikDashboard.cshtml", kategorije);
        }
    }
}
