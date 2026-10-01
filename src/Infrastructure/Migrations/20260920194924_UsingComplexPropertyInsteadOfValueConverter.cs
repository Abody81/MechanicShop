using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations;

/// <inheritdoc />
public partial class _20260920194924_UsingComplexPropertyInsteadOfValueConverter : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.RenameColumn(
            name: "phone",
            table: "customers",
            newName: "phone_number");

        migrationBuilder.CreateIndex(
            name: "ix_customers_email",
            table: "customers",
            column: "email",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "ix_customers_phone_number",
            table: "customers",
            column: "phone_number",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "ix_customers_email",
            table: "customers");

        migrationBuilder.DropIndex(
            name: "ix_customers_phone_number",
            table: "customers");

        migrationBuilder.RenameColumn(
            name: "phone_number",
            table: "customers",
            newName: "phone");
    }
}
