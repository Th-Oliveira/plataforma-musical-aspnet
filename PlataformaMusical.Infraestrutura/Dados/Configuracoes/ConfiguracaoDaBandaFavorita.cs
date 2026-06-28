using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlataformaMusical.Dominio.Entidades;

namespace PlataformaMusical.Infraestrutura.Dados.Configuracoes;

public sealed class ConfiguracaoDaBandaFavorita
    : IEntityTypeConfiguration<BandaFavorita>
{
    public void Configure(
        EntityTypeBuilder<BandaFavorita> construtor)
    {
        construtor.ToTable("BandasFavoritas");

        construtor.HasKey(
            bandaFavorita => new
            {
                bandaFavorita.UsuarioId,
                bandaFavorita.BandaId
            });

        construtor
            .Property(bandaFavorita => bandaFavorita.UsuarioId)
            .IsRequired();

        construtor
            .Property(bandaFavorita => bandaFavorita.BandaId)
            .IsRequired();

        construtor
            .Property(bandaFavorita =>
                bandaFavorita.DataFavoritacao)
            .HasColumnType("datetime2")
            .IsRequired();

        construtor
            .HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(bandaFavorita =>
                bandaFavorita.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        construtor
            .HasOne<Banda>()
            .WithMany()
            .HasForeignKey(bandaFavorita =>
                bandaFavorita.BandaId)
            .OnDelete(DeleteBehavior.Restrict);

        construtor
            .HasIndex(bandaFavorita =>
                bandaFavorita.BandaId)
            .HasDatabaseName(
                "IX_BandasFavoritas_BandaId");

        construtor
            .HasIndex(
                bandaFavorita => new
                {
                    bandaFavorita.UsuarioId,
                    bandaFavorita.DataFavoritacao
                })
            .HasDatabaseName(
                "IX_BandasFavoritas_UsuarioId_DataFavoritacao");
    }
}