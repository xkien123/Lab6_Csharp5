using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Lab6.Migrations.ReservationContextBai2Migrations
{
    /// <inheritdoc />
    public partial class AddReservationBai2 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ReservationsBai2",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    StartLocation = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    EndLocation = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ReservationsBai2", x => x.Id);
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ReservationsBai2");
        }
    }
}
