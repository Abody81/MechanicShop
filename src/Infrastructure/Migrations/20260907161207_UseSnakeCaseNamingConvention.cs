using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20260907161207_UseSnakeCaseNamingConvention : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Vehicles_Customers_CustomerId",
            table: "Vehicles");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Vehicles",
            table: "Vehicles");

        migrationBuilder.DropPrimaryKey(
            name: "PK_Customers",
            table: "Customers");

        migrationBuilder.RenameColumn(
            name: "Id",
            table: "Vehicles",
            newName: "id");

        migrationBuilder.RenameColumn(
            name: "CustomerId",
            table: "Vehicles",
            newName: "customer_id");

        migrationBuilder.RenameIndex(
            name: "IX_Vehicles_LicensePlate",
            table: "Vehicles",
            newName: "ix_vehicles_license_plate");

        migrationBuilder.RenameIndex(
            name: "IX_Vehicles_CustomerId",
            table: "Vehicles",
            newName: "ix_vehicles_customer_id");

        migrationBuilder.RenameColumn(
            name: "Id",
            table: "Customers",
            newName: "id");

        migrationBuilder.RenameIndex(
            name: "IX_Customers_FirstName_LastName",
            table: "Customers",
            newName: "ix_customers_first_name_last_name");

        migrationBuilder.AddPrimaryKey(
            name: "pk_vehicles",
            table: "Vehicles",
            column: "id");

        migrationBuilder.AddPrimaryKey(
            name: "pk_customers",
            table: "Customers",
            column: "id");

        migrationBuilder.AddForeignKey(
            name: "fk_vehicles_customers_customer_id",
            table: "Vehicles",
            column: "customer_id",
            principalTable: "Customers",
            principalColumn: "id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "fk_vehicles_customers_customer_id",
            table: "Vehicles");

        migrationBuilder.DropPrimaryKey(
            name: "pk_vehicles",
            table: "Vehicles");

        migrationBuilder.DropPrimaryKey(
            name: "pk_customers",
            table: "Customers");

        migrationBuilder.RenameColumn(
            name: "id",
            table: "Vehicles",
            newName: "Id");

        migrationBuilder.RenameColumn(
            name: "customer_id",
            table: "Vehicles",
            newName: "CustomerId");

        migrationBuilder.RenameIndex(
            name: "ix_vehicles_license_plate",
            table: "Vehicles",
            newName: "IX_Vehicles_LicensePlate");

        migrationBuilder.RenameIndex(
            name: "ix_vehicles_customer_id",
            table: "Vehicles",
            newName: "IX_Vehicles_CustomerId");

        migrationBuilder.RenameColumn(
            name: "id",
            table: "Customers",
            newName: "Id");

        migrationBuilder.RenameIndex(
            name: "ix_customers_first_name_last_name",
            table: "Customers",
            newName: "IX_Customers_FirstName_LastName");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Vehicles",
            table: "Vehicles",
            column: "Id");

        migrationBuilder.AddPrimaryKey(
            name: "PK_Customers",
            table: "Customers",
            column: "Id");

        migrationBuilder.AddForeignKey(
            name: "FK_Vehicles_Customers_CustomerId",
            table: "Vehicles",
            column: "CustomerId",
            principalTable: "Customers",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }
}
