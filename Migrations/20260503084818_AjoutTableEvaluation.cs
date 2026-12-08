using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Recrutement.Migrations
{
    /// <inheritdoc />
    public partial class AjoutTableEvaluation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Evaluations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CandidatId = table.Column<int>(type: "int", nullable: false),
                    RecruteurId = table.Column<int>(type: "int", nullable: false),
                    CandidatureId = table.Column<int>(type: "int", nullable: false),
                    Note = table.Column<int>(type: "int", nullable: false, defaultValue: 1),
                    Commentaire = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateEvaluation = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Evaluations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Evaluations_Candidats_CandidatId",
                        column: x => x.CandidatId,
                        principalTable: "Candidats",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Evaluations_Candidatures_CandidatureId",
                        column: x => x.CandidatureId,
                        principalTable: "Candidatures",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Evaluations_Recruteurs_RecruteurId",
                        column: x => x.RecruteurId,
                        principalTable: "Recruteurs",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Evaluations_CandidatId",
                table: "Evaluations",
                column: "CandidatId");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluations_CandidatureId",
                table: "Evaluations",
                column: "CandidatureId");

            migrationBuilder.CreateIndex(
                name: "IX_Evaluations_RecruteurId",
                table: "Evaluations",
                column: "RecruteurId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Evaluations");
        }
    }
}
