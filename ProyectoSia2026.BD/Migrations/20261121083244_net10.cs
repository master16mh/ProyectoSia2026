using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProyectoSia2026.BD.Migrations
{
    /// <inheritdoc />
    public partial class net10 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "CargoEmpleado",
                table: "EmpleadoPropio",
                newName: "Email");

            migrationBuilder.AddColumn<int>(
                name: "CargoId",
                table: "EmpleadoPropio",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "CargoId",
                table: "ContactoEmpresas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "Cargos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cargos", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EmpleadoPropio_CargoId",
                table: "EmpleadoPropio",
                column: "CargoId");

            migrationBuilder.CreateIndex(
                name: "IX_ContactoEmpresas_CargoId",
                table: "ContactoEmpresas",
                column: "CargoId");

            migrationBuilder.AddForeignKey(
                name: "FK_ContactoEmpresas_Cargos_CargoId",
                table: "ContactoEmpresas",
                column: "CargoId",
                principalTable: "Cargos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_EmpleadoPropio_Cargos_CargoId",
                table: "EmpleadoPropio",
                column: "CargoId",
                principalTable: "Cargos",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_ContactoEmpresas_Cargos_CargoId",
                table: "ContactoEmpresas");

            migrationBuilder.DropForeignKey(
                name: "FK_EmpleadoPropio_Cargos_CargoId",
                table: "EmpleadoPropio");

            migrationBuilder.DropTable(
                name: "Cargos");

            migrationBuilder.DropIndex(
                name: "IX_EmpleadoPropio_CargoId",
                table: "EmpleadoPropio");

            migrationBuilder.DropIndex(
                name: "IX_ContactoEmpresas_CargoId",
                table: "ContactoEmpresas");

            migrationBuilder.DropColumn(
                name: "CargoId",
                table: "EmpleadoPropio");

            migrationBuilder.DropColumn(
                name: "CargoId",
                table: "ContactoEmpresas");

            migrationBuilder.RenameColumn(
                name: "Email",
                table: "EmpleadoPropio",
                newName: "CargoEmpleado");
        }
    }
}
