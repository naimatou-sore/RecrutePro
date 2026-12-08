using Microsoft.AspNetCore.Mvc;
using Recrutement.Models;

namespace Recrutement.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Si déjà connecté, rediriger vers le bon dashboard
            var role = HttpContext.Session.GetString("UserRole");
            //if (role == "Candidat") return RedirectToAction("Dashboard", "Candidats");

            //if (role == "Recruteur") return RedirectToAction("Dashboard", "Recruteurs");
            //if (role == "Administrateur") return RedirectToAction("Dashboard", "Administrateurs");

            return View();
        }

        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = System.Diagnostics.Activity.Current?.Id
                            ?? HttpContext.TraceIdentifier
            });
        }
    }
}