namespace Recrutement.Models
{
    public class Notification
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Titre { get; set; } = string.Empty;
        public string Contenu { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty; // "Candidature", "Message", "Offre"
        public bool EstLue { get; set; } = false;
        public DateTime DateCreation { get; set; } = DateTime.Now;
        public string? Lien { get; set; }  // URL de redirection au clic

        // Navigation
        public User User { get; set; } = null!;
    }
}