using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Recrutement.Models;
using Recrutement.ViewModels;
using System.Security.Cryptography;
using System.Text;

namespace Recrutement.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        // ── GET: /Account/Login ───────────────────────────────
        public IActionResult Login()
        {
            if (HttpContext.Session.GetString("UserEmail") != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        // ── POST: /Account/Login ──────────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            string motDePasseHash = HashMotDePasse(model.MotDePasse);

            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == model.Email
                                       && u.MotDePasse == motDePasseHash
                                       && u.EstActif);

            if (user == null)
            {
                ModelState.AddModelError("", "Email ou mot de passe incorrect");
                return View(model);
            }

            // Enregistrer la session
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserNom", user.Prenom + " " + user.Nom);
            HttpContext.Session.SetString("UserRole", user.Role);

            // Redirection selon le rôle
            return user.Role switch
            {
                "Candidat" => RedirectToAction("Dashboard", "Candidats"),
                "Recruteur" => RedirectToAction("Dashboard", "Recruteurs"),
                "Administrateur" => RedirectToAction("Dashboard", "Administrateurs"),
                _ => RedirectToAction("Index", "Home")
            };
        }

        // ── GET: /Account/Register ────────────────────────────
        public IActionResult Register()
        {
            if (HttpContext.Session.GetString("UserEmail") != null)
                return RedirectToAction("Index", "Home");
            return View();
        }

        // ── POST: /Account/Register ───────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Vérifier si l'email existe déjà
            bool emailExiste = await _context.Users
                .AnyAsync(u => u.Email == model.Email);

            if (emailExiste)
            {
                ModelState.AddModelError("Email", "Cet email est déjà utilisé");
                return View(model);
            }

            // Validation spécifique Recruteur
            if (model.Role == "Recruteur" && string.IsNullOrEmpty(model.NomEntreprise))
            {
                ModelState.AddModelError("NomEntreprise", "Le nom de l'entreprise est obligatoire");
                return View(model);
            }

            // Créer l'utilisateur
            var user = new User
            {
                Nom           = model.Nom,
                Prenom        = model.Prenom,
                Email         = model.Email,
                MotDePasse    = HashMotDePasse(model.MotDePasse),
                Role          = model.Role,
                DateCreation  = DateTime.Now,
                EstActif      = true
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // Créer le profil selon le rôle
            if (model.Role == "Candidat")
            {
                var candidat = new Candidat
                {
                    UserId        = user.Id,
                    Titre         = "",
                    Bio           = "",
                    Localisation  = "",
                    Disponibilite = "Immédiat"
                };
                _context.Candidats.Add(candidat);
            }
            else if (model.Role == "Recruteur")
            {
                var recruteur = new Recruteur
                {
                    UserId       = user.Id,
                    NomEntreprise = model.NomEntreprise!,
                    Secteur      = model.Secteur ?? "",
                    Localisation = model.Localisation ?? ""
                };
                _context.Recruteurs.Add(recruteur);
            }

            await _context.SaveChangesAsync();

            TempData["Success"] = "Compte créé avec succès ! Connectez-vous.";
            return RedirectToAction("Login");
        }




        // ── GET: /Account/Logout ──────────────────────────────
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }



        // ── Utilitaire : hashage SHA256 ───────────────────────
        private static string HashMotDePasse(string motDePasse)
        {
            using var sha256 = SHA256.Create();
            byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(motDePasse));
            return Convert.ToBase64String(bytes);
        }
    }
}