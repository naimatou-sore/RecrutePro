using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Recrutement.Models;
using Recrutement.ViewModels;

namespace Recrutement.Controllers
{
    public class RecruteursController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public RecruteursController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        private bool EstConnecteRecruteur()
        {
            return HttpContext.Session.GetString("UserRole") == "Recruteur";
        }

        public async Task<IActionResult> Dashboard()
        {
            if (!EstConnecteRecruteur())
                return RedirectToAction("Login", "Account");

            int userId = HttpContext.Session.GetInt32("UserId")!.Value;

            var recruteur = await _context.Recruteurs
                .Include(r => r.Offres)
                    .ThenInclude(o => o.Candidatures)
                .FirstOrDefaultAsync(r => r.UserId == userId);

            if (recruteur == null)
                return RedirectToAction("Login", "Account");

            ViewBag.NomEntreprise         = recruteur.NomEntreprise;
            ViewBag.TotalOffres           = recruteur.Offres.Count;
            ViewBag.OffresActives         = recruteur.Offres.Count(o => o.EstActive);
            ViewBag.TotalCandidatures     = recruteur.Offres.Sum(o => o.Candidatures.Count);
            ViewBag.NouvellesCandidatures = recruteur.Offres
                .SelectMany(o => o.Candidatures)
                .Count(c => c.Statut == "En attente");

            return View(recruteur);
        }

        public async Task<IActionResult> Profil()
        {
            if (!EstConnecteRecruteur())
                return RedirectToAction("Login", "Account");

            int userId = HttpContext.Session.GetInt32("UserId")!.Value;

            var recruteur = await _context.Recruteurs
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.UserId == userId);

            if (recruteur == null)
                return RedirectToAction("Login", "Account");

            var model = new RecruteurProfileViewModel
            {
                Id            = recruteur.Id,
                NomEntreprise = recruteur.NomEntreprise,
                Secteur       = recruteur.Secteur,
                Description   = recruteur.Description,
                SiteWeb       = recruteur.SiteWeb,
                Localisation  = recruteur.Localisation,
                LogoActuel    = recruteur.Logo,
                Nom           = recruteur.User.Nom,
                Prenom        = recruteur.User.Prenom,
                Email         = recruteur.User.Email
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profil(RecruteurProfileViewModel model)
        {
            if (!EstConnecteRecruteur())
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(model);

            int userId = HttpContext.Session.GetInt32("UserId")!.Value;

            var recruteur = await _context.Recruteurs
                .Include(r => r.User)
                .FirstOrDefaultAsync(r => r.UserId == userId);

            if (recruteur == null)
                return RedirectToAction("Login", "Account");

            if (model.Logo != null)
            {
                string dossier = Path.Combine(_env.WebRootPath, "uploads", "logos");
                Directory.CreateDirectory(dossier);
                string nomFichier = Guid.NewGuid() + Path.GetExtension(model.Logo.FileName);
                string chemin = Path.Combine(dossier, nomFichier);
                using var stream = new FileStream(chemin, FileMode.Create);
                await model.Logo.CopyToAsync(stream);
                recruteur.Logo = "/uploads/logos/" + nomFichier;
            }

            recruteur.NomEntreprise = model.NomEntreprise;
            recruteur.Secteur       = model.Secteur;
            recruteur.Description   = model.Description;
            recruteur.SiteWeb       = model.SiteWeb;
            recruteur.Localisation  = model.Localisation;
            recruteur.User.Nom      = model.Nom;
            recruteur.User.Prenom   = model.Prenom;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Profil mis à jour avec succès !";
            return RedirectToAction("Profil");
        }
    }
}