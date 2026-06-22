using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestaoAtivos.Infraestrutura.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "tipos_ativo",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    nome = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    descricao = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_tipos_ativo", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "ativos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ticker = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    nome = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    tipo_ativo_id = table.Column<Guid>(type: "uuid", nullable: false),
                    setor = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    segmento = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ativos", x => x.id);
                    table.ForeignKey(
                        name: "FK_ativos_tipos_ativo_tipo_ativo_id",
                        column: x => x.tipo_ativo_id,
                        principalTable: "tipos_ativo",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "dividendos",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ativo_id = table.Column<Guid>(type: "uuid", nullable: false),
                    data_ex = table.Column<DateOnly>(type: "date", nullable: false),
                    data_pagamento = table.Column<DateOnly>(type: "date", nullable: false),
                    tipo_provento = table.Column<int>(type: "integer", nullable: false),
                    valor_por_cota = table.Column<decimal>(type: "numeric(18,8)", precision: 18, scale: 8, nullable: false),
                    quantidade_na_data = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_dividendos", x => x.id);
                    table.ForeignKey(
                        name: "FK_dividendos_ativos_ativo_id",
                        column: x => x.ativo_id,
                        principalTable: "ativos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "operacoes",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ativo_id = table.Column<Guid>(type: "uuid", nullable: false),
                    tipo_operacao = table.Column<int>(type: "integer", nullable: false),
                    data = table.Column<DateOnly>(type: "date", nullable: false),
                    quantidade = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    preco_unitario = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    custo_medio_na_venda = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: true),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_operacoes", x => x.id);
                    table.ForeignKey(
                        name: "FK_operacoes_ativos_ativo_id",
                        column: x => x.ativo_id,
                        principalTable: "ativos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "posicoes_ativo",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    ativo_id = table.Column<Guid>(type: "uuid", nullable: false),
                    quantidade_total = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    custo_medio = table.Column<decimal>(type: "numeric(18,6)", precision: 18, scale: 6, nullable: false),
                    criado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    atualizado_em = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_posicoes_ativo", x => x.id);
                    table.ForeignKey(
                        name: "FK_posicoes_ativo_ativos_ativo_id",
                        column: x => x.ativo_id,
                        principalTable: "ativos",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ativos_ticker",
                table: "ativos",
                column: "ticker",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ativos_tipo_ativo_id",
                table: "ativos",
                column: "tipo_ativo_id");

            migrationBuilder.CreateIndex(
                name: "IX_dividendos_ativo_id",
                table: "dividendos",
                column: "ativo_id");

            migrationBuilder.CreateIndex(
                name: "IX_operacoes_ativo_id",
                table: "operacoes",
                column: "ativo_id");

            migrationBuilder.CreateIndex(
                name: "IX_posicoes_ativo_ativo_id",
                table: "posicoes_ativo",
                column: "ativo_id",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_tipos_ativo_nome",
                table: "tipos_ativo",
                column: "nome",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "dividendos");

            migrationBuilder.DropTable(
                name: "operacoes");

            migrationBuilder.DropTable(
                name: "posicoes_ativo");

            migrationBuilder.DropTable(
                name: "ativos");

            migrationBuilder.DropTable(
                name: "tipos_ativo");
        }
    }
}
