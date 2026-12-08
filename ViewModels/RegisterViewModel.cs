using System.ComponentModel.DataAnnotations;

namespace Recrutement.ViewModels
{
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Le nom est obligatoire")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire")]
        public string Prenom { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email est obligatoire")]
        [EmailAddress(ErrorMessage = "Email invalide")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        [MinLength(6, ErrorMessage = "Minimum 6 caractères")]
        [DataType(DataType.Password)]
        public string MotDePasse { get; set; } = string.Empty;

        [Required(ErrorMessage = "Veuillez confirmer le mot de passe")]
        [DataType(DataType.Password)]
        [Compare("MotDePasse", ErrorMessage = "Les mots de passe ne correspondent pas")]
        public string ConfirmMotDePasse { get; set; } = string.Empty;

        [Required(ErrorMessage = "Veuillez choisir un rôle")]
        public string Role { get; set; } = string.Empty; // "Candidat" ou "Recruteur"

        // Champs Recruteur (affichés si Role == "Recruteur")
        public string? NomEntreprise { get; set; }
        public string? Secteur { get; set; }
        public string? Localisation { get; set; }
    }
}