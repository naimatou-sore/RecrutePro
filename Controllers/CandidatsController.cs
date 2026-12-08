using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Recrutement.Models;
using Recrutement.ViewModels;

namespace Recrutement.Controllers
{
    public class CandidatsController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public CandidatsController(AppDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        private bool EstConnecteCandidat()
        {
            return HttpContext.Session.GetString("UserRole") == "Candidat";
        }

        private async Task<Candidat?> GetCandidatActuel()
        {
            int userId = HttpContext.Session.GetInt32("UserId")!.Value;
            return await _context.Candidats
                .Include(c => c.User)
                .Include(c => c.Competences)
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }

        public async Task<IActionResult> Dashboard()
        {
            if (!EstConnecteCandidat())
                return RedirectToAction("Login", "Account");

            var candidat = await GetCandidatActuel();
            if (candidat == null)
                return RedirectToAction("Login", "Account");

            var candidatures = await _context.Candidatures
                .Where(c => c.CandidatId == candidat.Id)
                .ToListAsync();

            ViewBag.NomComplet        = candidat.User.Prenom + " " + candidat.User.Nom;
            ViewBag.TotalCandidatures = candidatures.Count;
            ViewBag.EnAttente         = candidatures.Count(c => c.Statut == "En attente");
            ViewBag.Acceptees         = candidatures.Count(c => c.Statut == "Acceptée");
            ViewBag.Refusees          = candidatures.Count(c => c.Statut == "Refusée");

            int userId = HttpContext.Session.GetInt32("UserId")!.Value;
            ViewBag.Notifications = await _context.Notifications
                .Where(n => n.UserId == userId && !n.EstLue)
                .OrderByDescending(n => n.DateCreation)
                .Take(5)
                .ToListAsync();

            return View(candidat);
        }

        public async Task<IActionResult> Profil()
        {
            if (!EstConnecteCandidat())
                return RedirectToAction("Login", "Account");

            var candidat = await GetCandidatActuel();
            if (candidat == null)
                return RedirectToAction("Login", "Account");

            var model = new CandidatProfileViewModel
            {
                Id               = candidat.Id,
                Titre            = candidat.Titre,
                Bio              = candidat.Bio,
                Localisation     = candidat.Localisation,
                Disponibilite    = candidat.Disponibilite,
                AnneesExperience = candidat.AnneesExperience,
                CVActuel         = candidat.CV,
                PhotoActuelle    = candidat.Photo,
                Nom              = candidat.User.Nom,
                Prenom           = candidat.User.Prenom,
                Email            = candidat.User.Email,
                Competences      = candidat.Competences.Select(c => new CompetenceViewModel
                {
                    Id     = c.Id,
                    Nom    = c.Nom,
                    Niveau = c.Niveau
                }).ToList()
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Profil(CandidatProfileViewModel model)
        {
            if (!EstConnecteCandidat())
                return RedirectToAction("Login", "Account");

            if (!ModelState.IsValid)
                return View(model);

            var candidat = await _context.Candidats
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == model.Id);

            if (candidat == null)
                return RedirectToAction("Login", "Account");

            if (model.Photo != null)
            {
                string dossier = Path.Combine(_env.WebRootPath, "uploads", "photos");
                Directory.CreateDirectory(dossier);
                string nomFichier = Guid.NewGuid() + Path.GetExtension(model.Photo.FileName);
                string chemin = Path.Combine(dossier, nomFichier);
                using var stream = new FileStream(chemin, FileMode.Create);
                await model.Photo.CopyToAsync(stream);
                candidat.Photo = "/uploads/photos/" + nomFichier;
            }

            if (model.CV != null)
            {
                string dossier = Path.Combine(_env.WebRootPath, "uploads", "cvs");
                Directory.CreateDirectory(dossier);
                string nomFichier = Guid.NewGuid() + Path.GetExtension(model.CV.FileName);
                string chemin = Path.Combine(dossier, nomFichier);
                using var stream = new FileStream(chemin, FileMode.Create);
                await model.CV.CopyToAsync(stream);
                candidat.CV = "/uploads/cvs/" + nomFichier;
            }

            candidat.Titre            = model.Titre;
            candidat.Bio              = model.Bio;
            candidat.Localisation     = model.Localisation;
            candidat.Disponibilite    = model.Disponibilite;
            candidat.AnneesExperience = model.AnneesExperience;
            candidat.User.Nom         = model.Nom;
            candidat.User.Prenom      = model.Prenom;

            await _context.SaveChangesAsync();

            TempData["Success"] = "Profil mis à jour avec succès !";
            return RedirectToAction("Profil");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AjouterCompetence(string nom, string niveau)
        {
            if (!EstConnecteCandidat())
                return RedirectToAction("Login", "Account");

            var candidat = await GetCandidatActuel();
            if (candidat == null)
                return RedirectToAction("Login", "Account");

            var competence = new Competence
            {
                CandidatId = candidat.Id,
                Nom        = nom,
                Niveau     = niveau
            };

            _context.Competences.Add(competence);
            await _context.SaveChangesAsync();

            TempData["Success"] = "Compétence ajoutée !";
            return RedirectToAction("Profil");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SupprimerCompetence(int id)
        {
            if (!EstConnecteCandidat())
                return RedirectToAction("Login", "Account");

            var competence = await _context.Competences.FindAsync(id);
            if (competence != null)
            {
                _context.Competences.Remove(competence);
                await _context.SaveChangesAsync();
            }

            TempData["Success"] = "Compétence supprimée.";
            return RedirectToAction("Profil");
        }

        public async Task<IActionResult> MesCandidatures()
        {
            if (!EstConnecteCandidat())
                return RedirectToAction("Login", "Account");

            var candidat = await GetCandidatActuel();
            if (candidat == null)
                return RedirectToAction("Login", "Account");

            var candidatures = await _context.Candidatures
                .Include(c => c.Offre)
                    .ThenInclude(o => o.Recruteur)


                    .Include(c => c.Evaluations)      
    .Include(c => c.Entretiens)     


                .Where(c => c.CandidatId == candidat.Id)
                .OrderByDescending(c => c.DateCandidature)
                .ToListAsync();

            return View(candidatures);
        }

        public async Task<IActionResult> Explorer(string? recherche, string? typeContrat,
                                                   int? categorieId, string? localisation)
        {
            if (!EstConnecteCandidat())
                return RedirectToAction("Login", "Account");

            var query = _context.Offres
                .Include(o => o.Recruteur)
                .Include(o => o.Categorie)
                .Where(o => o.EstActive)
                .AsQueryable();

            if (!string.IsNullOrEmpty(recherche))
                query = query.Where(o => o.Titre.Contains(recherche)
                                      || o.Description.Contains(recherche));

            if (!string.IsNullOrEmpty(typeContrat))
                query = query.Where(o => o.TypeContrat == typeContrat);

            if (categorieId.HasValue)
                query = query.Where(o => o.CategorieId == categorieId);

            if (!string.IsNullOrEmpty(localisation))
                query = query.Where(o => o.Localisation.Contains(localisation));

            ViewBag.Recherche    = recherche;
            ViewBag.TypeContrat  = typeContrat;
            ViewBag.CategorieId  = categorieId;
            ViewBag.Localisation = localisation;
            ViewBag.Categories   = await _context.Categories.ToListAsync();

            var offres = await query
                .OrderByDescending(o => o.DatePublication)
                .ToListAsync();

            return View(offres);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AjouterFavori(int offreId)
        {
            if (!EstConnecteCandidat())
                return RedirectToAction("Login", "Account");

            var candidat = await GetCandidatActuel();
            if (candidat == null)
                return RedirectToAction("Login", "Account");

            bool dejaFavori = await _context.Favoris
                .AnyAsync(f => f.CandidatId == candidat.Id && f.OffreId == offreId);

            if (!dejaFavori)
            {
                var favori = new Favori
                {
                    CandidatId = candidat.Id,
                    OffreId    = offreId,
                    DateAjout  = DateTime.Now
                };
                _context.Favoris.Add(favori);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Offre ajoutée aux favoris !";
            }
            else
            {
                TempData["Erreur"] = "Cette offre est déjà dans vos favoris.";
            }

            return RedirectToAction("Explorer");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SupprimerFavori(int favoriId)
        {
            if (!EstConnecteCandidat())
                return RedirectToAction("Login", "Account");

            var favori = await _context.Favoris.FindAsync(favoriId);
            if (favori != null)
            {
                _context.Favoris.Remove(favori);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Offre retirée des favoris.";
            }

            return RedirectToAction("MesFavoris");
        }

        public async Task<IActionResult> MesFavoris()
        {
            if (!EstConnecteCandidat())
                return RedirectToAction("Login", "Account");

            var candidat = await GetCandidatActuel();
            if (candidat == null)
                return RedirectToAction("Login", "Account");

            var favoris = await _context.Favoris
                .Include(f => f.Offre)
                    .ThenInclude(o => o.Recruteur)
                .Include(f => f.Offre)
                    .ThenInclude(o => o.Categorie)
                .Where(f => f.CandidatId == candidat.Id)
                .OrderByDescending(f => f.DateAjout)
                .ToListAsync();

            return View(favoris);
        }
    }
}