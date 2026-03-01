using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using KvizWebAplikacija.Models;

namespace KvizWebAplikacija.Controllers.Admin
{
    public class PitanjaController : Controller
    {
        private readonly AppDbContext _context;

        public PitanjaController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            ViewBag.TipPitanja = await _context.TipPitanja.ToDictionaryAsync(x => x.Id, x => x.NazivTipa);
            ViewBag.Kategorije = await _context.Kategorije.ToDictionaryAsync(x => x.Id, x => x.Naziv);

            return View(await _context.Pitanja.ToListAsync());
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pitanja = await _context.Pitanja
                .FirstOrDefaultAsync(m => m.Id == id);
            if (pitanja == null)
            {
                return NotFound();
            }

            return View(pitanja);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Tipovi = await _context.TipPitanja.ToListAsync();
            ViewBag.Kategorije = await _context.Kategorije.ToListAsync();
            ViewBag.Kvizovi = await _context.Kviz.ToListAsync();

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFull()
        {
            var fajl = Request.Form.Files["SlikaPitanja"];
            string putanjaSlike = null;

            if (fajl != null && fajl.Length > 0)
            {
                var uploads = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/slikekviz");
                if (!Directory.Exists(uploads))
                    Directory.CreateDirectory(uploads);

                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(fajl.FileName);
                var filePath = Path.Combine(uploads, fileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    await fajl.CopyToAsync(fileStream);
                }

                putanjaSlike = "/slikekviz/" + fileName;
            }

            var pitanje = new Pitanja
            {
                TekstPitanja = Request.Form["TekstPitanja"],
                IdTipPitanja = int.Parse(Request.Form["TipPitanja"]),
                IdKategorija = int.Parse(Request.Form["IdKategorija"]),
                IdKviz = int.Parse(Request.Form["IdKviz"]),
                Bodovi = int.Parse(Request.Form["Bodovi"]),
                SlikaPitanja = putanjaSlike
            };

            _context.Pitanja.Add(pitanje);
            await _context.SaveChangesAsync();

            var tip = pitanje.IdTipPitanja;

            var odgovori = new Odgovori
            {
                IdPitanja = pitanje.Id
            };

            if (tip == 1)
            {
                odgovori.Odgovor1 = Request.Form["OdgovorA"];
                odgovori.Odgovor2 = Request.Form["OdgovorB"];
                odgovori.Odgovor3 = Request.Form["OdgovorC"];
                odgovori.Odgovor4 = Request.Form["OdgovorD"];

                odgovori.TacanOdgovor1 = Request.Form["TacanOdgovor1"] == "true" || Request.Form["TacanOdgovor1"] == "on";
                odgovori.TacanOdgovor2 = Request.Form["TacanOdgovor2"] == "true" || Request.Form["TacanOdgovor2"] == "on";
                odgovori.TacanOdgovor3 = Request.Form["TacanOdgovor3"] == "true" || Request.Form["TacanOdgovor3"] == "on";
                odgovori.TacanOdgovor4 = Request.Form["TacanOdgovor4"] == "true" || Request.Form["TacanOdgovor4"] == "on";
            }
            else if (tip == 2)
            {
                odgovori.Odgovor1 = Request.Form["Odgovor"];
                odgovori.Odgovor2 = null;
                odgovori.Odgovor3 = null;
                odgovori.Odgovor4 = null;

                odgovori.TacanOdgovor1 = true;
                odgovori.TacanOdgovor2 = false;
                odgovori.TacanOdgovor3 = false;
                odgovori.TacanOdgovor4 = false;
            }

            _context.Odgovori.Add(odgovori);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index");
        }


        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pitanja = await _context.Pitanja.FindAsync(id);
            if (pitanja == null)
            {
                return NotFound();
            }
            return View(pitanja);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,IdTipPitanja,IdKategorija,IdKviz,TekstPitanja,Bodovi")] Pitanja pitanja)
        {
            if (id != pitanja.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(pitanja);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PitanjaExists(pitanja.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(pitanja);
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var pitanja = await _context.Pitanja
                .FirstOrDefaultAsync(m => m.Id == id);
            if (pitanja == null)
            {
                return NotFound();
            }

            return View(pitanja);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pitanje = await _context.Pitanja.FindAsync(id);
            if (pitanje != null)
            {
                var odgovoriZaBrisanje = _context.Odgovori.Where(o => o.IdPitanja == pitanje.Id);
                _context.Odgovori.RemoveRange(odgovoriZaBrisanje);

                _context.Pitanja.Remove(pitanje);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool PitanjaExists(int id)
        {
            return _context.Pitanja.Any(e => e.Id == id);
        }
    }
}
