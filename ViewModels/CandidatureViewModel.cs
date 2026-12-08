using System.ComponentModel.DataAnnotations;

namespace Recrutement.ViewModels
{
    public class CandidatureViewModel
    {
        public int OffreId { get; set; }
        public string? TitreOffre { get; set; }
        public string? NomEntreprise { get; set; }

        [Required(ErrorMessage = "La lettre de motivation est obligatoire")]
        [MinLength(50, ErrorMessage = "Minimum 50 caractères")]
        public string LettreMotivation { get; set; } = string.Empty;

        public IFormFile? CVJoint { get; set; }
    }
}