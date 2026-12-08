namespace Recrutement.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string MotDePasse { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // "Candidat", "Recruteur", "Administrateur"
        public DateTime DateCreation { get; set; } = DateTime.Now;
        public bool EstActif { get; set; } = true;
        public string? Telephone { get; set; }

        // Navigation
        public Candidat? Candidat { get; set; }
        public Recruteur? Recruteur { get; set; }
        public Administrateur? Administrateur { get; set; }
    }
}