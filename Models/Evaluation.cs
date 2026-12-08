namespace Recrutement.Models
{
    public class Evaluation
    {
        public int Id { get; set; }
        public int CandidatId { get; set; }
        public int RecruteurId { get; set; }
        public int CandidatureId { get; set; }
        public int Note { get; set; }            // Note de 1 à 5
        public string? Commentaire { get; set; }
        public DateTime DateEvaluation { get; set; } = DateTime.Now;

        // Navigation
        public Candidat Candidat { get; set; } = null!;
        public Recruteur Recruteur { get; set; } = null!;
        public Candidature Candidature { get; set; } = null!;
    }
}