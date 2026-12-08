namespace Recrutement.Models
{
    public class Candidat
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Titre { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public string Localisation { get; set; } = string.Empty;
        public string? CV { get; set; }
        public string? Photo { get; set; }
        public int AnneesExperience { get; set; }
        public string Disponibilite { get; set; } = string.Empty;
        public string? NiveauEtudes { get; set; }    // ← NOUVEAU

        // Navigation
        public User User { get; set; } = null!;
        public ICollection<Candidature> Candidatures { get; set; } = new List<Candidature>();
        public ICollection<Competence> Competences { get; set; } = new List<Competence>();
        public ICollection<Conversation> Conversations { get; set; } = new List<Conversation>();
        public ICollection<Favori> Favoris { get; set; } = new List<Favori>();
        public ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>();
    }
}