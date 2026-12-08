namespace Recrutement.Models
{
    public class Recruteur
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string NomEntreprise { get; set; } = string.Empty;
        public string Secteur { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Logo { get; set; }
        public string? SiteWeb { get; set; }
        public string Localisation { get; set; } = string.Empty;

        // Navigation
        public User User { get; set; } = null!;
        public ICollection<Offre> Offres { get; set; } = new List<Offre>();
        public ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();
    }
}