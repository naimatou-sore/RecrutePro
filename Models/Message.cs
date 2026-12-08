namespace Recrutement.Models
{
    public class Message
    {
        public int Id { get; set; }
        public int ConversationId { get; set; }
        public int ExpediteurId { get; set; }  // UserId de l'expéditeur
        public string Contenu { get; set; } = string.Empty;
        public DateTime DateEnvoi { get; set; } = DateTime.Now;
        public bool EstLu { get; set; } = false;

        // Navigation
        public Conversation Conversation { get; set; } = null!;
        public User Expediteur { get; set; } = null!;
    }
}