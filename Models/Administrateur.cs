namespace Recrutement.Models
{
    public class Administrateur
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Poste { get; set; } = string.Empty;

        // Navigation
        public User User { get; set; } = null!;
    }
}