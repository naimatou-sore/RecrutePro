using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Recrutement.Models;

namespace Recrutement.Controllers
{
    public class AdministrateursController : Controller
    {
        private readonly AppDbContext _context;

        public AdministrateursController(AppDbContext context)
        {
            _context = context;
        }

        private bool EstAdmin() =>
            HttpContext.Session.GetString("UserRole") == "Administrateur";

        // ── GET: /Administrateurs/Dashboard ───────────────────
        public async Task<IActionResult> Dashboard()
        {
            if (!EstAdmin())
                return RedirectToAction("Login", "Account");

            ViewBag.TotalUsers       = await _context.Users.CountAsync();
            ViewBag.TotalCandidats   = await _context.Candidats.CountAsync();
            ViewBag.TotalRecruteurs  = await _context.Recruteurs.CountAsync();
            ViewBag.TotalOffres      = await _context.Offres.CountAsync();
            ViewBag.TotalCandidatures = await _context.Candidatures.CountAsync();
            ViewBag.OffresActives    = await _context.Offres
                .CountAsync(o => o.EstActive);

            return View();
        }

        // ── GET: /Administrateurs/Utilisateurs ─────────────────
        public async Task<IActionResult> Utilisateurs()
        {
            if (!EstAdmin())
                return RedirectToAction("Login", "Account");

            var users = await _context.Users
                .OrderByDescending(u => u.DateCreation)
                .ToListAsync();

            return View(users);
        }

        // ── POST: /Administrateurs/ToggleActif ─────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleActif(int id)
        {
            if (!EstAdmin())
                return RedirectToAction("Login", "Account");

            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            user.EstActif = !user.EstActif;
            await _context.SaveChangesAsync();

            TempData["Success"] = user.EstActif
                ? "Utilisateur activé."
                : "Utilisateur désactivé.";

            return RedirectToAction("Utilisateurs");
        }

        // ── POST: /Administrateurs/SupprimerUser ───────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SupprimerUser(int id)
        {
            if (!EstAdmin())
                return RedirectToAction("Login", "Account");

            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Utilisateur supprimé.";
            return RedirectToAction("Utilisateurs");
        }

        // ── GET: /Administrateurs/Offres ───────────────────────
        public async Task<IActionResult> Offres()
        {
            if (!EstAdmin())
                return RedirectToAction("Login", "Account");

            var offres = await _context.Offres
                .Include(o => o.Recruteur)
                .Include(o => o.Categorie)
                .Include(o => o.Candidatures)
                .OrderByDescending(o => o.DatePublication)
                .ToListAsync();

            return View(offres);
        }

        // ── POST: /Administrateurs/ToggleOffre ─────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleOffre(int id)
        {
            if (!EstAdmin())
                return RedirectToAction("Login", "Account");

            var offre = await _context.Offres.FindAsync(id);
            if (offre == null)
                return NotFound();

            offre.EstActive = !offre.EstActive;
            offre.Statut    = offre.EstActive ? "Ouverte" : "Fermée";
            await _context.SaveChangesAsync();

            TempData["Success"] = offre.EstActive
                ? "Offre activée."
                : "Offre désactivée.";

            return RedirectToAction("Offres");
        }
    }
}