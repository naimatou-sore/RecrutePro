namespace Recrutement.Models
{
    public class Favori
    {
        public int Id { get; set; }
        public int CandidatId { get; set; }
        public int OffreId { get; set; }
        public DateTime DateAjout { get; set; } = DateTime.Now;

        // Navigation
        public Candidat Candidat { get; set; } = null!;
        public Offre Offre { get; set; } = null!;
    }
}