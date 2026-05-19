using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionCantine.Data;
using GestionCantine.Models;

namespace GestionCantine.Controllers
{
    public class RepasController : Controller
    {
        private readonly CantineDbContext _context;
        public RepasController(CantineDbContext context) => _context = context;

        // ── INDEX 
        public async Task<IActionResult> Index()
        {
            var repas = await _context.Repas
                .Include(r => r.Fournisseur)
                .OrderByDescending(r => r.DateRepas)
                .ToListAsync();
            return View(repas);
        }

        // ── DETAILS 
        public async Task<IActionResult> Details(int id)
        {
            var repas = await _context.Repas
                .Include(r => r.Fournisseur)
                .Include(r => r.Commandes).ThenInclude(c => c.Enfant)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (repas == null) return NotFound();
            return View(repas);
        }

        // ── CREATE GET 
        public async Task<IActionResult> Create()
        {
            ViewBag.Fournisseurs = new SelectList(
                await _context.Fournisseurs
                    .Where(f => f.Statut == StatutFournisseur.Actif)
                    .ToListAsync(),
                "Id", "Nom");
            return View();
        }

        // ── CREATE POST 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Repas repas)
        {
            if (ModelState.IsValid)
            {
                _context.Repas.Add(repas);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Repas '{repas.Nom}' ajouté avec succès.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Fournisseurs = new SelectList(
                await _context.Fournisseurs
                    .Where(f => f.Statut == StatutFournisseur.Actif)
                    .ToListAsync(),
                "Id", "Nom", repas.FournisseurId);
            return View(repas);
        }

        // ── EDIT GET 
        public async Task<IActionResult> Edit(int id)
        {
            var repas = await _context.Repas.FindAsync(id);
            if (repas == null) return NotFound();

            ViewBag.Fournisseurs = new SelectList(
                await _context.Fournisseurs
                    .Where(f => f.Statut == StatutFournisseur.Actif)
                    .ToListAsync(),
                "Id", "Nom", repas.FournisseurId);
            return View(repas);
        }

        // ── EDIT POST 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Repas repas)
        {
            if (id != repas.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Repas.Update(repas);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Repas '{repas.Nom}' modifié avec succès.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Fournisseurs = new SelectList(
                await _context.Fournisseurs
                    .Where(f => f.Statut == StatutFournisseur.Actif)
                    .ToListAsync(),
                "Id", "Nom", repas.FournisseurId);
            return View(repas);
        }

        // ── COMMANDER CE REPAS (bouton contextuel comme le TP) ────
        // Redirige vers Create commande avec repasId pré-sélectionné
        public IActionResult Commander(int id)
        {
            return RedirectToAction("Create", "Commande", new { repasId = id });
        }
    }
}