using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlataformaMusical.Dominio.Entidades;

namespace PlataformaMusical.Infraestrutura.Dados.Configuracoes;

public sealed class ConfiguracaoDoItemListaReproducao
    : IEntityTypeConfiguration<ItemListaReproducao>
{
    public void Configure(
        EntityTypeBuilder<ItemListaReproducao> construtor)
    {
        construtor.ToTable("ItensListaReproducao");

        construtor.HasKey(
            item => new
            {
                item.ListaReproducaoId,
                item.MusicaId
            });

        construtor
            .Property(item => item.ListaReproducaoId)
            .IsRequired();

        construtor
            .Property(item => item.MusicaId)
            .IsRequired();

        construtor
            .Property(item => item.DataAdicao)
            .HasColumnType("datetime2")
            .IsRequired();

        construtor
            .HasOne<ListaReproducao>()
            .WithMany()
            .HasForeignKey(item =>
                item.ListaReproducaoId)
            .OnDelete(DeleteBehavior.Cascade);

        construtor
            .HasOne<Musica>()
            .WithMany()
            .HasForeignKey(item => item.MusicaId)
            .OnDelete(DeleteBehavior.Restrict);

        construtor
            .HasIndex(item => item.MusicaId)
            .HasDatabaseName(
                "IX_ItensListaReproducao_MusicaId");

        construtor
            .HasIndex(
                item => new
                {
                    item.ListaReproducaoId,
                    item.DataAdicao
                })
            .HasDatabaseName(
                "IX_ItensListaReproducao_ListaId_DataAdicao");
    }
}