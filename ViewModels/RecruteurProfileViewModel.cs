using System.ComponentModel.DataAnnotations;

namespace Recrutement.ViewModels
{
    public class RecruteurProfileViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom de l'entreprise est obligatoire")]
        public string NomEntreprise { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le secteur est obligatoire")]
        public string Secteur { get; set; } = string.Empty;

        public string? Description { get; set; }
        public string? SiteWeb { get; set; }

        [Required(ErrorMessage = "La localisation est obligatoire")]
        public string Localisation { get; set; } = string.Empty;

        public string? LogoActuel { get; set; }
        public IFormFile? Logo { get; set; }

        // Infos User
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}