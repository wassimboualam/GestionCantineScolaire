using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionCantine.Models
{
    public class Commande
    {
        public int Id { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date de commande")]
        public DateTime DateCommande { get; set; } = DateTime.Today;

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Le montant doit être positif")]
        [Display(Name = "Montant (Dh)")]
        public decimal Montant { get; set; }

        [Required]
        [Display(Name = "Statut")]
        public StatutCommande Statut { get; set; } = StatutCommande.EnAttente;

        // Clé étrangère vers Enfant
        [Required(ErrorMessage = "L'enfant est obligatoire")]
        [Display(Name = "Enfant")]
        public int EnfantId { get; set; }

        // Clé étrangère vers Repas
        [Required(ErrorMessage = "Le repas est obligatoire")]
        [Display(Name = "Repas")]
        public int RepasId { get; set; }

        // Navigation
        public Enfant? Enfant { get; set; }
        public Repas? Repas { get; set; }
    }

    public enum StatutCommande
    {
        [Display(Name = "Payée")]
        Payee,
        [Display(Name = "En attente")]
        EnAttente,
        [Display(Name = "Annulée")]
        Annulee
    }
}