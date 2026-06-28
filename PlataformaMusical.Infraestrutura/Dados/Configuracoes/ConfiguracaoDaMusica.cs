using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlataformaMusical.Dominio.Entidades;

namespace PlataformaMusical.Infraestrutura.Dados.Configuracoes;

public sealed class ConfiguracaoDaMusica
    : IEntityTypeConfiguration<Musica>
{
    public void Configure(
        EntityTypeBuilder<Musica> construtor)
    {
        construtor.ToTable("Musicas");

        construtor.HasKey(musica => musica.Id);

        construtor
            .Property(musica => musica.Id)
            .ValueGeneratedOnAdd();

        construtor
            .Property(musica => musica.AlbumId)
            .IsRequired();

        construtor
            .Property(musica => musica.Titulo)
            .HasMaxLength(Musica.TamanhoMaximoTitulo)
            .IsRequired();

        construtor
            .Property(musica => musica.DuracaoEmSegundos)
            .IsRequired();

        construtor
            .Property(musica => musica.CaminhoArquivo)
            .HasMaxLength(Musica.TamanhoMaximoCaminhoArquivo)
            .IsRequired();

        construtor
            .HasOne<Album>()
            .WithMany()
            .HasForeignKey(musica => musica.AlbumId)
            .OnDelete(DeleteBehavior.Restrict);

        construtor
            .HasIndex(musica => musica.AlbumId)
            .HasDatabaseName("IX_Musicas_AlbumId");

        construtor
            .HasIndex(musica => musica.Titulo)
            .HasDatabaseName("IX_Musicas_Titulo");

        construtor
            .HasIndex(
                musica => new
                {
                    musica.AlbumId,
                    musica.Titulo
                })
            .HasDatabaseName(
                "IX_Musicas_AlbumId_Titulo");
    }
}