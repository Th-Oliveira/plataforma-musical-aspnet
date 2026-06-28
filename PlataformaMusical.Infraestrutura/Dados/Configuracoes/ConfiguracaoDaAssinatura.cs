using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlataformaMusical.Dominio.Entidades;
using PlataformaMusical.Dominio.Enumeracoes;

namespace PlataformaMusical.Infraestrutura.Dados.Configuracoes;

public sealed class ConfiguracaoDaAssinatura
    : IEntityTypeConfiguration<Assinatura>
{
    public void Configure(
        EntityTypeBuilder<Assinatura> construtor)
    {
        construtor.ToTable("Assinaturas");

        construtor.HasKey(assinatura => assinatura.Id);

        construtor
            .Property(assinatura => assinatura.Id)
            .ValueGeneratedOnAdd();

        construtor
            .Property(assinatura => assinatura.UsuarioId)
            .IsRequired();

        construtor
            .Property(assinatura => assinatura.PlanoId)
            .IsRequired();

        construtor
            .Property(assinatura => assinatura.Situacao)
            .HasConversion<int>()
            .IsRequired();

        construtor
            .Property(assinatura => assinatura.DataInicio)
            .HasColumnType("datetime2")
            .IsRequired();

        construtor
            .Property(assinatura => assinatura.DataEncerramento)
            .HasColumnType("datetime2")
            .IsRequired(false);

        construtor
            .HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(assinatura => assinatura.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        construtor
            .HasOne<Plano>()
            .WithMany()
            .HasForeignKey(assinatura => assinatura.PlanoId)
            .OnDelete(DeleteBehavior.Restrict);

        construtor
            .HasIndex(
                assinatura => new
                {
                    assinatura.UsuarioId,
                    assinatura.Situacao
                })
            .HasDatabaseName(
                "IX_Assinaturas_UsuarioId_Situacao");

        construtor
            .HasIndex(assinatura => assinatura.PlanoId)
            .HasDatabaseName("IX_Assinaturas_PlanoId");
    }
}