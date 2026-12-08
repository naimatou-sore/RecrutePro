using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Recrutement.Models;

namespace Recrutement.Controllers
{
    public class MessagesController : Controller
    {
        private readonly AppDbContext _context;

        public MessagesController(AppDbContext context)
        {
            _context = context;
        }

        private bool EstConnecte() =>
            HttpContext.Session.GetString("UserRole") != null;

        // ── POST: /Messages/Envoyer ───────────────────────────
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Envoyer(int conversationId, string contenu)
        {
            if (!EstConnecte())
                return RedirectToAction("Login", "Account");

            if (string.IsNullOrWhiteSpace(contenu))
            {
                TempData["Erreur"] = "Le message ne peut pas être vide.";
                return RedirectToAction("Detail", "Conversations",
                    new { id = conversationId });
            }

            int userId = HttpContext.Session.GetInt32("UserId")!.Value;

            var message = new Message
            {
                ConversationId = conversationId,
                ExpediteurId   = userId,
                Contenu        = contenu.Trim(),
                DateEnvoi      = DateTime.Now,
                EstLu          = false
            };

            _context.Messages.Add(message);

            // Notifier le destinataire
            var conversation = await _context.Conversations
                .Include(c => c.Candidat).ThenInclude(ca => ca.User)
                .Include(c => c.Recruteur).ThenInclude(r => r.User)
                .FirstOrDefaultAsync(c => c.Id == conversationId);

            if (conversation != null)
            {
                string role = HttpContext.Session.GetString("UserRole")!;
                string nomExpediteur = HttpContext.Session.GetString("UserNom")!;

                int destinataireUserId = role == "Candidat"
                    ? conversation.Recruteur.UserId
                    : conversation.Candidat.UserId;

                var notification = new Notification
                {
                    UserId       = destinataireUserId,
                    Titre        = "Nouveau message",
                    Contenu      = $"{nomExpediteur} vous a envoyé un message",
                    Type         = "Message",
                    Lien         = $"/Conversations/Detail/{conversationId}",
                    DateCreation = DateTime.Now
                };

                _context.Notifications.Add(notification);
            }

            await _context.SaveChangesAsync();

            return RedirectToAction("Detail", "Conversations",
                new { id = conversationId });
        }
    }
}