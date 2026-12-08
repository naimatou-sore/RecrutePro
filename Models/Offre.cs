namespace Recrutement.Models
{
    public class Offre
    {
        public int Id { get; set; }
        public int RecruteurId { get; set; }
        public int CategorieId { get; set; }
        public string Titre { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string TypeContrat { get; set; } = string.Empty;  // "CDI", "CDD", "Freelance", "Stage"
        public string Localisation { get; set; } = string.Empty;
        public decimal? SalaireMin { get; set; }
        public decimal? SalaireMax { get; set; }
        public string NiveauExperience { get; set; } = string.Empty; // "Junior", "Senior", etc.
        public DateTime DatePublication { get; set; } = DateTime.Now;
        public DateTime? DateExpiration { get; set; }
        public bool EstActive { get; set; } = true;
        public string Statut { get; set; } = "Ouverte"; // "Ouverte", "Fermée", "Pourvue"

        // Navigation
        public Recruteur Recruteur { get; set; } = null!;
        public Categorie Categorie { get; set; } = null!;
        public ICollection<Candidature> Candidatures { get; set; } = new List<Candidature>();
    }
}