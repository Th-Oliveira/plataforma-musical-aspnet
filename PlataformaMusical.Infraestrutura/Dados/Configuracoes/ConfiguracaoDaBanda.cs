using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlataformaMusical.Dominio.Entidades;

namespace PlataformaMusical.Infraestrutura.Dados.Configuracoes;

public sealed class ConfiguracaoDaBanda
    : IEntityTypeConfiguration<Banda>
{
    public void Configure(
        EntityTypeBuilder<Banda> construtor)
    {
        construtor.ToTable("Bandas");

        construtor.HasKey(banda => banda.Id);

        construtor
            .Property(banda => banda.Id)
            .ValueGeneratedOnAdd();

        construtor
            .Property(banda => banda.Nome)
            .HasMaxLength(Banda.TamanhoMaximoNome)
            .IsRequired();

        construtor
            .Property(banda => banda.Descricao)
            .HasMaxLength(Banda.TamanhoMaximoDescricao)
            .IsRequired();

        construtor
            .Property(banda => banda.CaminhoImagem)
            .HasMaxLength(Banda.TamanhoMaximoCaminhoImagem)
            .IsRequired();

        construtor
            .HasIndex(banda => banda.Nome)
            .HasDatabaseName("IX_Bandas_Nome");
    }
}