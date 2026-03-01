using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KvizWebAplikacija.Migrations
{
    /// <inheritdoc />
    public partial class SestaMigracija : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KvizPitanja");

            migrationBuilder.CreateTable(
                name: "KvizKorisnik",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdKviz = table.Column<int>(type: "int", nullable: false),
                    IdKorisnika = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KvizKorisnik", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KvizKorisnik");

            migrationBuilder.CreateTable(
                name: "KvizPitanja",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdKviz = table.Column<int>(type: "int", nullable: false),
                    IdPitanja = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KvizPitanja", x => x.Id);
                });
        }
    }
}
