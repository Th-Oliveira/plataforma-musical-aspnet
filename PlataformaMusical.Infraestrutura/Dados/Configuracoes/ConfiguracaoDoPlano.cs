using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlataformaMusical.Dominio.Entidades;

namespace PlataformaMusical.Infraestrutura.Dados.Configuracoes;

public sealed class ConfiguracaoDoPlano
    : IEntityTypeConfiguration<Plano>
{
    public void Configure(
        EntityTypeBuilder<Plano> construtor)
    {
        construtor.ToTable("Planos");

        construtor.HasKey(plano => plano.Id);

        construtor
            .Property(plano => plano.Id)
            .ValueGeneratedOnAdd();

        construtor
            .Property(plano => plano.Nome)
            .HasMaxLength(Plano.TamanhoMaximoNome)
            .IsRequired();

        construtor
            .Property(plano => plano.Descricao)
            .HasMaxLength(Plano.TamanhoMaximoDescricao)
            .IsRequired();

        construtor
            .Property(plano => plano.Valor)
            .HasPrecision(10, 2)
            .IsRequired();

        construtor
            .Property(plano => plano.EstaAtivo)
            .IsRequired();

        construtor
            .HasIndex(plano => plano.EstaAtivo)
            .HasDatabaseName("IX_Planos_EstaAtivo");
    }
}