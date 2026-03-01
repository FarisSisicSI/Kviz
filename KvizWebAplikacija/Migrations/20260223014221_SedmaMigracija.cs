using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KvizWebAplikacija.Migrations
{
    /// <inheritdoc />
    public partial class SedmaMigracija : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "IdKategorije",
                table: "KvizKorisnik",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IdKategorije",
                table: "KvizKorisnik");
        }
    }
}
