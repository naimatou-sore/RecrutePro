using Microsoft.AspNetCore.Mvc;
using Recrutement.Models;

namespace Recrutement.Controllers
{
    public class CompetencesController : Controller
    {
        private readonly AppDbContext _context;

        public CompetencesController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UserRole") == null)
                return RedirectToAction("Login", "Account");

            return RedirectToAction("Profil", "Candidats");
        }
    }
}