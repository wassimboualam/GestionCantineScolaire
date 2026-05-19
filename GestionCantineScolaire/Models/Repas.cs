using GestionCantineScolaire.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionCantine.Models
{
    public class Repas
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom du repas est obligatoire")]
        [StringLength(100)]
        [Display(Name = "Nom du repas")]
        public string Nom { get; set; } = string.Empty;

        [StringLength(300)]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Le prix est obligatoire")]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, 1000, ErrorMessage = "Le prix doit être supérieur à 0")]
        [Display(Name = "Prix (Dh)")]
        public decimal Prix { get; set; }

        [Required(ErrorMessage = "La date est obligatoire")]
        [DataType(DataType.Date)]
        [Display(Name = "Date du repas")]
        public DateTime DateRepas { get; set; }

        [Required]
        [Display(Name = "Statut")]
        public StatutRepas Statut { get; set; } = StatutRepas.Disponible;

        // Clé étrangère vers Fournisseur
        [Required(ErrorMessage = "Le fournisseur est obligatoire")]
        [Display(Name = "Fournisseur")]
        public int FournisseurId { get; set; }

        // Navigation
        public Fournisseur? Fournisseur { get; set; }
        public ICollection<Commande> Commandes { get; set; } = new List<Commande>();
    }

    public enum StatutRepas
    {
        [Display(Name = "Disponible")]
        Disponible,
        [Display(Name = "Indisponible")]
        Indisponible,
        [Display(Name = "Programmé")]
        Programme
    }
}