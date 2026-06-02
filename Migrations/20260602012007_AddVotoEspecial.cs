using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UrnaEletronicaFatec.Migrations
{
    /// <inheritdoc />
    public partial class AddVotoEspecial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "VotosEspeciais",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Cargo = table.Column<int>(type: "INTEGER", nullable: false),
                    Brancos = table.Column<int>(type: "INTEGER", nullable: false),
                    Nulos = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VotosEspeciais", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "VotosEspeciais");
        }
    }
}
