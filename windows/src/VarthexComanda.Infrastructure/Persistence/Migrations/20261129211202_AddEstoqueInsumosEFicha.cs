using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VarthexComanda.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddEstoqueInsumosEFicha : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ficha_tecnica_json",
                table: "produto",
                type: "TEXT",
                nullable: true);

            migrationBuilder.CreateTable(
                name: "insumo_estoque",
                columns: table => new
                {
                    id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    nome = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    nome_chave = table.Column<string>(type: "TEXT", nullable: false),
                    unidade_base = table.Column<int>(type: "INTEGER", nullable: false),
                    saldo = table.Column<decimal>(type: "TEXT", nullable: false),
                    custo_medio_centavos = table.Column<decimal>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_insumo_estoque", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "compra_insumo",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "TEXT", nullable: false),
                    insumo_id = table.Column<int>(type: "INTEGER", nullable: false),
                    insumo_solicitado_id = table.Column<int>(type: "INTEGER", nullable: true),
                    nome = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    quantidade = table.Column<decimal>(type: "TEXT", nullable: false),
                    unidade = table.Column<int>(type: "INTEGER", nullable: false),
                    total_centavos = table.Column<long>(type: "INTEGER", nullable: false),
                    registrada_em = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_compra_insumo", x => x.id);
                    table.CheckConstraint("CK_compra_insumo_total", "total_centavos >= 0");
                    table.ForeignKey(
                        name: "FK_compra_insumo_insumo_estoque_insumo_id",
                        column: x => x.insumo_id,
                        principalTable: "insumo_estoque",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_compra_insumo_insumo_id",
                table: "compra_insumo",
                column: "insumo_id");

            migrationBuilder.CreateIndex(
                name: "idx_insumo_estoque_nome",
                table: "insumo_estoque",
                column: "nome_chave",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "compra_insumo");

            migrationBuilder.DropTable(
                name: "insumo_estoque");

            migrationBuilder.DropColumn(
                name: "ficha_tecnica_json",
                table: "produto");
        }
    }
}
