using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace _231103014_Bugra_Berkay_Seneloglu.Migrations
{
    /// <inheritdoc />
    public partial class AddPrimaryKeyToMyModel : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "anasayfa",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Anasayfabaslik = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Anasayfaresim = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Anasayfaicerik = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    anasayfafooter = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_anasayfa", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "footer",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    footeralt = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    footerust = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_footer", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "grupsirketleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    grupsirketlerianabaslik = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    grupsirketleribaslik = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    grupsirketleriacıklama = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_grupsirketleri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "header",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    anasayfa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ziyaretcidefteri = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ozgecmis = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    otobiyografi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    grupsirketleri = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_header", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "otobiyografi",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    otobiyografibaslik = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    otobiyografiicerik = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_otobiyografi", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ozgecmis",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ozgecmisbaslik = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ozgecmiscocuklari = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ozgecmistarih = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ozgecmisicerik = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ozgecmis", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ozgecmiskitap",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ozgecmisbaslik = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ozgecmiskatiptarihi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ozgecmiskitapismi = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ozgecmiskitap", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ziyaretci",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false),
                    ziyaretcibaslik = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ziyaretciadsoyad = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ziyaretcimail = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ziyaretcisehir = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ziyaretcimesaj = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    zi = table.Column<string>(type: "nchar(10)", fixedLength: true, maxLength: 10, nullable: true)
                },
                constraints: table =>
                {
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "anasayfa");

            migrationBuilder.DropTable(
                name: "footer");

            migrationBuilder.DropTable(
                name: "grupsirketleri");

            migrationBuilder.DropTable(
                name: "header");

            migrationBuilder.DropTable(
                name: "otobiyografi");

            migrationBuilder.DropTable(
                name: "ozgecmis");

            migrationBuilder.DropTable(
                name: "ozgecmiskitap");

            migrationBuilder.DropTable(
                name: "ziyaretci");
        }
    }
}
