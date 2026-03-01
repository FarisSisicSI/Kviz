using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using KvizWebAplikacija.Models;

namespace KvizWebAplikacija.Controllers.Admin
{
    public class OdgovoriController : Controller
    {
        private readonly AppDbContext _context;
        public OdgovoriController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Odgovori
        public async Task<IActionResult> Index()
        {
            ViewBag.Pitanja = await _context.Pitanja.ToDictionaryAsync(x => x.Id, x => x.TekstPitanja);
            return View(await _context.Odgovori.ToListAsync());
        }

        // GET: Edit
        public async Task<IActionResult> Edit(int id)
        {
            var odgovor = await _context.Odgovori.FindAsync(id);
            if (odgovor == null) return NotFound();

            var pitanje = await _context.Pitanja.FindAsync(odgovor.IdPitanja);
            if (pitanje == null) return NotFound();

            // Odabir view-a prema tipu pitanja
            if (pitanje.IdTipPitanja == 1)
                return View("EditABCD", odgovor);
            else
                return View("EditPopuni", odgovor);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Odgovori model)
        {
            if (id != model.Id) return NotFound();

            var original = await _context.Odgovori.FindAsync(id);
            if (original == null) return NotFound();

            var pitanje = await _context.Pitanja.FindAsync(model.IdPitanja);
            if (pitanje == null) return NotFound();

            if (pitanje.IdTipPitanja == 1)
            {
                original.Odgovor1 = model.Odgovor1;
                original.Odgovor2 = model.Odgovor2;
                original.Odgovor3 = model.Odgovor3;
                original.Odgovor4 = model.Odgovor4;

                original.TacanOdgovor1 = model.TacanOdgovor1;
                original.TacanOdgovor2 = model.TacanOdgovor2;
                original.TacanOdgovor3 = model.TacanOdgovor3;
                original.TacanOdgovor4 = model.TacanOdgovor4;
            }
            else
            {
                original.Odgovor1 = model.Odgovor1;
                original.Odgovor2 = null;
                original.Odgovor3 = null;
                original.Odgovor4 = null;

                original.TacanOdgovor1 = true;
                original.TacanOdgovor2 = false;
                original.TacanOdgovor3 = false;
                original.TacanOdgovor4 = false;
            }

            _context.Update(original);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var odgovori = await _context.Odgovori.FirstOrDefaultAsync(m => m.Id == id);
            if (odgovori == null) return NotFound();
            return View(odgovori);
        }

        // GET: Create
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,IdPitanja,Odgovor1,Odgovor2,Odgovor3,Odgovor4,TacanOdgovor1,TacanOdgovor2,TacanOdgovor3,TacanOdgovor4")] Odgovori model)
        {
            if (!ModelState.IsValid) return View(model);
            _context.Add(model);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var odgovori = await _context.Odgovori.FirstOrDefaultAsync(m => m.Id == id);
            if (odgovori == null) return NotFound();
            return View(odgovori);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var odgovori = await _context.Odgovori.FindAsync(id);
            if (odgovori != null) _context.Odgovori.Remove(odgovori);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
