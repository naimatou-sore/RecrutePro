using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Recrutement.Models;
using Recrutement.ViewModels;

namespace Recrutement.Controllers
{
    public class OffresController : Controller
    {
        private readonly AppDbContext _context;

        public OffresController(AppDbContext context)
        {
            _context = context;
        }

        private bool EstConnecteRecruteur()
        {
            return HttpContext.Session.GetString("UserRole") == "Recruteur";
        }

        private async Task<Recruteur?> GetRecruteurActuel()
        {
            int userId = HttpContext.Session.GetInt32("UserId")!.Value;
            return await _context.Recruteurs
                .FirstOrDefaultAsync(r => r.UserId == userId);
        }

        private async Task<List<SelectListItem>> GetCategories()
        {
            return await _context.Categories
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text  = c.Nom
                }).ToListAsync();
        }

        public async Task<IActionResult> Index()
        {
            if (!EstConnecteRecruteur())
                return RedirectToAction("Login", "Account");

            var recruteur = await GetRecruteurActuel();
            if (recruteur == null)
                return RedirectToAction("Login", "Account");

            var offres = await _context.Offres
                .Include(o => o.Categorie)
                .Include(o => o.Candidatures)
                .Where(o => o.RecruteurId == recruteur.Id)
                .OrderByDescending(o => o.DatePublication)
                .ToListAsync();

            return View(offres);
        }

        public async Task<IActionResult> Create()
        {
            if (!EstConnecteRecruteur())
                return RedirectToAction("Login", "Account");

            var model = new OffreViewModel
            {
                Categories = await GetCategories()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(OffreViewModel model)
        {
            if (!EstConnecteRecruteur())
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                model.Categories = await GetCategories();
                return View(model);
            }

            var recruteur = await GetRecruteurActuel();
            if (recruteur == null)
                return RedirectToAction("Login", "Account");

            var offre = new Offre
            {
                RecruteurId      = recruteur.Id,
                CategorieId      = model.CategorieId,
                Titre            = model.Titre,
                Description      = model.Description,
                TypeContrat      = model.TypeContrat,
                Localisation     = model.Localisation,
                SalaireMin       = model.SalaireMin,
                SalaireMax       = model.SalaireMax,
                NiveauExperience = model.NiveauExperience,
                DateExpiration   = model.DateExpiration,
                DatePublication  = DateTime.Now,
                EstActive        = true,
                Statut           = "Ouverte"
            };

            _context.Offres.Add(offre);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Offre publiée avec succès !";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Edit(int id)
        {
            if (!EstConnecteRecruteur())
                return RedirectToAction("Login", "Account");

            var recruteur = await GetRecruteurActuel();
            var offre = await _context.Offres
                .FirstOrDefaultAsync(o => o.Id == id && o.RecruteurId == recruteur!.Id);

            if (offre == null)
                return NotFound();

            var model = new OffreViewModel
            {
                Id               = offre.Id,
                Titre            = offre.Titre,
                Description      = offre.Description,
                TypeContrat      = offre.TypeContrat,
                Localisation     = offre.Localisation,
                SalaireMin       = offre.SalaireMin,
                SalaireMax       = offre.SalaireMax,
                NiveauExperience = offre.NiveauExperience,
                DateExpiration   = offre.DateExpiration,
                CategorieId      = offre.CategorieId,
                Categories       = await GetCategories()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, OffreViewModel model)
        {
            if (!EstConnecteRecruteur())
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
            {
                model.Categories = await GetCategories();
                return View(model);
            }

            var recruteur = await GetRecruteurActuel();
            var offre = await _context.Offres
                .FirstOrDefaultAsync(o => o.Id == id && o.RecruteurId == recruteur!.Id);

            if (offre == null)
                return NotFound();

            offre.Titre            = model.Titre;
            offre.Description      = model.Description;
            offre.TypeContrat      = model.TypeContrat;
            offre.Localisation     = model.Localisation;
            offre.SalaireMin       = model.SalaireMin;
            offre.SalaireMax       = model.SalaireMax;
            offre.NiveauExperience = model.NiveauExperience;
            offre.DateExpiration   = model.DateExpiration;
            offre.CategorieId      = model.CategorieId;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Offre modifiée avec succès !";
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Supprimer(int id)
        {
            if (!EstConnecteRecruteur())
                return RedirectToAction("Login", "Account");

            var recruteur = await GetRecruteurActuel();
            var offre = await _context.Offres
                .FirstOrDefaultAsync(o => o.Id == id && o.RecruteurId == recruteur!.Id);

            if (offre == null)
                return NotFound();

            _context.Offres.Remove(offre);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Offre supprimée.";
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> Candidatures(int id)
        {
            if (!EstConnecteRecruteur())
                return RedirectToAction("Login", "Account");

            var recruteur = await GetRecruteurActuel();
            var offre = await _context.Offres
                .Include(o => o.Candidatures)
                    .ThenInclude(c => c.Candidat)
                        .ThenInclude(ca => ca.User)
                .Include(o => o.Candidatures)
                    .ThenInclude(c => c.Candidat)
                        .ThenInclude(ca => ca.Competences)
                .FirstOrDefaultAsync(o => o.Id == id && o.RecruteurId == recruteur!.Id);

            if (offre == null)
                return NotFound();

            return View(offre);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> TraiterCandidature(int candidatureId,
            string statut, int offreId)
        {
            if (!EstConnecteRecruteur())
                return RedirectToAction("Login", "Account");

            var candidature = await _context.Candidatures
                .Include(c => c.Candidat)
                .FirstOrDefaultAsync(c => c.Id == candidatureId);

            if (candidature == null)
                return NotFound();

            candidature.Statut      = statut;
            candidature.DateReponse = DateTime.Now;

            var notification = new Notification
            {
                UserId       = candidature.Candidat.UserId,
                Titre        = statut == "Acceptée" ? "Candidature acceptée !" : "Candidature refusée",
                Contenu      = statut == "Acceptée"
                    ? "Félicitations ! Votre candidature a été acceptée."
                    : "Votre candidature n'a pas été retenue cette fois.",
                Type         = "Candidature",
                Lien         = "/Candidats/MesCandidatures",
                DateCreation = DateTime.Now
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Candidature marquée comme '{statut}'.";
            return RedirectToAction("Candidatures", new { id = offreId });
        }

        public async Task<IActionResult> PlanifierEntretien(int candidatureId)
        {
            if (!EstConnecteRecruteur())
                return RedirectToAction("Login", "Account");

            var candidature = await _context.Candidatures
                .Include(c => c.Candidat)
                    .ThenInclude(ca => ca.User)
                .Include(c => c.Offre)
                .FirstOrDefaultAsync(c => c.Id == candidatureId);

            if (candidature == null)
                return NotFound();

            ViewBag.Candidature = candidature;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> PlanifierEntretien(int candidatureId,
            DateTime dateEntretien, string type, string? lien,
            string? lieu, string? notes)
        {
            if (!EstConnecteRecruteur())
                return RedirectToAction("Login", "Account");

            var entretien = new Entretien
            {
                CandidatureId = candidatureId,
                DateEntretien = dateEntretien,
                Type          = type,
                Lien          = lien,
                Lieu          = lieu,
                Notes         = notes,
                Statut        = "Planifié",
                DateCreation  = DateTime.Now
            };

            _context.Entretiens.Add(entretien);

            var candidature = await _context.Candidatures
                .Include(c => c.Candidat)
                .FirstOrDefaultAsync(c => c.Id == candidatureId);

            if (candidature != null)
            {
                var notification = new Notification
                {
                    UserId       = candidature.Candidat.UserId,
                    Titre        = "Entretien planifié !",
                    Contenu      = $"Un entretien a été planifié le {dateEntretien:dd/MM/yyyy}",
                    Type         = "Entretien",
                    Lien         = "/Candidats/MesCandidatures",
                    DateCreation = DateTime.Now
                };
                _context.Notifications.Add(notification);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Entretien planifié avec succès !";
            return RedirectToAction("Candidatures",
                new { id = candidature!.OffreId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EvaluerCandidat(int candidatureId,
            int note, string? commentaire)
        {
            if (!EstConnecteRecruteur())
                return RedirectToAction("Login", "Account");

            var recruteur = await GetRecruteurActuel();
            if (recruteur == null)
                return RedirectToAction("Login", "Account");

            var candidature = await _context.Candidatures
                .FirstOrDefaultAsync(c => c.Id == candidatureId);

            if (candidature == null)
                return NotFound();

            bool dejaEvalue = await _context.Evaluations
                .AnyAsync(e => e.CandidatureId == candidatureId
                            && e.RecruteurId == recruteur.Id);

            if (!dejaEvalue)
            {
                var evaluation = new Evaluation
                {
                    CandidatId     = candidature.CandidatId,
                    RecruteurId    = recruteur.Id,
                    CandidatureId  = candidatureId,
                    Note           = note,
                    Commentaire    = commentaire,
                    DateEvaluation = DateTime.Now
                };
                _context.Evaluations.Add(evaluation);

                // ── Notifier le candidat ──────────────────────────
                var candidat = await _context.Candidats
                    .FirstOrDefaultAsync(c => c.Id == candidature.CandidatId);

                if (candidat != null)
                {
                    string etoiles = new string('⭐', note);
                    var notification = new Notification
                    {
                        UserId       = candidat.UserId,
                        Titre        = "Vous avez reçu une évaluation !",
                        Contenu      = $"Le recruteur vous a évalué : {etoiles} ({note}/5)" +
                                       (string.IsNullOrEmpty(commentaire) ? "" : $" — {commentaire}"),
                        Type         = "Evaluation",
                        Lien         = "/Candidats/MesCandidatures",
                        DateCreation = DateTime.Now
                    };
                    _context.Notifications.Add(notification);
                }

                await _context.SaveChangesAsync();
                TempData["Success"] = "Évaluation enregistrée !";
            }
            else
            {
                TempData["Erreur"] = "Vous avez déjà évalué ce candidat.";
            }

            return RedirectToAction("Candidatures",
                new { id = candidature.OffreId });
        }
    }
}