using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GestionCantineScolaire.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Fournisseurs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Adresse = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Telephone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Produits = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Statut = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fournisseurs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Parents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CIN = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Telephone = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Parents", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Repas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    Prix = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    DateRepas = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Statut = table.Column<int>(type: "int", nullable: false),
                    FournisseurId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Repas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Repas_Fournisseurs_FournisseurId",
                        column: x => x.FournisseurId,
                        principalTable: "Fournisseurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Enfants",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Prenom = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DateNaissance = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Classe = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Allergies = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    ParentId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Enfants", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Enfants_Parents_ParentId",
                        column: x => x.ParentId,
                        principalTable: "Parents",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Commandes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DateCommande = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Montant = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Statut = table.Column<int>(type: "int", nullable: false),
                    EnfantId = table.Column<int>(type: "int", nullable: false),
                    RepasId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Commandes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Commandes_Enfants_EnfantId",
                        column: x => x.EnfantId,
                        principalTable: "Enfants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Commandes_Repas_RepasId",
                        column: x => x.RepasId,
                        principalTable: "Repas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Comptes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Solde = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    DateCreation = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DerniereRecharge = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EnfantId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comptes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comptes_Enfants_EnfantId",
                        column: x => x.EnfantId,
                        principalTable: "Enfants",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Fournisseurs",
                columns: new[] { "Id", "Adresse", "Email", "Nom", "Produits", "Statut", "Telephone" },
                values: new object[,]
                {
                    { 1, "Rue Hassan II, Rabat", "alfarida@email.ma", "Sarl AlFarida", "Viandes & volailles", 0, "0612000001" },
                    { 2, "Av. Mohammed V, Salé", "elwiam@email.ma", "Coop El Wiam", "Légumes & fruits", 0, "0612000002" }
                });

            migrationBuilder.InsertData(
                table: "Parents",
                columns: new[] { "Id", "CIN", "Email", "Nom", "Prenom", "Telephone" },
                values: new object[,]
                {
                    { 1, "AB123456", "m.alami@email.ma", "Alami", "Mohammed", "0612111111" },
                    { 2, "CD789012", "f.benali@email.ma", "Benali", "Fatima", "0612222222" }
                });

            migrationBuilder.InsertData(
                table: "Enfants",
                columns: new[] { "Id", "Allergies", "Classe", "DateNaissance", "Nom", "ParentId", "Prenom" },
                values: new object[,]
                {
                    { 1, null, "CE2", new DateTime(2016, 3, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Alami", 1, "Youssef" },
                    { 2, null, "CM1", new DateTime(2015, 7, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Benali", 2, "Salma" }
                });

            migrationBuilder.InsertData(
                table: "Repas",
                columns: new[] { "Id", "DateRepas", "Description", "FournisseurId", "Nom", "Prix", "Statut" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 5, 19, 0, 0, 0, 0, DateTimeKind.Local), null, 1, "Poulet rôti + riz", 25m, 0 },
                    { 2, new DateTime(2026, 5, 20, 0, 0, 0, 0, DateTimeKind.Local), null, 2, "Tajine légumes", 22m, 2 }
                });

            migrationBuilder.InsertData(
                table: "Comptes",
                columns: new[] { "Id", "DateCreation", "DerniereRecharge", "EnfantId", "Solde" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1, 200m },
                    { 2, new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 2, 45m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Commandes_EnfantId",
                table: "Commandes",
                column: "EnfantId");

            migrationBuilder.CreateIndex(
                name: "IX_Commandes_RepasId",
                table: "Commandes",
                column: "RepasId");

            migrationBuilder.CreateIndex(
                name: "IX_Comptes_EnfantId",
                table: "Comptes",
                column: "EnfantId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Enfants_ParentId",
                table: "Enfants",
                column: "ParentId");

            migrationBuilder.CreateIndex(
                name: "IX_Repas_FournisseurId",
                table: "Repas",
                column: "FournisseurId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Commandes");

            migrationBuilder.DropTable(
                name: "Comptes");

            migrationBuilder.DropTable(
                name: "Repas");

            migrationBuilder.DropTable(
                name: "Enfants");

            migrationBuilder.DropTable(
                name: "Fournisseurs");

            migrationBuilder.DropTable(
                name: "Parents");
        }
    }
}
