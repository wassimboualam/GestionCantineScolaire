using Microsoft.EntityFrameworkCore;
using GestionCantine.Models;

namespace GestionCantine.Data
{
    public class CantineDbContext : DbContext
    {
        public CantineDbContext(DbContextOptions<CantineDbContext> options)
            : base(options) { }

        // ── Tables 
        public DbSet<Parent> Parents { get; set; }
        public DbSet<Enfant> Enfants { get; set; }
        public DbSet<Compte> Comptes { get; set; }
        public DbSet<Repas> Repas { get; set; }
        public DbSet<Commande> Commandes { get; set; }
        public DbSet<Fournisseur> Fournisseurs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Parent → Enfants (1-to-many)
            modelBuilder.Entity<Enfant>()
                .HasOne(e => e.Parent)
                .WithMany(p => p.Enfants)
                .HasForeignKey(e => e.ParentId)
                .OnDelete(DeleteBehavior.Restrict);
            // Restrict = on peut pas supprimer un Parent s'il a des Enfants

            // ── Enfant → Compte (1-to-1) 
            modelBuilder.Entity<Compte>()
                .HasOne(c => c.Enfant)
                .WithOne(e => e.Compte)
                .HasForeignKey<Compte>(c => c.EnfantId)
                .OnDelete(DeleteBehavior.Cascade);
            // Cascade = si on supprime Enfant → son Compte supprimé aussi

            // ── Enfant → Commandes (1-to-many)
            modelBuilder.Entity<Commande>()
                .HasOne(c => c.Enfant)
                .WithMany(e => e.Commandes)
                .HasForeignKey(c => c.EnfantId)
                .OnDelete(DeleteBehavior.Restrict);

            // ── Repas → Commandes (1-to-many) 
            modelBuilder.Entity<Commande>()
                .HasOne(c => c.Repas)
                .WithMany(r => r.Commandes)
                .HasForeignKey(c => c.RepasId)
                .OnDelete(DeleteBehavior.Restrict);

            // ── Fournisseur → Repas (1-to-many) 
            modelBuilder.Entity<Repas>()
                .HasOne(r => r.Fournisseur)
                .WithMany(f => f.Repas)
                .HasForeignKey(r => r.FournisseurId)
                .OnDelete(DeleteBehavior.Restrict);

            // ── Précision decimal pour SQL Server 
            modelBuilder.Entity<Commande>()
                .Property(c => c.Montant)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<Compte>()
                .Property(c => c.Solde)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<Repas>()
                .Property(r => r.Prix)
                .HasColumnType("decimal(10,2)");

            // ── Seed Data (données de test) 
            modelBuilder.Entity<Fournisseur>().HasData(
                new Fournisseur { Id = 1, Nom = "Sarl AlFarida", Adresse = "Rue Hassan II, Rabat", Telephone = "0612000001", Email = "alfarida@email.ma", Produits = "Viandes & volailles", Statut = StatutFournisseur.Actif },
                new Fournisseur { Id = 2, Nom = "Coop El Wiam", Adresse = "Av. Mohammed V, Salé", Telephone = "0612000002", Email = "elwiam@email.ma", Produits = "Légumes & fruits", Statut = StatutFournisseur.Actif }
            );

            modelBuilder.Entity<Parent>().HasData(
                new Parent { Id = 1, Nom = "Alami", Prenom = "Mohammed", CIN = "AB123456", Telephone = "0612111111", Email = "m.alami@email.ma" },
                new Parent { Id = 2, Nom = "Benali", Prenom = "Fatima", CIN = "CD789012", Telephone = "0612222222", Email = "f.benali@email.ma" }
            );

            modelBuilder.Entity<Enfant>().HasData(
                new Enfant { Id = 1, Nom = "Alami", Prenom = "Youssef", DateNaissance = new DateTime(2016, 3, 10), Classe = "CE2", ParentId = 1 },
                new Enfant { Id = 2, Nom = "Benali", Prenom = "Salma", DateNaissance = new DateTime(2015, 7, 22), Classe = "CM1", ParentId = 2 }
            );

            modelBuilder.Entity<Compte>().HasData(
                new Compte { Id = 1, Solde = 200m, DateCreation = new DateTime(2025, 9, 1), EnfantId = 1 },
                new Compte { Id = 2, Solde = 45m, DateCreation = new DateTime(2025, 9, 1), EnfantId = 2 }
            );

            modelBuilder.Entity<Repas>().HasData(
                new Repas { Id = 1, Nom = "Poulet rôti + riz", Prix = 25m, DateRepas = DateTime.Today, Statut = StatutRepas.Disponible, FournisseurId = 1 },
                new Repas { Id = 2, Nom = "Tajine légumes", Prix = 22m, DateRepas = DateTime.Today.AddDays(1), Statut = StatutRepas.Programme, FournisseurId = 2 }
            );
        }
    }
}