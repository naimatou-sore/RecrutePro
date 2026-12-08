namespace Recrutement.Models
{
    public class Conversation
    {
        public int Id { get; set; }
        public int CandidatId { get; set; }
        public int RecruteurId { get; set; }
        public int? OffreId { get; set; }   // conversation liée à une offre (optionnel)
        public DateTime DateCreation { get; set; } = DateTime.Now;
        public bool EstArchivee { get; set; } = false;

        // Navigation
        public Candidat Candidat { get; set; } = null!;
        public Recruteur Recruteur { get; set; } = null!;
        public Offre? Offre { get; set; }
        public ICollection<Message> Messages { get; set; } = new List<Message>();
    }
}