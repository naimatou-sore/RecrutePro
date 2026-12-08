namespace Recrutement.Models
{
    public class Entretien
    {
        public int Id { get; set; }
        public int CandidatureId { get; set; }
        public DateTime DateEntretien { get; set; }
        public string Type { get; set; } = string.Empty; // "Présentiel", "Visio", "Téléphone"
        public string? Lien { get; set; }                // lien visio si applicable
        public string? Lieu { get; set; }                // adresse si présentiel
        public string Statut { get; set; } = "Planifié"; // "Planifié", "Confirmé", "Annulé", "Réalisé"
        public string? Notes { get; set; }
        public DateTime DateCreation { get; set; } = DateTime.Now;

        // Navigation
        public Candidature Candidature { get; set; } = null!;
    }
}