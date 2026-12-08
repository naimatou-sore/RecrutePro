namespace Recrutement.Models
{
    public class Competence
    {
        public int Id { get; set; }
        public int CandidatId { get; set; }
        public string Nom { get; set; } = string.Empty;       // ex: "C#", "React"
        public string Niveau { get; set; } = string.Empty;    // "Débutant", "Intermédiaire", "Expert"

        // Navigation
        public Candidat Candidat { get; set; } = null!;
    }
}