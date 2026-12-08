using System.ComponentModel.DataAnnotations;

namespace Recrutement.ViewModels
{
    public class CandidatProfileViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le titre est obligatoire")]
        public string Titre { get; set; } = string.Empty;

        public string? Bio { get; set; }

        [Required(ErrorMessage = "La localisation est obligatoire")]
        public string Localisation { get; set; } = string.Empty;

        public string Disponibilite { get; set; } = string.Empty;
        public int AnneesExperience { get; set; }

        public string? CVActuel { get; set; }
        public IFormFile? CV { get; set; }

        public string? PhotoActuelle { get; set; }
        public IFormFile? Photo { get; set; }

        // Infos User
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;

        // Compétences
        public List<CompetenceViewModel> Competences { get; set; } = new();
    }

    public class CompetenceViewModel
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Niveau { get; set; } = string.Empty;
    }
}