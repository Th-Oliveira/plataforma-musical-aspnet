using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlataformaMusical.Dominio.Entidades;

namespace PlataformaMusical.Infraestrutura.Dados.Configuracoes;

public sealed class ConfiguracaoDoAlbum
    : IEntityTypeConfiguration<Album>
{
    public void Configure(
        EntityTypeBuilder<Album> construtor)
    {
        construtor.ToTable("Albuns");

        construtor.HasKey(album => album.Id);

        construtor
            .Property(album => album.Id)
            .ValueGeneratedOnAdd();

        construtor
            .Property(album => album.BandaId)
            .IsRequired();

        construtor
            .Property(album => album.Titulo)
            .HasMaxLength(Album.TamanhoMaximoTitulo)
            .IsRequired();

        construtor
            .Property(album => album.AnoLancamento)
            .IsRequired();

        construtor
            .Property(album => album.CaminhoCapa)
            .HasMaxLength(Album.TamanhoMaximoCaminhoCapa)
            .IsRequired();

        construtor
            .HasOne<Banda>()
            .WithMany()
            .HasForeignKey(album => album.BandaId)
            .OnDelete(DeleteBehavior.Restrict);

        construtor
            .HasIndex(album => album.BandaId)
            .HasDatabaseName("IX_Albuns_BandaId");

        construtor
            .HasIndex(
                album => new
                {
                    album.BandaId,
                    album.Titulo
                })
            .HasDatabaseName(
                "IX_Albuns_BandaId_Titulo");
    }
}