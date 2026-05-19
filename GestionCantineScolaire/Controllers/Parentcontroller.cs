using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using GestionCantine.Data;
using GestionCantine.Models;

namespace GestionCantine.Controllers
{
    public class ParentController : Controller
    {
        private readonly CantineDbContext _context;
        public ParentController(CantineDbContext context) => _context = context;

        // ── INDEX 
        public async Task<IActionResult> Index()
        {
            var parents = await _context.Parents
                .Include(p => p.Enfants)
                .ToListAsync();
            return View(parents);
        }

        // ── DETAILS 
        public async Task<IActionResult> Details(int id)
        {
            var parent = await _context.Parents
                .Include(p => p.Enfants)
                    .ThenInclude(e => e.Compte)
                .Include(p => p.Enfants)
                    .ThenInclude(e => e.Commandes)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (parent == null) return NotFound();
            return View(parent);
        }

        // ── CREATE GET 
        public IActionResult Create()
        {
            return View();
        }

        // ── CREATE POST 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Parent parent)
        {
            if (ModelState.IsValid)
            {
                // Règle: CIN unique
                var cinExiste = await _context.Parents
                    .AnyAsync(p => p.CIN == parent.CIN);

                if (cinExiste)
                {
                    ModelState.AddModelError("CIN", "Ce CIN est déjà enregistré.");
                    return View(parent);
                }

                // Règle: email unique
                var emailExiste = await _context.Parents
                    .AnyAsync(p => p.Email == parent.Email);

                if (emailExiste)
                {
                    ModelState.AddModelError("Email", "Cet email est déjà utilisé.");
                    return View(parent);
                }

                _context.Parents.Add(parent);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"{parent.NomComplet} ajouté avec succès.";
                return RedirectToAction(nameof(Index));
            }
            return View(parent);
        }

        // ── EDIT GET 
        public async Task<IActionResult> Edit(int id)
        {
            var parent = await _context.Parents.FindAsync(id);
            if (parent == null) return NotFound();
            return View(parent);
        }

        // ── EDIT POST 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Parent parent)
        {
            if (id != parent.Id) return NotFound();

            if (ModelState.IsValid)
            {
                // CIN unique (sauf lui-même)
                var cinExiste = await _context.Parents
                    .AnyAsync(p => p.CIN == parent.CIN && p.Id != parent.Id);

                if (cinExiste)
                {
                    ModelState.AddModelError("CIN", "Ce CIN est déjà enregistré.");
                    return View(parent);
                }

                // Email unique (sauf lui-même)
                var emailExiste = await _context.Parents
                    .AnyAsync(p => p.Email == parent.Email && p.Id != parent.Id);

                if (emailExiste)
                {
                    ModelState.AddModelError("Email", "Cet email est déjà utilisé.");
                    return View(parent);
                }

                _context.Parents.Update(parent);
                await _context.SaveChangesAsync();

                TempData["Success"] = $"{parent.NomComplet} modifié avec succès.";
                return RedirectToAction(nameof(Index));
            }
            return View(parent);
        }

        // ── ENFANTS DU PARENT (historique) 
        public async Task<IActionResult> Enfants(int id)
        {
            var parent = await _context.Parents
                .Include(p => p.Enfants)
                    .ThenInclude(e => e.Compte)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (parent == null) return NotFound();

            ViewBag.Parent = parent;
            return View(parent.Enfants.ToList());
        }
    }
}