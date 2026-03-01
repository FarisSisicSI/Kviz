using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KvizWebAplikacija.Migrations
{
    /// <inheritdoc />
    public partial class OsmaMigracija : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "SlikaPitanja",
                table: "Pitanja",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "SlikaPitanja",
                table: "Pitanja");
        }
    }
}
