using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Recrutement.Models;

namespace Recrutement.Controllers
{
    public class CategoriesController : Controller
    {
        private readonly AppDbContext _context;

        public CategoriesController(AppDbContext context)
        {
            _context = context;
        }

        private bool EstAdmin() =>
            HttpContext.Session.GetString("UserRole") == "Administrateur";

        // ── GET: /Categories/Index ────────────────────────────
        public async Task<IActionResult> Index()
        {
            if (!EstAdmin())
                return RedirectToAction("Login", "Account");

            var categories = await _context.Categories
                .Include(c => c.Offres)
                .ToListAsync();

            return View(categories);
        }

        // ── POST: /Categories/Ajouter ─────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Ajouter(string nom, string? description)
        {
            if (!EstAdmin())
                return RedirectToAction("Login", "Account");

            var categorie = new Categorie
            {
                Nom         = nom,
                Description = description
            };

            _context.Categories.Add(categorie);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Catégorie ajoutée.";
            return RedirectToAction("Index");
        }

        // ── POST: /Categories/Supprimer ───────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Supprimer(int id)
        {
            if (!EstAdmin())
                return RedirectToAction("Login", "Account");

            var categorie = await _context.Categories.FindAsync(id);
            if (categorie == null)
                return NotFound();

            _context.Categories.Remove(categorie);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Catégorie supprimée.";
            return RedirectToAction("Index");
        }
    }
}