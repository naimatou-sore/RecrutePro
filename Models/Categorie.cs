namespace Recrutement.Models
{
    public class Categorie
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Icone { get; set; }  // classe Bootstrap icon ou nom icône

        // Navigation
        public ICollection<Offre> Offres { get; set; } = new List<Offre>();
    }
}