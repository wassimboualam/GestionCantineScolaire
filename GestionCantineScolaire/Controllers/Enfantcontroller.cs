using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionCantine.Data;
using GestionCantine.Models;

namespace GestionCantine.Controllers
{
    public class EnfantController : Controller
    {
        private readonly CantineDbContext _context;
        public EnfantController(CantineDbContext context) => _context = context;

        // ── INDEX 
        public async Task<IActionResult> Index()
        {
            var enfants = await _context.Enfants
                .Include(e => e.Parent)
                .Include(e => e.Compte)
                .ToListAsync();
            return View(enfants);
        }

        // ── DETAILS 
        public async Task<IActionResult> Details(int id)
        {
            var enfant = await _context.Enfants
                .Include(e => e.Parent)
                .Include(e => e.Compte)
                .Include(e => e.Commandes).ThenInclude(c => c.Repas)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (enfant == null) return NotFound();
            return View(enfant);
        }

        // ── CREATE GET 
        public async Task<IActionResult> Create()
        {
            ViewBag.Parents = new SelectList(
                await _context.Parents.ToListAsync(), "Id", "NomComplet");
            return View();
        }

        // ── CREATE POST 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Enfant enfant)
        {
            if (ModelState.IsValid)
            {
                _context.Enfants.Add(enfant);
                await _context.SaveChangesAsync();

                // Créer automatiquement un Compte avec solde 0
                var compte = new Compte
                {
                    EnfantId = enfant.Id,
                    Solde = 0,
                    DateCreation = DateTime.Today
                };
                _context.Comptes.Add(compte);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"{enfant.NomComplet} ajouté avec succès. Compte créé automatiquement.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Parents = new SelectList(
                await _context.Parents.ToListAsync(), "Id", "NomComplet", enfant.ParentId);
            return View(enfant);
        }

        // ── EDIT GET 
        public async Task<IActionResult> Edit(int id)
        {
            var enfant = await _context.Enfants.FindAsync(id);
            if (enfant == null) return NotFound();

            ViewBag.Parents = new SelectList(
                await _context.Parents.ToListAsync(), "Id", "NomComplet", enfant.ParentId);
            return View(enfant);
        }

        // ── EDIT POST 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Enfant enfant)
        {
            if (id != enfant.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Enfants.Update(enfant);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"{enfant.NomComplet} modifié avec succès.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Parents = new SelectList(
                await _context.Parents.ToListAsync(), "Id", "NomComplet", enfant.ParentId);
            return View(enfant);
        }

        // ── HISTORIQUE (commandes de l'enfant) 
        public async Task<IActionResult> Historique(int id)
        {
            var enfant = await _context.Enfants
                .Include(e => e.Parent)
                .Include(e => e.Compte)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (enfant == null) return NotFound();

            var commandes = await _context.Commandes
                .Include(c => c.Repas)
                .Where(c => c.EnfantId == id)
                .OrderByDescending(c => c.DateCommande)
                .ToListAsync();

            ViewBag.Enfant = enfant;
            return View(commandes);
        }

        // ── RECHARGER COMPTE 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Recharger(int enfantId, decimal montant)
        {
            if (montant <= 0)
            {
                TempData["Error"] = "Le montant de recharge doit être positif.";
                return RedirectToAction(nameof(Details), new { id = enfantId });
            }

            var compte = await _context.Comptes
                .FirstOrDefaultAsync(c => c.EnfantId == enfantId);

            if (compte == null) return NotFound();

            compte.Solde += montant;
            compte.DerniereRecharge = DateTime.Today;
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Compte rechargé de {montant} Dh. Nouveau solde: {compte.Solde} Dh.";
            return RedirectToAction(nameof(Details), new { id = enfantId });
        }
    }
}