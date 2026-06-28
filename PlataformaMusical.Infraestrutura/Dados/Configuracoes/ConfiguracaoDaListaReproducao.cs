using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlataformaMusical.Dominio.Entidades;

namespace PlataformaMusical.Infraestrutura.Dados.Configuracoes;

public sealed class ConfiguracaoDaListaReproducao
    : IEntityTypeConfiguration<ListaReproducao>
{
    public void Configure(
        EntityTypeBuilder<ListaReproducao> construtor)
    {
        construtor.ToTable("ListasReproducao");

        construtor.HasKey(lista => lista.Id);

        construtor
            .Property(lista => lista.Id)
            .ValueGeneratedOnAdd();

        construtor
            .Property(lista => lista.UsuarioId)
            .IsRequired();

        construtor
            .Property(lista => lista.Nome)
            .HasMaxLength(
                ListaReproducao.TamanhoMaximoNome)
            .IsRequired();

        construtor
            .Property(lista => lista.Descricao)
            .HasMaxLength(
                ListaReproducao.TamanhoMaximoDescricao)
            .IsRequired(false);

        construtor
            .Property(lista => lista.DataCriacao)
            .HasColumnType("datetime2")
            .IsRequired();

        construtor
            .HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(lista => lista.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        construtor
            .HasIndex(lista => lista.UsuarioId)
            .HasDatabaseName(
                "IX_ListasReproducao_UsuarioId");

        construtor
            .HasIndex(
                lista => new
                {
                    lista.UsuarioId,
                    lista.DataCriacao
                })
            .HasDatabaseName(
                "IX_ListasReproducao_UsuarioId_DataCriacao");
    }
}