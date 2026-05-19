using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionCantine.Data;
using GestionCantine.Models;

namespace GestionCantine.Controllers
{
    public class FournisseurController : Controller
    {
        private readonly CantineDbContext _context;
        public FournisseurController(CantineDbContext context) => _context = context;

        // ── INDEX 
        public async Task<IActionResult> Index()
        {
            var fournisseurs = await _context.Fournisseurs
                .Include(f => f.Repas)
                .ToListAsync();
            return View(fournisseurs);
        }

        // ── DETAILS 
        public async Task<IActionResult> Details(int id)
        {
            var fournisseur = await _context.Fournisseurs
                .Include(f => f.Repas)
                .FirstOrDefaultAsync(f => f.Id == id);

            if (fournisseur == null) return NotFound();
            return View(fournisseur);
        }

        // ── CREATE GET 
        public IActionResult Create()
        {
            return View();
        }

        // ── CREATE POST 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Fournisseur fournisseur)
        {
            if (ModelState.IsValid)
            {
                // Règle: vérifier que l'email n'existe pas déjà
                var existe = await _context.Fournisseurs
                    .AnyAsync(f => f.Email == fournisseur.Email);

                if (existe)
                {
                    ModelState.AddModelError("Email", "Un fournisseur avec cet email existe déjà.");
                    return View(fournisseur);
                }

                _context.Fournisseurs.Add(fournisseur);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Fournisseur '{fournisseur.Nom}' ajouté avec succès.";
                return RedirectToAction(nameof(Index));
            }
            return View(fournisseur);
        }

        // ── EDIT GET 
        public async Task<IActionResult> Edit(int id)
        {
            var fournisseur = await _context.Fournisseurs.FindAsync(id);
            if (fournisseur == null) return NotFound();
            return View(fournisseur);
        }

        // ── EDIT POST 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Fournisseur fournisseur)
        {
            if (id != fournisseur.Id) return NotFound();

            if (ModelState.IsValid)
            {
                // Vérifier email unique (sauf pour lui-même)
                var existe = await _context.Fournisseurs
                    .AnyAsync(f => f.Email == fournisseur.Email && f.Id != fournisseur.Id);

                if (existe)
                {
                    ModelState.AddModelError("Email", "Un fournisseur avec cet email existe déjà.");
                    return View(fournisseur);
                }

                _context.Fournisseurs.Update(fournisseur);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Fournisseur '{fournisseur.Nom}' modifié avec succès.";
                return RedirectToAction(nameof(Index));
            }
            return View(fournisseur);
        }

        // ── CHANGER STATUT (Actif / Inactif) 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangerStatut(int id, StatutFournisseur statut)
        {
            var fournisseur = await _context.Fournisseurs.FindAsync(id);
            if (fournisseur == null) return NotFound();

            // Règle: ne pas désactiver un fournisseur qui a des repas programmés
            if (statut == StatutFournisseur.Inactif)
            {
                var aRepasAVenir = await _context.Repas
                    .AnyAsync(r => r.FournisseurId == id
                              && r.DateRepas >= DateTime.Today
                              && r.Statut != StatutRepas.Indisponible);

                if (aRepasAVenir)
                {
                    TempData["Error"] = "Impossible de désactiver ce fournisseur — il a des repas programmés.";
                    return RedirectToAction(nameof(Details), new { id });
                }
            }

            fournisseur.Statut = statut;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Statut mis à jour: {statut}.";
            return RedirectToAction(nameof(Details), new { id });
        }
    }
}