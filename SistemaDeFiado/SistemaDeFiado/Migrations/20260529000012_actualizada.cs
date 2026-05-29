using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SistemaDeFiado.Migrations
{
    /// <inheritdoc />
    public partial class actualizada : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DetalleVenta_Productos_ProductoId_Producto",
                table: "DetalleVenta");

            migrationBuilder.DropForeignKey(
                name: "FK_DetalleVenta_Ventas_VentaId_Venta",
                table: "DetalleVenta");

            migrationBuilder.DropForeignKey(
                name: "FK_Pagos_Ventas_VentaId_Venta",
                table: "Pagos");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Clientes_ClienteId",
                table: "Ventas");

            migrationBuilder.DropIndex(
                name: "IX_Pagos_VentaId_Venta",
                table: "Pagos");

            migrationBuilder.DropIndex(
                name: "IX_DetalleVenta_ProductoId_Producto",
                table: "DetalleVenta");

            migrationBuilder.DropIndex(
                name: "IX_DetalleVenta_VentaId_Venta",
                table: "DetalleVenta");

            migrationBuilder.DropColumn(
                name: "Id_Cliente",
                table: "Ventas");

            migrationBuilder.DropColumn(
                name: "VentaId_Venta",
                table: "Pagos");

            migrationBuilder.DropColumn(
                name: "ProductoId_Producto",
                table: "DetalleVenta");

            migrationBuilder.DropColumn(
                name: "VentaId_Venta",
                table: "DetalleVenta");

            migrationBuilder.RenameColumn(
                name: "Id_Venta",
                table: "Pagos",
                newName: "VentaId");

            migrationBuilder.RenameColumn(
                name: "Id_Venta",
                table: "DetalleVenta",
                newName: "VentaId");

            migrationBuilder.RenameColumn(
                name: "Id_Producto",
                table: "DetalleVenta",
                newName: "ProductoId");

            migrationBuilder.AlterColumn<int>(
                name: "ClienteId",
                table: "Ventas",
                type: "int",
                nullable: false,
                defaultValue: 0,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_VentaId",
                table: "Pagos",
                column: "VentaId");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleVenta_ProductoId",
                table: "DetalleVenta",
                column: "ProductoId");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleVenta_VentaId",
                table: "DetalleVenta",
                column: "VentaId");

            migrationBuilder.AddForeignKey(
                name: "FK_DetalleVenta_Productos_ProductoId",
                table: "DetalleVenta",
                column: "ProductoId",
                principalTable: "Productos",
                principalColumn: "Id_Producto",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_DetalleVenta_Ventas_VentaId",
                table: "DetalleVenta",
                column: "VentaId",
                principalTable: "Ventas",
                principalColumn: "Id_Venta",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Pagos_Ventas_VentaId",
                table: "Pagos",
                column: "VentaId",
                principalTable: "Ventas",
                principalColumn: "Id_Venta",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Clientes_ClienteId",
                table: "Ventas",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DetalleVenta_Productos_ProductoId",
                table: "DetalleVenta");

            migrationBuilder.DropForeignKey(
                name: "FK_DetalleVenta_Ventas_VentaId",
                table: "DetalleVenta");

            migrationBuilder.DropForeignKey(
                name: "FK_Pagos_Ventas_VentaId",
                table: "Pagos");

            migrationBuilder.DropForeignKey(
                name: "FK_Ventas_Clientes_ClienteId",
                table: "Ventas");

            migrationBuilder.DropIndex(
                name: "IX_Pagos_VentaId",
                table: "Pagos");

            migrationBuilder.DropIndex(
                name: "IX_DetalleVenta_ProductoId",
                table: "DetalleVenta");

            migrationBuilder.DropIndex(
                name: "IX_DetalleVenta_VentaId",
                table: "DetalleVenta");

            migrationBuilder.RenameColumn(
                name: "VentaId",
                table: "Pagos",
                newName: "Id_Venta");

            migrationBuilder.RenameColumn(
                name: "VentaId",
                table: "DetalleVenta",
                newName: "Id_Venta");

            migrationBuilder.RenameColumn(
                name: "ProductoId",
                table: "DetalleVenta",
                newName: "Id_Producto");

            migrationBuilder.AlterColumn<int>(
                name: "ClienteId",
                table: "Ventas",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AddColumn<int>(
                name: "Id_Cliente",
                table: "Ventas",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "VentaId_Venta",
                table: "Pagos",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ProductoId_Producto",
                table: "DetalleVenta",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "VentaId_Venta",
                table: "DetalleVenta",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pagos_VentaId_Venta",
                table: "Pagos",
                column: "VentaId_Venta");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleVenta_ProductoId_Producto",
                table: "DetalleVenta",
                column: "ProductoId_Producto");

            migrationBuilder.CreateIndex(
                name: "IX_DetalleVenta_VentaId_Venta",
                table: "DetalleVenta",
                column: "VentaId_Venta");

            migrationBuilder.AddForeignKey(
                name: "FK_DetalleVenta_Productos_ProductoId_Producto",
                table: "DetalleVenta",
                column: "ProductoId_Producto",
                principalTable: "Productos",
                principalColumn: "Id_Producto");

            migrationBuilder.AddForeignKey(
                name: "FK_DetalleVenta_Ventas_VentaId_Venta",
                table: "DetalleVenta",
                column: "VentaId_Venta",
                principalTable: "Ventas",
                principalColumn: "Id_Venta");

            migrationBuilder.AddForeignKey(
                name: "FK_Pagos_Ventas_VentaId_Venta",
                table: "Pagos",
                column: "VentaId_Venta",
                principalTable: "Ventas",
                principalColumn: "Id_Venta");

            migrationBuilder.AddForeignKey(
                name: "FK_Ventas_Clientes_ClienteId",
                table: "Ventas",
                column: "ClienteId",
                principalTable: "Clientes",
                principalColumn: "Id");
        }
    }
}
