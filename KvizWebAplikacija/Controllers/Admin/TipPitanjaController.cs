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
    public class TipPitanjaController : Controller
    {
        private readonly AppDbContext _context;

        public TipPitanjaController(AppDbContext context)
        {
            _context = context;
        }

        // GET: TipPitanja
        public async Task<IActionResult> Index()
        {
            return View(await _context.TipPitanja.ToListAsync());
        }

        // GET: TipPitanja/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipPitanja = await _context.TipPitanja
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tipPitanja == null)
            {
                return NotFound();
            }

            return View(tipPitanja);
        }

        // GET: TipPitanja/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TipPitanja/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,NazivTipa")] TipPitanja tipPitanja)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tipPitanja);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tipPitanja);
        }

        // GET: TipPitanja/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipPitanja = await _context.TipPitanja.FindAsync(id);
            if (tipPitanja == null)
            {
                return NotFound();
            }
            return View(tipPitanja);
        }

        // POST: TipPitanja/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NazivTipa")] TipPitanja tipPitanja)
        {
            if (id != tipPitanja.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tipPitanja);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TipPitanjaExists(tipPitanja.Id))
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
            return View(tipPitanja);
        }

        // GET: TipPitanja/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tipPitanja = await _context.TipPitanja
                .FirstOrDefaultAsync(m => m.Id == id);
            if (tipPitanja == null)
            {
                return NotFound();
            }

            return View(tipPitanja);
        }

        // POST: TipPitanja/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tipPitanja = await _context.TipPitanja.FindAsync(id);
            if (tipPitanja != null)
            {
                _context.TipPitanja.Remove(tipPitanja);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TipPitanjaExists(int id)
        {
            return _context.TipPitanja.Any(e => e.Id == id);
        }
    }
}
