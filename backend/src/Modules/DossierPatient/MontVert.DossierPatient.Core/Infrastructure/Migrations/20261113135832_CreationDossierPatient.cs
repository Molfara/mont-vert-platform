using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MontVert.DossierPatient.Core.Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20261113135832_CreationDossierPatient : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "dossier_patient");

        migrationBuilder.CreateTable(
            name: "patients",
            schema: "dossier_patient",
            columns: table => new
            {
                id_patient = table.Column<Guid>(type: "uuid", nullable: false),
                nom = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                prenom = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                date_naissance = table.Column<DateOnly>(type: "date", nullable: false),
                cree_le = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_patients", x => x.id_patient);
            });

        migrationBuilder.CreateTable(
            name: "allergies",
            schema: "dossier_patient",
            columns: table => new
            {
                id_allergie = table.Column<Guid>(type: "uuid", nullable: false),
                id_patient = table.Column<Guid>(type: "uuid", nullable: false),
                libelle = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                libelle_normalise = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                criticite = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                declaree_le = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_allergies", x => x.id_allergie);
                table.CheckConstraint("ck_allergies_criticite", "criticite IN ('Faible', 'Elevee', 'Vitale')");
                table.ForeignKey(
                    name: "FK_allergies_patients_id_patient",
                    column: x => x.id_patient,
                    principalSchema: "dossier_patient",
                    principalTable: "patients",
                    principalColumn: "id_patient",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_allergies_id_patient_libelle_normalise",
            schema: "dossier_patient",
            table: "allergies",
            columns: new[] { "id_patient", "libelle_normalise" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_patients_nom_prenom",
            schema: "dossier_patient",
            table: "patients",
            columns: new[] { "nom", "prenom" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "allergies",
            schema: "dossier_patient");

        migrationBuilder.DropTable(
            name: "patients",
            schema: "dossier_patient");
    }
}
