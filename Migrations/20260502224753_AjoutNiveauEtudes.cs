using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Recrutement.Migrations
{
    /// <inheritdoc />
    public partial class AjoutNiveauEtudes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "NiveauEtudes",
                table: "Candidats",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "NiveauEtudes",
                table: "Candidats");
        }
    }
}
