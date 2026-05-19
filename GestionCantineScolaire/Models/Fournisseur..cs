using System.ComponentModel.DataAnnotations;

namespace GestionCantine.Models
{
    public class Fournisseur
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(100)]
        [Display(Name = "Nom du fournisseur")]
        public string Nom { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'adresse est obligatoire")]
        [StringLength(200)]
        [Display(Name = "Adresse")]
        public string Adresse { get; set; } = string.Empty;

        [Required(ErrorMessage = "Le téléphone est obligatoire")]
        [Phone(ErrorMessage = "Numéro de téléphone invalide")]
        [Display(Name = "Téléphone")]
        public string Telephone { get; set; } = string.Empty;

        [Required(ErrorMessage = "L'email est obligatoire")]
        [EmailAddress(ErrorMessage = "Adresse email invalide")]
        [Display(Name = "Email")]
        public string Email { get; set; } = string.Empty;

        [StringLength(200)]
        [Display(Name = "Produits fournis")]
        public string? Produits { get; set; }

        [Required]
        [Display(Name = "Statut")]
        public StatutFournisseur Statut { get; set; } = StatutFournisseur.Actif;

        // Navigation
        public ICollection<Repas> Repas { get; set; } = new List<Repas>();
    }

    public enum StatutFournisseur
    {
        [Display(Name = "Actif")]
        Actif,
        [Display(Name = "En attente contrat")]
        EnAttenteContrat,
        [Display(Name = "Inactif")]
        Inactif
    }
}