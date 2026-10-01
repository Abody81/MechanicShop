using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20260908134242_UseSnakeCaseNamingConvention2 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameTable(
            name: "Vehicles",
            newName: "vehicles");

        migrationBuilder.RenameTable(
            name: "Customers",
            newName: "customers");

        migrationBuilder.RenameColumn(
            name: "Year",
            table: "vehicles",
            newName: "year");

        migrationBuilder.RenameColumn(
            name: "Model",
            table: "vehicles",
            newName: "model");

        migrationBuilder.RenameColumn(
            name: "Make",
            table: "vehicles",
            newName: "make");

        migrationBuilder.RenameColumn(
            name: "LicensePlate",
            table: "vehicles",
            newName: "license_plate");

        migrationBuilder.RenameColumn(
            name: "Phone",
            table: "customers",
            newName: "phone");

        migrationBuilder.RenameColumn(
            name: "Email",
            table: "customers",
            newName: "email");

        migrationBuilder.RenameColumn(
            name: "LastName",
            table: "customers",
            newName: "last_name");

        migrationBuilder.RenameColumn(
            name: "FirstName",
            table: "customers",
            newName: "first_name");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameTable(
            name: "vehicles",
            newName: "Vehicles");

        migrationBuilder.RenameTable(
            name: "customers",
            newName: "Customers");

        migrationBuilder.RenameColumn(
            name: "year",
            table: "Vehicles",
            newName: "Year");

        migrationBuilder.RenameColumn(
            name: "model",
            table: "Vehicles",
            newName: "Model");

        migrationBuilder.RenameColumn(
            name: "make",
            table: "Vehicles",
            newName: "Make");

        migrationBuilder.RenameColumn(
            name: "license_plate",
            table: "Vehicles",
            newName: "LicensePlate");

        migrationBuilder.RenameColumn(
            name: "phone",
            table: "Customers",
            newName: "Phone");

        migrationBuilder.RenameColumn(
            name: "email",
            table: "Customers",
            newName: "Email");

        migrationBuilder.RenameColumn(
            name: "last_name",
            table: "Customers",
            newName: "LastName");

        migrationBuilder.RenameColumn(
            name: "first_name",
            table: "Customers",
            newName: "FirstName");
    }
}
