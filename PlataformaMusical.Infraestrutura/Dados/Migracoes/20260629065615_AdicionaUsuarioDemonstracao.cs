using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PlataformaMusical.Infraestrutura.Dados.Migracoes;

public partial class AdicionaUsuarioDemonstracao : Migration
{
    protected override void Up(
        MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            IF NOT EXISTS
            (
                SELECT 1
                FROM [Usuarios]
                WHERE [Email] =
                    N'usuario.demo@plataformamusical.local'
            )
            BEGIN
                INSERT INTO [Usuarios]
                (
                    [Nome],
                    [Email],
                    [SenhaHash],
                    [DataCriacao]
                )
                VALUES
                (
                    N'Usuario Demonstracao',
                    N'usuario.demo@plataformamusical.local',
                    N'AQAAAAIAAYagAAAAEKpgDpvXRFKXxiy9g20A0ZbsEiYmtdounkJ3DIi/MiNO1T1hUwtmv+Yvxb1oZLVt0Q==',
                    SYSUTCDATETIME()
                );
            END;
            """);
    }

    protected override void Down(
        MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            DELETE FROM [Usuarios]
            WHERE [Email] =
                N'usuario.demo@plataformamusical.local'
              AND NOT EXISTS
              (
                  SELECT 1
                  FROM [Assinaturas]
                  WHERE [UsuarioId] = [Usuarios].[Id]
              )
              AND NOT EXISTS
              (
                  SELECT 1
                  FROM [BandasFavoritas]
                  WHERE [UsuarioId] = [Usuarios].[Id]
              )
              AND NOT EXISTS
              (
                  SELECT 1
                  FROM [ListasReproducao]
                  WHERE [UsuarioId] = [Usuarios].[Id]
              )
              AND NOT EXISTS
              (
                  SELECT 1
                  FROM [MusicasFavoritas]
                  WHERE [UsuarioId] = [Usuarios].[Id]
              )
              AND NOT EXISTS
              (
                  SELECT 1
                  FROM [Transacoes]
                  WHERE [UsuarioId] = [Usuarios].[Id]
              );
            """);
    }
}