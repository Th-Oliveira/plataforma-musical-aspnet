using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlataformaMusical.Dominio.Entidades;

namespace PlataformaMusical.Infraestrutura.Dados.Configuracoes;

public sealed class ConfiguracaoDaMusicaFavorita
    : IEntityTypeConfiguration<MusicaFavorita>
{
    public void Configure(
        EntityTypeBuilder<MusicaFavorita> construtor)
    {
        construtor.ToTable("MusicasFavoritas");

        construtor.HasKey(
            musicaFavorita => new
            {
                musicaFavorita.UsuarioId,
                musicaFavorita.MusicaId
            });

        construtor
            .Property(musicaFavorita => musicaFavorita.UsuarioId)
            .IsRequired();

        construtor
            .Property(musicaFavorita => musicaFavorita.MusicaId)
            .IsRequired();

        construtor
            .Property(musicaFavorita =>
                musicaFavorita.DataFavoritacao)
            .HasColumnType("datetime2")
            .IsRequired();

        construtor
            .HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(musicaFavorita =>
                musicaFavorita.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        construtor
            .HasOne<Musica>()
            .WithMany()
            .HasForeignKey(musicaFavorita =>
                musicaFavorita.MusicaId)
            .OnDelete(DeleteBehavior.Restrict);

        construtor
            .HasIndex(musicaFavorita =>
                musicaFavorita.MusicaId)
            .HasDatabaseName(
                "IX_MusicasFavoritas_MusicaId");

        construtor
            .HasIndex(
                musicaFavorita => new
                {
                    musicaFavorita.UsuarioId,
                    musicaFavorita.DataFavoritacao
                })
            .HasDatabaseName(
                "IX_MusicasFavoritas_UsuarioId_DataFavoritacao");
    }
}