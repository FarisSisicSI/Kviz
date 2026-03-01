using KvizWebAplikacija.Models;
using Microsoft.AspNetCore.Mvc;

namespace KvizWebAplikacija.Controllers.Korisnici
{
    public class KvizController : Controller
    {
        private readonly AppDbContext _context;

        public KvizController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult ListaKvizova(int idKategorija)
        {
            var kvizIds = _context.Pitanja
                          .Where(p => p.IdKategorija == idKategorija && p.IdKviz.HasValue)
                          .Select(p => p.IdKviz.Value)
                          .Distinct()
                          .ToList();

            var kvizovi = _context.Kviz
                          .Where(k => kvizIds.Contains(k.Id))
                          .ToList();

            ViewBag.IdKategorija = idKategorija;
            HttpContext.Session.SetInt32("KategorijaId", idKategorija);

            var kategorija = _context.Kategorije.FirstOrDefault(k => k.Id == idKategorija);
            if (kategorija != null)
            {
                ViewBag.NazivKategorije = kategorija.Naziv;   
                ViewData["Title"] = kategorija.Naziv;         
            }
            else
            {
                ViewBag.NazivKategorije = "Kvizovi";
                ViewData["Title"] = "Kvizovi";
            }

            if (kvizovi.Count == 0)
            {
                TempData["Error"] = "Nema kvizova za ovu kategoriju.";
            }

            return View("~/Views/Korisnici/ListaKvizova.cshtml", kvizovi);
        }

        public IActionResult Start(int idKviz)
        {
            var korisnikId = HttpContext.Session.GetInt32("KorisnikId");
            var kategorijaId = HttpContext.Session.GetInt32("KategorijaId");

            if (korisnikId == null)
                return RedirectToAction("Login", "Auth");

            var vecIgrao = _context.KvizKorisnik
                .Any(x => x.IdKviz == idKviz
                       && x.IdKorisnika == korisnikId.Value
                       && x.IdKategorije == kategorijaId);

            if (vecIgrao)
            {
                TempData["Error"] = "Već ste odigrali ovaj kviz u ovoj kategoriji.";
                return RedirectToAction("ListaKvizova",
                    new { idKategorija = kategorijaId });
            }

            KvizKorisnik noviZapis = new KvizKorisnik
            {
                IdKviz = idKviz,
                IdKorisnika = korisnikId.Value,
                IdKategorije = kategorijaId.Value
            };

            _context.KvizKorisnik.Add(noviZapis);
            _context.SaveChanges();

            var pitanja = _context.Pitanja
                .Where(p => p.IdKviz == idKviz
                         && p.IdKategorija == kategorijaId)
                .ToList();

            if (!pitanja.Any())
            {
                TempData["Error"] = "Nema pitanja za ovaj kviz.";
                return RedirectToAction("ListaKvizova",
                    new { idKategorija = kategorijaId });
            }

            var pitanjaIds = pitanja.Select(p => p.Id).ToList();

            var odgovori = _context.Odgovori
                .Where(o => pitanjaIds.Contains(o.IdPitanja))
                .ToList();

            ViewBag.Odgovori = odgovori;

            HttpContext.Session.SetInt32("KvizId", idKviz);

            return View("~/Views/Korisnici/Kviz.cshtml", pitanja);
        }

