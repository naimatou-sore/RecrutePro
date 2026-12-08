using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Recrutement.Models;

namespace Recrutement.Controllers
{
    public class ConversationsController : Controller
    {
        private readonly AppDbContext _context;

        public ConversationsController(AppDbContext context)
        {
            _context = context;
        }

        private int GetUserId() => HttpContext.Session.GetInt32("UserId")!.Value;
        private string GetRole() => HttpContext.Session.GetString("UserRole") ?? "";

        private bool EstConnecte() => HttpContext.Session.GetString("UserRole") != null;

        // ── GET: /Conversations/Index ─────────────────────────
        public async Task<IActionResult> Index()
        {
            if (!EstConnecte())
                return RedirectToAction("Login", "Account");

            int userId = GetUserId();
            string role = GetRole();

            List<Conversation> conversations;

            if (role == "Candidat")
            {
                var candidat = await _context.Candidats
                    .FirstOrDefaultAsync(c => c.UserId == userId);

                conversations = await _context.Conversations
                    .Include(c => c.Recruteur).ThenInclude(r => r.User)
                    .Include(c => c.Messages)
                    .Include(c => c.Offre)
                    .Where(c => c.CandidatId == candidat!.Id)
                    .OrderByDescending(c => c.Messages
                        .Max(m => (DateTime?)m.DateEnvoi))
                    .ToListAsync();
            }
            else if (role == "Recruteur")
            {
                var recruteur = await _context.Recruteurs
                    .FirstOrDefaultAsync(r => r.UserId == userId);

                conversations = await _context.Conversations
                    .Include(c => c.Candidat).ThenInclude(ca => ca.User)
                    .Include(c => c.Messages)
                    .Include(c => c.Offre)
                    .Where(c => c.RecruteurId == recruteur!.Id)
                    .OrderByDescending(c => c.Messages
                        .Max(m => (DateTime?)m.DateEnvoi))
                    .ToListAsync();
            }
            else
            {
                return RedirectToAction("Login", "Account");
            }

            return View(conversations);
        }

        // ── GET: /Conversations/Detail/5 ──────────────────────
        public async Task<IActionResult> Detail(int id)
        {
            if (!EstConnecte())
                return RedirectToAction("Login", "Account");

            var conversation = await _context.Conversations
                .Include(c => c.Candidat).ThenInclude(ca => ca.User)
                .Include(c => c.Recruteur).ThenInclude(r => r.User)
                .Include(c => c.Offre)
                .Include(c => c.Messages).ThenInclude(m => m.Expediteur)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (conversation == null)
                return NotFound();

            // Marquer les messages comme lus
            int userId = GetUserId();
            var messagesNonLus = conversation.Messages
                .Where(m => m.ExpediteurId != userId && !m.EstLu)
                .ToList();

            foreach (var msg in messagesNonLus)
                msg.EstLu = true;

            await _context.SaveChangesAsync();

            ViewBag.UserId = userId;
            return View(conversation);
        }

        // ── POST: /Conversations/Creer ────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Creer(int recruteurId, int? offreId)
        {
            if (!EstConnecte())
                return RedirectToAction("Login", "Account");

            int userId = GetUserId();
            var candidat = await _context.Candidats
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (candidat == null)
                return RedirectToAction("Login", "Account");

            // Vérifier si conversation existe déjà
            var existante = await _context.Conversations
                .FirstOrDefaultAsync(c => c.CandidatId == candidat.Id
                                       && c.RecruteurId == recruteurId
                                       && c.OffreId == offreId);

            if (existante != null)
                return RedirectToAction("Detail", new { id = existante.Id });

            var conversation = new Conversation
            {
                CandidatId   = candidat.Id,
                RecruteurId  = recruteurId,
                OffreId      = offreId,
                DateCreation = DateTime.Now
            };

            _context.Conversations.Add(conversation);
            await _context.SaveChangesAsync();

            return RedirectToAction("Detail", new { id = conversation.Id });
        }
    }
}