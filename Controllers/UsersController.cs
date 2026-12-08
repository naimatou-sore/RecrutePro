using Microsoft.AspNetCore.Mvc;
using Recrutement.Models;

namespace Recrutement.Controllers
{
    public class UsersController : Controller
    {
        private readonly AppDbContext _context;

        public UsersController(AppDbContext context)
        {
            _context = context;
        }

        // Réservé pour des actions futures sur les users
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("UserRole") == null)
                return RedirectToAction("Login", "Account");

            return RedirectToAction("Index", "Home");
        }
    }
}