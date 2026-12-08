using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Recrutement.ViewModels
{
    public class OffreViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le titre est obligatoire")]
        public string Titre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La description est obligatoire")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le type de contrat est obligatoire")]
        public string TypeContrat { get; set; } = string.Empty;

        [Required(ErrorMessage = "La localisation est obligatoire")]
        public string Localisation { get; set; } = string.Empty;

        public decimal? SalaireMin { get; set; }
        public decimal? SalaireMax { get; set; }

        [Required(ErrorMessage = "Le niveau est obligatoire")]
        public string NiveauExperience { get; set; } = string.Empty;

        public DateTime? DateExpiration { get; set; }

        [Required(ErrorMessage = "La catégorie est obligatoire")]
        public int CategorieId { get; set; }

        // Pour remplir le dropdown des catégories
        public List<SelectListItem> Categories { get; set; } = new();
    }
}