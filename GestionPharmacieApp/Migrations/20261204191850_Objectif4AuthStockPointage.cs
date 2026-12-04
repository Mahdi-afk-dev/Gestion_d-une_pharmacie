using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionPharmacieApp.Migrations
{
    /// <inheritdoc />
    public partial class Objectif4AuthStockPointage : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<bool>(
                name: "AccesStock",
                table: "Personnes",
                type: "INTEGER",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Login",
                table: "Personnes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "MotDePasse",
                table: "Personnes",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "QuantiteStock",
                table: "Medicaments",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "CommandesFournisseurs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    FournisseurId = table.Column<int>(type: "INTEGER", nullable: false),
                    MedicamentCode = table.Column<string>(type: "TEXT", nullable: false),
                    QuantiteCommandee = table.Column<int>(type: "INTEGER", nullable: false),
                    DateCommande = table.Column<DateTime>(type: "TEXT", nullable: false),
                    DateReception = table.Column<DateTime>(type: "TEXT", nullable: true),
                    Statut = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CommandesFournisseurs", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CommandesFournisseurs_Fournisseurs_FournisseurId",
                        column: x => x.FournisseurId,
                        principalTable: "Fournisseurs",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_CommandesFournisseurs_Medicaments_MedicamentCode",
                        column: x => x.MedicamentCode,
                        principalTable: "Medicaments",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "MouvementsStock",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    MedicamentCode = table.Column<string>(type: "TEXT", nullable: false),
                    TypeMouvement = table.Column<string>(type: "TEXT", nullable: false),
                    Quantite = table.Column<int>(type: "INTEGER", nullable: false),
                    DateMouvement = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Motif = table.Column<string>(type: "TEXT", nullable: false),
                    Responsable = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_MouvementsStock", x => x.Id);
                    table.ForeignKey(
                        name: "FK_MouvementsStock_Medicaments_MedicamentCode",
                        column: x => x.MedicamentCode,
                        principalTable: "Medicaments",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pointages",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    PharmacienId = table.Column<int>(type: "INTEGER", nullable: false),
                    DateJour = table.Column<DateTime>(type: "TEXT", nullable: false),
                    HeureArrivee = table.Column<DateTime>(type: "TEXT", nullable: false),
                    HeureSortie = table.Column<DateTime>(type: "TEXT", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pointages", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Pointages_Personnes_PharmacienId",
                        column: x => x.PharmacienId,
                        principalTable: "Personnes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CommandesFournisseurs_FournisseurId",
                table: "CommandesFournisseurs",
                column: "FournisseurId");

            migrationBuilder.CreateIndex(
                name: "IX_CommandesFournisseurs_MedicamentCode",
                table: "CommandesFournisseurs",
                column: "MedicamentCode");

            migrationBuilder.CreateIndex(
                name: "IX_MouvementsStock_MedicamentCode",
                table: "MouvementsStock",
                column: "MedicamentCode");

            migrationBuilder.CreateIndex(
                name: "IX_Pointages_PharmacienId",
                table: "Pointages",
                column: "PharmacienId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CommandesFournisseurs");

            migrationBuilder.DropTable(
                name: "MouvementsStock");

            migrationBuilder.DropTable(
                name: "Pointages");

            migrationBuilder.DropColumn(
                name: "AccesStock",
                table: "Personnes");

            migrationBuilder.DropColumn(
                name: "Login",
                table: "Personnes");

            migrationBuilder.DropColumn(
                name: "MotDePasse",
                table: "Personnes");

            migrationBuilder.DropColumn(
                name: "QuantiteStock",
                table: "Medicaments");
        }
    }
}
