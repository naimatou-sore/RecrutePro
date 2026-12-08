using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Recrutement.Models;
using Recrutement.ViewModels;

namespace Recrutement.Controllers
{
    public class CandidaturesController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public CandidaturesController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        private bool EstConnecteCandidat()
        {
            return HttpContext.Session.GetString("UserRole") == "Candidat";
        }

        // ── GET: /Candidatures/Postuler/5 ────────────────────
        public async Task<IActionResult> Postuler(int id)
        {
            if (!EstConnecteCandidat())
                return RedirectToAction("Login", "Account");

            var offre = await _context.Offres
                .Include(o => o.Recruteur)
                .Include(o => o.Categorie)
                .FirstOrDefaultAsync(o => o.Id == id && o.EstActive);

            if (offre == null)
                return NotFound();

            // Vérifier si déjà postulé
            int userId = HttpContext.Session.GetInt32("UserId")!.Value;
            var candidat = await _context.Candidats
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (candidat != null)
            {
                bool dejaPostule = await _context.Candidatures
                    .AnyAsync(c => c.CandidatId == candidat.Id && c.OffreId == id);

                if (dejaPostule)
                {
                    TempData["Erreur"] = "Vous avez déjà postulé à cette offre.";
                    return RedirectToAction("Explorer", "Candidats");
                }
            }

            var model = new CandidatureViewModel
            {
                OffreId       = offre.Id,
                TitreOffre    = offre.Titre,
                NomEntreprise = offre.Recruteur.NomEntreprise
            };

            return View(model);
        }

        // ── POST: /Candidatures/Postuler ──────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Postuler(CandidatureViewModel model)
        {
            if (!EstConnecteCandidat())
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(model);

            int userId = HttpContext.Session.GetInt32("UserId")!.Value;
            var candidat = await _context.Candidats
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (candidat == null)
                return RedirectToAction("Login", "Account");

            string? cheminCV = null;

            // Upload CV joint
            if (model.CVJoint != null)
            {
                string dossier = Path.Combine(_env.WebRootPath, "uploads", "cvs");
                Directory.CreateDirectory(dossier);
                string nomFichier = Guid.NewGuid() + Path.GetExtension(model.CVJoint.FileName);
                string chemin = Path.Combine(dossier, nomFichier);
                using var stream = new FileStream(chemin, FileMode.Create);
                await model.CVJoint.CopyToAsync(stream);
                cheminCV = "/uploads/cvs/" + nomFichier;
            }

            var candidature = new Candidature
            {
                CandidatId       = candidat.Id,
                OffreId          = model.OffreId,
                LettreMotivation = model.LettreMotivation,
                CVJoint          = cheminCV,
                Statut           = "En attente",
                DateCandidature  = DateTime.Now
            };

            _context.Candidatures.Add(candidature);

            // Notifier le recruteur
            var offre = await _context.Offres
                .Include(o => o.Recruteur)
                .FirstOrDefaultAsync(o => o.Id == model.OffreId);

            if (offre != null)
            {
                var notification = new Notification
                {
                    UserId       = offre.Recruteur.UserId,
                    Titre        = "Nouvelle candidature reçue",
                    Contenu      = $"Un candidat a postulé à votre offre : {offre.Titre}",
                    Type         = "Candidature",
                    Lien         = $"/Offres/Candidatures/{offre.Id}",
                    DateCreation = DateTime.Now
                };
                _context.Notifications.Add(notification);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Candidature envoyée avec succès !";
            return RedirectToAction("MesCandidatures", "Candidats");
        }
    }
}