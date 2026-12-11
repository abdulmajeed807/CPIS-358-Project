using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CarePulseASP.Migrations;

/// <inheritdoc />
public partial class _20261211220314_InitialCreate : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Appointments",
            columns: table => new
            {
                Id = table.Column<int>(type: "INTEGER", nullable: false)
                    .Annotation("Sqlite:Autoincrement", true),
                PatientName = table.Column<string>(type: "TEXT", nullable: false),
                DoctorName = table.Column<string>(type: "TEXT", nullable: false),
                Department = table.Column<string>(type: "TEXT", nullable: false),
                VisitDate = table.Column<string>(type: "TEXT", nullable: false),
                Status = table.Column<string>(type: "TEXT", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Appointments", x => x.Id);
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Appointments");
    }
}
