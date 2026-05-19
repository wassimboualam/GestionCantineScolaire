using GestionCantineScolaire.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionCantine.Models
{
    public class Enfant
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(50)]
        [Display(Name = "Nom")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le prénom est obligatoire")]
        [StringLength(50)]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = string.Empty;

        [Required(ErrorMessage = "La date de naissance est obligatoire")]
        [DataType(DataType.Date)]
        [Display(Name = "Date de naissance")]
        public DateTime DateNaissance { get; set; }

        [Required(ErrorMessage = "La classe est obligatoire")]
        [StringLength(20)]
        [Display(Name = "Classe")]
        public string Classe { get; set; } = string.Empty;

        [StringLength(300, ErrorMessage = "Maximum 300 caractères")]
        [Display(Name = "Allergies / Remarques")]
        public string? Allergies { get; set; }

        // Propriété calculée (non mappée en BD)
        [NotMapped]
        [Display(Name = "Âge")]
        public int Age => DateTime.Today.Year - DateNaissance.Year;

        [NotMapped]
        [Display(Name = "Nom complet")]
        public string NomComplet => $"{Prenom} {Nom}";

        // Clé étrangère vers Parent
        [Required(ErrorMessage = "Le parent est obligatoire")]
        [Display(Name = "Parent")]
        public int ParentId { get; set; }

        // Navigation
        public Parent? Parent { get; set; }
        public Compte? Compte { get; set; }
        public ICollection<Commande> Commandes { get; set; } = new List<Commande>();
    }
}