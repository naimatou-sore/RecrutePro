namespace Recrutement.Models
{
    public class Candidature
    {
        public int Id { get; set; }
        public int CandidatId { get; set; }
        public int OffreId { get; set; }
        public string LettreMotivation { get; set; } = string.Empty;
        public string? CVJoint { get; set; }
        public string Statut { get; set; } = "En attente";
        public DateTime DateCandidature { get; set; } = DateTime.Now;
        public DateTime? DateReponse { get; set; }
        public string? CommentaireRecruteur { get; set; }

        // Navigation
        public Candidat Candidat { get; set; } = null!;
        public Offre Offre { get; set; } = null!;
        public ICollection<Evaluation> Evaluations { get; set; } = new List<Evaluation>(); // 
        public ICollection<Entretien> Entretiens { get; set; } = new List<Entretien>();    // 
    }
}