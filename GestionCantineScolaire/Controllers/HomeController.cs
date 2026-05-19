using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionCantine.Data;
using GestionCantine.Models;

namespace GestionCantine.Controllers
{
    public class HomeController : Controller
    {
        private readonly CantineDbContext _context;
        public HomeController(CantineDbContext context) => _context = context;

        public async Task<IActionResult> Index()
        {
            // Stats pour le dashboard
            ViewBag.TotalEnfants = await _context.Enfants.CountAsync();
            ViewBag.TotalCommandes = await _context.Commandes.CountAsync();
            ViewBag.CommandesAujourdhui = await _context.Commandes
                .CountAsync(c => c.DateCommande == DateTime.Today);
            ViewBag.SoldesFaibles = await _context.Comptes
                .CountAsync(c => c.Solde <= 50);
            ViewBag.TotalFournisseurs = await _context.Fournisseurs
                .CountAsync(f => f.Statut == StatutFournisseur.Actif);
            ViewBag.TotalRepasDisponibles = await _context.Repas
                .CountAsync(r => r.Statut == StatutRepas.Disponible
                              && r.DateRepas >= DateTime.Today);

            // Dernières commandes
            ViewBag.DernieresCommandes = await _context.Commandes
                .Include(c => c.Enfant)
                .Include(c => c.Repas)
                .OrderByDescending(c => c.DateCommande)
                .Take(6)
                .ToListAsync();

            // Enfants avec solde faible
            ViewBag.SoldesCritiques = await _context.Comptes
                .Include(c => c.Enfant).ThenInclude(e => e.Parent)
                .Where(c => c.Solde <= 50)
                .OrderBy(c => c.Solde)
                .Take(5)
                .ToListAsync();

            // Repas du jour
            ViewBag.RepasAujourdhui = await _context.Repas
                .Include(r => r.Fournisseur)
                .Where(r => r.DateRepas == DateTime.Today
                         && r.Statut == StatutRepas.Disponible)
                .ToListAsync();

            return View();
        }
    }
}