using GestionCantineScolaire.Models;
using System.ComponentModel.DataAnnotations;

namespace GestionCantine.Models
{
    public class Parent
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(50, ErrorMessage = "Le nom ne peut pas dépasser 50 caractères")]
        [Display(Name = "Nom")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire")]
        [StringLength(50, ErrorMessage = "Le prénom ne peut pas dépasser 50 caractères")]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le CIN est obligatoire")]
        [StringLength(10, MinimumLength = 6, ErrorMessage = "CIN invalide")]
        [Display(Name = "CIN")]
        public string CIN { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le téléphone est obligatoire")]
        [Phone(ErrorMessage = "Numéro de téléphone invalide")]
        [Display(Name = "Téléphone")]
        public string Telephone { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email est obligatoire")]
        [EmailAddress(ErrorMessage = "Adresse email invalide")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        // Propriété calculée (non mappée en BD)
        [Display(Name = "Nom complet")]
        public string NomComplet => $"{Prenom} {Nom}";

        // Navigation
        public ICollection<Enfant> Enfants { get; set; } = new List<Enfant>();
    }
}