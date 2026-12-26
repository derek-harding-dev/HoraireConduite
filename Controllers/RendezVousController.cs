using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using HoraireConduite.Data;
using HoraireConduite.Models;

namespace HoraireConduite.Controllers
{
    public class RendezVousController : Controller
    {
        private readonly AppDbContext _context;

        public RendezVousController(AppDbContext context)
        {
            _context = context;
        }

        // GET: RendezVous
        public async Task<IActionResult> Index()
        {
            var rendezVous = _context.RendezVous
                .Include(r => r.Eleve)
                .Include(r => r.Moniteur)
                .OrderBy(r => r.Debut);
            return View(await rendezVous.ToListAsync());
        }

        // GET: RendezVous/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();
            var rendezVous = await _context.RendezVous
                .Include(r => r.Eleve)
                .Include(r => r.Moniteur)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (rendezVous == null) return NotFound();
            return View(rendezVous);
        }

        // GET: RendezVous/Create
        public IActionResult Create()
        {
            ViewData["EleveId"] = new SelectList(_context.Eleves.OrderBy(e => e.Nom), "Id", "Nom");
            ViewData["MoniteurId"] = new SelectList(_context.Moniteurs.OrderBy(m => m.Nom), "Id", "Nom");
            return View(new RendezVous { Debut = DateTime.Today.AddDays(1).AddHours(9), DureeMinutes = 60 });
        }

        // POST: RendezVous/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,EleveId,MoniteurId,Debut,DureeMinutes")] RendezVous rendezVous)
        {
            if (ModelState.IsValid && await VerifierConflit(rendezVous))
            {
                _context.Add(rendezVous);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["EleveId"] = new SelectList(_context.Eleves.OrderBy(e => e.Nom), "Id", "Nom", rendezVous.EleveId);
            ViewData["MoniteurId"] = new SelectList(_context.Moniteurs.OrderBy(m => m.Nom), "Id", "Nom", rendezVous.MoniteurId);
            return View(rendezVous);
        }

        // GET: RendezVous/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();
            var rendezVous = await _context.RendezVous.FindAsync(id);
            if (rendezVous == null) return NotFound();
            ViewData["EleveId"] = new SelectList(_context.Eleves.OrderBy(e => e.Nom), "Id", "Nom", rendezVous.EleveId);
            ViewData["MoniteurId"] = new SelectList(_context.Moniteurs.OrderBy(m => m.Nom), "Id", "Nom", rendezVous.MoniteurId);
            return View(rendezVous);
        }

        // POST: RendezVous/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,EleveId,MoniteurId,Debut,DureeMinutes")] RendezVous rendezVous)
        {
            if (id != rendezVous.Id) return NotFound();
            if (ModelState.IsValid && await VerifierConflit(rendezVous))
            {
                try
                {
                    _context.Update(rendezVous);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RendezVousExists(rendezVous.Id)) return NotFound();
                    throw;
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["EleveId"] = new SelectList(_context.Eleves.OrderBy(e => e.Nom), "Id", "Nom", rendezVous.EleveId);
            ViewData["MoniteurId"] = new SelectList(_context.Moniteurs.OrderBy(m => m.Nom), "Id", "Nom", rendezVous.MoniteurId);
            return View(rendezVous);
        }

        // GET: RendezVous/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();
            var rendezVous = await _context.RendezVous
                .Include(r => r.Eleve)
                .Include(r => r.Moniteur)
                .FirstOrDefaultAsync(m => m.Id == id);
            if (rendezVous == null) return NotFound();
            return View(rendezVous);
        }

        // POST: RendezVous/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var rendezVous = await _context.RendezVous.FindAsync(id);
            if (rendezVous != null) _context.RendezVous.Remove(rendezVous);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RendezVousExists(int id)
        {
            return _context.RendezVous.Any(e => e.Id == id);
        }

        // Règle métier : un moniteur ne peut pas avoir deux cours qui se chevauchent.
        private async Task<bool> VerifierConflit(RendezVous rendezVous)
        {
            var debut = rendezVous.Debut;
            var fin = rendezVous.Fin;
            var conflit = await _context.RendezVous
                .Where(r => r.MoniteurId == rendezVous.MoniteurId && r.Id != rendezVous.Id)
                .AnyAsync(r => debut < r.Debut.AddMinutes(r.DureeMinutes) && r.Debut < fin);
            if (conflit)
            {
                ModelState.AddModelError(string.Empty,
                    "Ce moniteur a déjà un cours à cette heure. Choisissez un autre moment.");
                return false;
            }
            return true;
        }
    }
}
