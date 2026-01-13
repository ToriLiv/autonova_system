using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AutoNova_System.Migrations
{
    /// <inheritdoc />
    public partial class MakeIdFinanciamientoNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CLIENTE",
                columns: table => new
                {
                    Id_Cliente = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre_Cliente = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Apellido_Cliente = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Corre_Cliente = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Telefono_Cliente = table.Column<string>(type: "varchar(20)", unicode: false, maxLength: 20, nullable: false),
                    Direccion_Cliente = table.Column<string>(type: "varchar(200)", unicode: false, maxLength: 200, nullable: false),
                    Dui_Cliente = table.Column<string>(type: "varchar(10)", unicode: false, maxLength: 10, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Id_Cliente", x => x.Id_Cliente);
                });

            migrationBuilder.CreateTable(
                name: "FINANCIAMIENTO",
                columns: table => new
                {
                    Id_Financiamiento = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Monto_Financiamiento = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Prima = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Saldo_Financiado = table.Column<decimal>(type: "decimal(10,2)", nullable: true),
                    Tasa_Interes_Anual = table.Column<decimal>(type: "decimal(5,2)", nullable: true),
                    Plazo_Meses = table.Column<int>(type: "int", nullable: true),
                    Cuota_Mensual = table.Column<decimal>(type: "decimal(10,2)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Id_Financiamiento", x => x.Id_Financiamiento);
                });

            migrationBuilder.CreateTable(
                name: "MARCA",
                columns: table => new
                {
                    Id_Marca = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre_Marca = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Estado_Marca = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Id_Marca", x => x.Id_Marca);
                });

            migrationBuilder.CreateTable(
                name: "METODO_PAGO",
                columns: table => new
                {
                    Id_Metodo_Pago = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre_Metodo_Pago = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Id_Metodo_Pago", x => x.Id_Metodo_Pago);
                });

            migrationBuilder.CreateTable(
                name: "MODELO",
                columns: table => new
                {
                    Id_Modelo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre_Modelo = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Estado_Modelo = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Id_Modelo", x => x.Id_Modelo);
                });

            migrationBuilder.CreateTable(
                name: "PROVEEDOR",
                columns: table => new
                {
                    Id_Proveedor = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre_Proveedor = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Estado_Proveedor = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Id_Proveedor", x => x.Id_Proveedor);
                });

            migrationBuilder.CreateTable(
                name: "ROL",
                columns: table => new
                {
                    Id_Rol = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre_Rol = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Estado_Rol = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Id_Rol", x => x.Id_Rol);
                });

            migrationBuilder.CreateTable(
                name: "TIPO",
                columns: table => new
                {
                    Id_Tipo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre_Tipo = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Id_Tipo", x => x.Id_Tipo);
                });

            migrationBuilder.CreateTable(
                name: "TRANSMISION",
                columns: table => new
                {
                    Id_Transmision = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre_Transmision = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Id_Transmision", x => x.Id_Transmision);
                });

            migrationBuilder.CreateTable(
                name: "USUARIO",
                columns: table => new
                {
                    Id_Usuario = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre_Usuario = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Passwords = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Estado_Usuario = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Id_Usuario", x => x.Id_Usuario);
                });

            migrationBuilder.CreateTable(
                name: "VEHICULO",
                columns: table => new
                {
                    Id_Vehiculo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Color = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Precio = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Year = table.Column<int>(type: "int", nullable: false),
                    Id_Proveedor = table.Column<int>(type: "int", nullable: false),
                    Id_Marca = table.Column<int>(type: "int", nullable: false),
                    Id_Tipo = table.Column<int>(type: "int", nullable: false),
                    Id_Modelo = table.Column<int>(type: "int", nullable: false),
                    VIN = table.Column<string>(type: "varchar(17)", unicode: false, maxLength: 17, nullable: false),
                    Id_Transmision = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false, defaultValue: "En Stock")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Id_Vehiculo", x => x.Id_Vehiculo);
                    table.ForeignKey(
                        name: "FK_Vehiculo_Marca",
                        column: x => x.Id_Marca,
                        principalTable: "MARCA",
                        principalColumn: "Id_Marca");
                    table.ForeignKey(
                        name: "FK_Vehiculo_Modelo",
                        column: x => x.Id_Modelo,
                        principalTable: "MODELO",
                        principalColumn: "Id_Modelo");
                    table.ForeignKey(
                        name: "FK_Vehiculo_Proveedor",
                        column: x => x.Id_Proveedor,
                        principalTable: "PROVEEDOR",
                        principalColumn: "Id_Proveedor");
                    table.ForeignKey(
                        name: "FK_Vehiculo_Tipo",
                        column: x => x.Id_Tipo,
                        principalTable: "TIPO",
                        principalColumn: "Id_Tipo");
                    table.ForeignKey(
                        name: "FK_Vehiculo_Transmision",
                        column: x => x.Id_Transmision,
                        principalTable: "TRANSMISION",
                        principalColumn: "Id_Transmision");
                });

            migrationBuilder.CreateTable(
                name: "FACTURA",
                columns: table => new
                {
                    Id_Factura = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Fecha_Factura = table.Column<DateOnly>(type: "date", nullable: false),
                    Monto_Total = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Id_Cliente = table.Column<int>(type: "int", nullable: false),
                    Id_Usuario = table.Column<int>(type: "int", nullable: false),
                    Id_Metodo_Pago = table.Column<int>(type: "int", nullable: false),
                    Id_Financiamiento = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Id_Factura", x => x.Id_Factura);
                    table.ForeignKey(
                        name: "FK_Factura_Cliente",
                        column: x => x.Id_Cliente,
                        principalTable: "CLIENTE",
                        principalColumn: "Id_Cliente");
                    table.ForeignKey(
                        name: "FK_Factura_Financiamiento",
                        column: x => x.Id_Financiamiento,
                        principalTable: "FINANCIAMIENTO",
                        principalColumn: "Id_Financiamiento");
                    table.ForeignKey(
                        name: "FK_Factura_Usuario",
                        column: x => x.Id_Usuario,
                        principalTable: "USUARIO",
                        principalColumn: "Id_Usuario");
                    table.ForeignKey(
                        name: "FK_Id_Metodo_Pago",
                        column: x => x.Id_Metodo_Pago,
                        principalTable: "METODO_PAGO",
                        principalColumn: "Id_Metodo_Pago");
                });

            migrationBuilder.CreateTable(
                name: "ROL_USUARIO",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Id_Usuario = table.Column<int>(type: "int", nullable: false),
                    Id_Rol = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__ROL_USUA__3214EC073C6BC726", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RolUsuario_Rol",
                        column: x => x.Id_Rol,
                        principalTable: "ROL",
                        principalColumn: "Id_Rol");
                    table.ForeignKey(
                        name: "FK_RolUsuario_Usuario",
                        column: x => x.Id_Usuario,
                        principalTable: "USUARIO",
                        principalColumn: "Id_Usuario");
                });

            migrationBuilder.CreateTable(
                name: "DETALLE_FACTURA",
                columns: table => new
                {
                    Id_Detalle_Factura = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Cantidad_Factura = table.Column<int>(type: "int", nullable: false),
                    Id_Factura = table.Column<int>(type: "int", nullable: false),
                    Id_Vehiculo = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Id_Detalle_Factura", x => x.Id_Detalle_Factura);
                    table.ForeignKey(
                        name: "FK_DetalleFactura_Factura",
                        column: x => x.Id_Factura,
                        principalTable: "FACTURA",
                        principalColumn: "Id_Factura");
                    table.ForeignKey(
                        name: "FK_DetalleFactura_Vehiculo",
                        column: x => x.Id_Vehiculo,
                        principalTable: "VEHICULO",
                        principalColumn: "Id_Vehiculo");
                });

            migrationBuilder.CreateTable(
                name: "REPORTE",
                columns: table => new
                {
                    Id_Reporte = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Total_Venta = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Id_Factura = table.Column<int>(type: "int", nullable: false),
                    Fecha_Reporte = table.Column<DateOnly>(type: "date", nullable: false),
                    Usuario_Reporte = table.Column<string>(type: "varchar(100)", unicode: false, maxLength: 100, nullable: false),
                    Metodo_Pago_Reporte = table.Column<string>(type: "varchar(50)", unicode: false, maxLength: 50, nullable: false),
                    Vehiculo_Reporte = table.Column<string>(type: "varchar(150)", unicode: false, maxLength: 150, nullable: false),
                    Precio_Reporte = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Vin_Reporte = table.Column<string>(type: "varchar(17)", unicode: false, maxLength: 17, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Id_Reporte", x => x.Id_Reporte);
                    table.ForeignKey(
                        name: "FK_Reporte_Factura",
                        column: x => x.Id_Factura,
                        principalTable: "FACTURA",
                        principalColumn: "Id_Factura");
                });

            migrationBuilder.CreateIndex(
                name: "IX_DETALLE_FACTURA_Id_Factura",
                table: "DETALLE_FACTURA",
                column: "Id_Factura");

            migrationBuilder.CreateIndex(
                name: "IX_DETALLE_FACTURA_Id_Vehiculo",
                table: "DETALLE_FACTURA",
                column: "Id_Vehiculo");

            migrationBuilder.CreateIndex(
                name: "IX_FACTURA_Id_Cliente",
                table: "FACTURA",
                column: "Id_Cliente");

            migrationBuilder.CreateIndex(
                name: "IX_FACTURA_Id_Financiamiento",
                table: "FACTURA",
                column: "Id_Financiamiento");

            migrationBuilder.CreateIndex(
                name: "IX_FACTURA_Id_Metodo_Pago",
                table: "FACTURA",
                column: "Id_Metodo_Pago");

            migrationBuilder.CreateIndex(
                name: "IX_FACTURA_Id_Usuario",
                table: "FACTURA",
                column: "Id_Usuario");

            migrationBuilder.CreateIndex(
                name: "IX_REPORTE_Id_Factura",
                table: "REPORTE",
                column: "Id_Factura");

            migrationBuilder.CreateIndex(
                name: "IX_ROL_USUARIO_Id_Rol",
                table: "ROL_USUARIO",
                column: "Id_Rol");

            migrationBuilder.CreateIndex(
                name: "IX_ROL_USUARIO_Id_Usuario",
                table: "ROL_USUARIO",
                column: "Id_Usuario");

            migrationBuilder.CreateIndex(
                name: "IX_VEHICULO_Id_Marca",
                table: "VEHICULO",
                column: "Id_Marca");

            migrationBuilder.CreateIndex(
                name: "IX_VEHICULO_Id_Modelo",
                table: "VEHICULO",
                column: "Id_Modelo");

            migrationBuilder.CreateIndex(
                name: "IX_VEHICULO_Id_Proveedor",
                table: "VEHICULO",
                column: "Id_Proveedor");

            migrationBuilder.CreateIndex(
                name: "IX_VEHICULO_Id_Tipo",
                table: "VEHICULO",
                column: "Id_Tipo");

            migrationBuilder.CreateIndex(
                name: "IX_VEHICULO_Id_Transmision",
                table: "VEHICULO",
                column: "Id_Transmision");

            migrationBuilder.CreateIndex(
                name: "UQ__VEHICULO__C5DF234C9EDA2EA7",
                table: "VEHICULO",
                column: "VIN",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DETALLE_FACTURA");

            migrationBuilder.DropTable(
                name: "REPORTE");

            migrationBuilder.DropTable(
                name: "ROL_USUARIO");

            migrationBuilder.DropTable(
                name: "VEHICULO");

            migrationBuilder.DropTable(
                name: "FACTURA");

            migrationBuilder.DropTable(
                name: "ROL");

            migrationBuilder.DropTable(
                name: "MARCA");

            migrationBuilder.DropTable(
                name: "MODELO");

            migrationBuilder.DropTable(
                name: "PROVEEDOR");

            migrationBuilder.DropTable(
                name: "TIPO");

            migrationBuilder.DropTable(
                name: "TRANSMISION");

            migrationBuilder.DropTable(
                name: "CLIENTE");

            migrationBuilder.DropTable(
                name: "FINANCIAMIENTO");

            migrationBuilder.DropTable(
                name: "USUARIO");

            migrationBuilder.DropTable(
                name: "METODO_PAGO");
        }
    }
}
