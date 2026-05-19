using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionCantine.Models
{
    public class Compte
    {
        public int Id { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0, double.MaxValue, ErrorMessage = "Le solde ne peut pas être négatif")]
        [Display(Name = "Solde (Dh)")]
        public decimal Solde { get; set; } = 0;

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date de création")]
        public DateTime DateCreation { get; set; } = DateTime.Today;

        [DataType(DataType.Date)]
        [Display(Name = "Dernière recharge")]
        public DateTime? DerniereRecharge { get; set; }

        // Statut calculé selon le solde
        [NotMapped]
        [Display(Name = "Statut")]
        public string Statut => Solde switch
        {
            <= 0 => "Vide",
            <= 50 => "Faible",
            _ => "OK"
        };

        // Clé étrangère vers Enfant (relation 1-to-1)
        [Required]
        public int EnfantId { get; set; }

        // Navigation
        public Enfant? Enfant { get; set; }
    }
}