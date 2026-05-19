using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using GestionCantine.Data;
using GestionCantine.Models;
using ObjectDumper;
using GestionCantineScolaire.Utilities;

namespace GestionCantine.Controllers
{
    public class CommandeController : Controller
    {
        private readonly CantineDbContext _context;
        public CommandeController(CantineDbContext context) => _context = context;

        // ── INDEX ─────────────────────────────────────────────────
        public async Task<IActionResult> Index()
        {
            var commandes = await _context.Commandes
                .Include(c => c.Enfant).ThenInclude(e => e.Parent)
                .Include(c => c.Repas)
                .OrderByDescending(c => c.DateCommande)
                .ToListAsync();
            return View(commandes);
        }

        // ── DETAILS ───────────────────────────────────────────────
        public async Task<IActionResult> Details(int id)
        {
            var commande = await _context.Commandes
                .Include(c => c.Enfant).ThenInclude(e => e.Parent)
                .Include(c => c.Enfant).ThenInclude(e => e.Compte)
                .Include(c => c.Repas).ThenInclude(r => r.Fournisseur)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (commande == null) return NotFound();
            return View(commande);
        }

        // ── CREATE GET ────────────────────────────────────────────
        public async Task<IActionResult> Create(int? repasId)
        {

            ViewBag.Enfants = new SelectList(
                await _context.Enfants
                    .Include(e => e.Compte)
                    .Select(e => new {
                        e.Id,
                        Label = e.Prenom + " " + e.Nom + " — Solde: " + e.Compte!.Solde + " Dh"
                    }).ToListAsync(),
                "Id", "Label");

            ViewBag.Repas = new SelectList(
                await _context.Repas
                    .Where(r => r.Statut == StatutRepas.Disponible)
                    .Select(r => new Dictionary<string, object> { {"Id", r.Id}, {"Text", r.Nom+" | " +r.Prix+" dh"} })
                    .ToListAsync(),
                "Id", "Text");

            var commande = new Commande { DateCommande = DateTime.Today };

            if (repasId.HasValue)
            {
                var repas = await _context.Repas.FindAsync(repasId.Value);
                if (repas != null)
                {
                    commande.RepasId = repas.Id;
                    commande.Montant = repas.Prix;
                    ViewBag.RepasInfo = repas;
                }
            }

            return View(commande);
        }

        // ── CREATE POST 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Commande commande)
        {
            ConsoleUtils.Dump(commande, "commande");


            if (ModelState.IsValid)
            {
                // Règle 1: repas doit être disponible
                var repas = await _context.Repas.FindAsync(commande.RepasId);
                if (repas == null || repas.Statut != StatutRepas.Disponible)
                {
                    ModelState.AddModelError("RepasId", "Ce repas n'est pas disponible.");
                    await RechargerViewBags(commande);
                    return View(commande);
                }

                // Règle 2: solde suffisant
                var compte = await _context.Comptes
                    .FirstOrDefaultAsync(c => c.EnfantId == commande.EnfantId);

                if (compte == null)
                {
                    ModelState.AddModelError("EnfantId", "Cet enfant n'a pas de compte actif.");
                    await RechargerViewBags(commande);
                    return View(commande);
                }

                if (compte.Solde < repas.Prix)
                {
                    ModelState.AddModelError("",
                        $"Solde insuffisant. Solde: {compte.Solde} Dh — Prix: {repas.Prix} Dh.");
                    await RechargerViewBags(commande);
                    return View(commande);
                }

                // Règle 3: montant = prix du repas (fixé automatiquement)
                commande.Montant = repas.Prix;
                commande.DateCommande = DateTime.Today;
                commande.Statut = StatutCommande.Payee;

                // Règle 4: débiter le solde
                compte.Solde -= repas.Prix;
                _context.Comptes.Update(compte);

                _context.Commandes.Add(commande);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"Commande enregistrée! Nouveau solde: {compte.Solde} Dh.";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.HasFailed = true;
            await RechargerViewBags(commande);
            return View(commande);
        }

        // ── ANNULER 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Annuler(int id)
        {
            var commande = await _context.Commandes.FindAsync(id);
            if (commande == null) return NotFound();

            if (commande.Statut == StatutCommande.Annulee)
            {
                TempData["Error"] = "Cette commande est déjà annulée.";
                return RedirectToAction(nameof(Index));
            }

            // Rembourser si la commande était payée
            if (commande.Statut == StatutCommande.Payee)
            {
                var compte = await _context.Comptes
                    .FirstOrDefaultAsync(c => c.EnfantId == commande.EnfantId);
                if (compte != null)
                {
                    compte.Solde += commande.Montant;
                    _context.Comptes.Update(compte);
                }
            }

            commande.Statut = StatutCommande.Annulee;
            await _context.SaveChangesAsync();

            TempData["Success"] = "Commande annulée et solde remboursé.";
            return RedirectToAction(nameof(Index));
        }

        // ── HISTORIQUE PAR ENFANT 
        public async Task<IActionResult> Historique(int enfantId)
        {
            var enfant = await _context.Enfants
                .Include(e => e.Parent)
                .Include(e => e.Compte)
                .FirstOrDefaultAsync(e => e.Id == enfantId);

            if (enfant == null) return NotFound();

            var commandes = await _context.Commandes
                .Include(c => c.Repas)
                .Where(c => c.EnfantId == enfantId)
                .OrderByDescending(c => c.DateCommande)
                .ToListAsync();

            ViewBag.Enfant = enfant;
            return View(commandes);
        }

        // ── Helper privé 
        private async Task RechargerViewBags(Commande commande)
        {
            ViewBag.Enfants = new SelectList(
                await _context.Enfants
                    .Include(e => e.Compte)
                    .Select(e => new {
                        e.Id,
                        Label = e.Prenom + " " + e.Nom + " — Solde: " + e.Compte!.Solde + " Dh"
                    }).ToListAsync(),
                "Id", "Label", commande.EnfantId);

            ViewBag.Repas = new SelectList(
                await _context.Repas
                    .Where(r => r.Statut == StatutRepas.Disponible)
                    .ToListAsync(),
                "Id", "Nom", commande.RepasId);
        }
    }
}