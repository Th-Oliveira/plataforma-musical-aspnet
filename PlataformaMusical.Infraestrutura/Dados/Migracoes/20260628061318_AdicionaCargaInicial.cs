using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace PlataformaMusical.Infraestrutura.Dados.Migracoes
{
    /// <inheritdoc />
    public partial class AdicionaCargaInicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Bandas",
                columns: new[] { "Id", "CaminhoImagem", "Descricao", "Nome" },
                values: new object[,]
                {
                    { 1, "/midias/imagens/bandas/aurora-urbana.svg", "Banda de pop alternativo inspirada no cotidiano das grandes cidades.", "Aurora Urbana" },
                    { 2, "/midias/imagens/bandas/horizonte-azul.svg", "Grupo instrumental com composições inspiradas no mar e em paisagens naturais.", "Horizonte Azul" },
                    { 3, "/midias/imagens/bandas/circuito-lunar.svg", "Banda de música eletrônica com sonoridade espacial e experimental.", "Circuito Lunar" }
                });

            migrationBuilder.InsertData(
                table: "Planos",
                columns: new[] { "Id", "Descricao", "EstaAtivo", "Nome", "Valor" },
                values: new object[,]
                {
                    { 1, "Plano individual com acesso ao catálogo musical e criação de listas de reprodução.", true, "Básico", 9.90m },
                    { 2, "Plano com acesso completo ao catálogo, favoritos e listas de reprodução personalizadas.", true, "Premium", 19.90m },
                    { 3, "Plano destinado ao uso familiar, com acesso completo às funcionalidades da plataforma.", true, "Família", 29.90m }
                });

            migrationBuilder.InsertData(
                table: "Albuns",
                columns: new[] { "Id", "AnoLancamento", "BandaId", "CaminhoCapa", "Titulo" },
                values: new object[,]
                {
                    { 1, 2024, 1, "/midias/imagens/albuns/luzes-da-cidade.svg", "Luzes da Cidade" },
                    { 2, 2025, 1, "/midias/imagens/albuns/entre-ruas.svg", "Entre Ruas" },
                    { 3, 2023, 2, "/midias/imagens/albuns/mar-aberto.svg", "Mar Aberto" },
                    { 4, 2025, 3, "/midias/imagens/albuns/orbita.svg", "Órbita" }
                });

            migrationBuilder.InsertData(
                table: "Musicas",
                columns: new[] { "Id", "AlbumId", "CaminhoArquivo", "DuracaoEmSegundos", "Titulo" },
                values: new object[,]
                {
                    { 1, 1, "/midias/musicas/primeira-luz.wav", 192, "Primeira Luz" },
                    { 2, 1, "/midias/musicas/cidade-acordada.wav", 215, "Cidade Acordada" },
                    { 3, 2, "/midias/musicas/passos-no-asfalto.wav", 204, "Passos no Asfalto" },
                    { 4, 2, "/midias/musicas/ultimo-trem.wav", 228, "Último Trem" },
                    { 5, 3, "/midias/musicas/horizonte-distante.wav", 210, "Horizonte Distante" },
                    { 6, 3, "/midias/musicas/vento-do-norte.wav", 198, "Vento do Norte" },
                    { 7, 4, "/midias/musicas/gravidade-zero.wav", 222, "Gravidade Zero" },
                    { 8, 4, "/midias/musicas/sinais-da-lua.wav", 206, "Sinais da Lua" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Musicas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Musicas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Musicas",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Musicas",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Musicas",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Musicas",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Musicas",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Musicas",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Planos",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Planos",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Planos",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Albuns",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Albuns",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Albuns",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Albuns",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Bandas",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Bandas",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Bandas",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
