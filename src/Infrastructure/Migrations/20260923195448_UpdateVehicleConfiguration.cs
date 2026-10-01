using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20260923195448_UpdateVehicleConfiguration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "ix_vehicles_license_plate",
            table: "vehicles");

        migrationBuilder.CreateIndex(
            name: "ix_vehicles_license_plate",
            table: "vehicles",
            column: "license_plate");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "ix_vehicles_license_plate",
            table: "vehicles");

        migrationBuilder.CreateIndex(
            name: "ix_vehicles_license_plate",
            table: "vehicles",
            column: "license_plate",
            unique: true);
    }
}