        [HttpPost]
        public IActionResult SpasiOdgovor([FromBody] KorisnikKvizPost model)
        {
            var korisnikId = HttpContext.Session.GetInt32("KorisnikId");
            var kvizId = HttpContext.Session.GetInt32("KvizId");

            var odgovori = _context.Odgovori.FirstOrDefault(x => x.IdPitanja == model.IdPitanja);

            bool tacan = false;

            if (odgovori != null)
            {
                switch (model.OdgovorIndex)
                {
                    case 1: tacan = odgovori.TacanOdgovor1; break;
                    case 2: tacan = odgovori.TacanOdgovor2; break;
                    case 3: tacan = odgovori.TacanOdgovor3; break;
                    case 4: tacan = odgovori.TacanOdgovor4; break;
                }
            }

            KorisnikKviz zapis = new KorisnikKviz
            {
                IdKorisnika = korisnikId ?? 0,
                IdKviza = kvizId ?? 0,
                IdPitanja = model.IdPitanja,
                OdabraniOdgovor = model.OdabraniOdgovor,
                TacanOdgovor = tacan ? 1 : 0
            };

            _context.KorisnikKviz.Add(zapis);
            _context.SaveChanges();

            return Json(new { tacan = tacan });
        }

        [HttpPost]
        public IActionResult ZavrsiPrijeVremena()
        {
            var korisnikId = HttpContext.Session.GetInt32("KorisnikId");
            var kvizId = HttpContext.Session.GetInt32("KvizId");
            var kategorijaId = HttpContext.Session.GetInt32("KategorijaId");

            if (korisnikId == null || kvizId == null || kategorijaId == null)
                return Ok();

            var pitanja = _context.Pitanja
                .Where(p => p.IdKviz == kvizId
                         && p.IdKategorija == kategorijaId)   
                .ToList();

            foreach (var p in pitanja)
            {
                bool vecOdgovorio = _context.KorisnikKviz
                    .Any(x => x.IdPitanja == p.Id
                           && x.IdKorisnika == korisnikId
                           && x.IdKviza == kvizId);

                if (!vecOdgovorio)
                {
                    KorisnikKviz zapis = new KorisnikKviz
                    {
                        IdKorisnika = korisnikId.Value,
                        IdKviza = kvizId.Value,
                        IdPitanja = p.Id,
                        OdabraniOdgovor = "Nije odgovorio",
                        TacanOdgovor = 0
                    };

                    _context.KorisnikKviz.Add(zapis);
                }
            }

            _context.SaveChanges();

            return Ok();
        }

        public IActionResult RangLista(int? IdKategorija = null)
        {
            var korisnici = _context.Korisnik.ToList();

            var bodoviQuery = _context.KorisnikKviz
                .Where(x => x.TacanOdgovor == 1)
                .Join(_context.Pitanja,
                      kk => kk.IdPitanja,
                      p => p.Id,
                      (kk, p) => new
                      {
                          KorisnikKviz = kk,
                          Pitanje = p
                      });

            if (IdKategorija.HasValue)
            {
                bodoviQuery = bodoviQuery
                    .Where(x => x.Pitanje.IdKategorija == IdKategorija.Value);
            }

            var bodoviPoKorisniku = bodoviQuery
                .GroupBy(x => x.KorisnikKviz.IdKorisnika)
                .Select(g => new
                {
                    IdKorisnika = g.Key,
                    UkupnoBodova = g.Count()
                })
                .ToList();

            var rangLista = bodoviPoKorisniku
                .Join(korisnici,
                      b => b.IdKorisnika,
                      k => k.Id,
                      (b, k) => new
                      {
                          Ime = k.Ime,
                          Prezime = k.Prezime,
                          UkupnoBodova = b.UkupnoBodova
                      })
                .OrderByDescending(x => x.UkupnoBodova)
                .ToList();

            var rangListaSaMedaljama = rangLista
                .Select((x, index) => new
                {
                    Rang = index + 1,
                    Ime = x.Ime,
                    Prezime = x.Prezime,
                    UkupnoBodova = x.UkupnoBodova,
                    Medalja = index == 0 ? "🥇" :
                              index == 1 ? "🥈" :
                              index == 2 ? "🥉" : ""
                })
                .ToList();

            ViewBag.Kategorije = _context.Kategorije.ToList();
            ViewBag.SelectedKategorija = IdKategorija;

            return View("~/Views/Korisnici/RangLista.cshtml", rangLista);
        }
    }
}
