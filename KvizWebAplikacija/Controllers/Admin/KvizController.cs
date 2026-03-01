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
    public class KvizController : Controller
    {
        private readonly AppDbContext _context;

        public KvizController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Kviz
        public async Task<IActionResult> Index()
        {
            ViewBag.Lokacije = await _context.Lokacija.ToDictionaryAsync(x => x.Id, x => x.Naziv);

            return View(await _context.Kviz.ToListAsync());
        }

        // GET: Kviz/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var kviz = await _context.Kviz
                .FirstOrDefaultAsync(m => m.Id == id);
            if (kviz == null)
            {
                return NotFound();
            }

            return View(kviz);
        }

        // GET: Kviz/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Kviz/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,IdLokacijaKviza,DatumKreiranja")] Kviz kviz)
        {
            if (ModelState.IsValid)
            {
                _context.Add(kviz);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(kviz);
        }

        // GET: Kviz/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var kviz = await _context.Kviz.FindAsync(id);
            if (kviz == null)
            {
                return NotFound();
            }
            return View(kviz);
        }

        // POST: Kviz/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,IdLokacijaKviza,DatumKreiranja")] Kviz kviz)
        {
            if (id != kviz.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(kviz);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!KvizExists(kviz.Id))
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
            return View(kviz);
        }

        // GET: Kviz/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var kviz = await _context.Kviz
                .FirstOrDefaultAsync(m => m.Id == id);
            if (kviz == null)
            {
                return NotFound();
            }

            return View(kviz);
        }

        // POST: Kviz/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var kviz = await _context.Kviz.FindAsync(id);
            if (kviz != null)
            {
                _context.Kviz.Remove(kviz);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool KvizExists(int id)
        {
            return _context.Kviz.Any(e => e.Id == id);
        }
    }
}
