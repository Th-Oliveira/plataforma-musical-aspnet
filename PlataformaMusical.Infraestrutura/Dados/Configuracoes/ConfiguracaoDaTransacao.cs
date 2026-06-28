using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlataformaMusical.Dominio.Entidades;

namespace PlataformaMusical.Infraestrutura.Dados.Configuracoes;

public sealed class ConfiguracaoDaTransacao
    : IEntityTypeConfiguration<Transacao>
{
    public void Configure(
        EntityTypeBuilder<Transacao> construtor)
    {
        construtor.ToTable("Transacoes");

        construtor.HasKey(transacao => transacao.Id);

        construtor
            .Property(transacao => transacao.Id)
            .ValueGeneratedOnAdd();

        construtor
            .Property(transacao => transacao.UsuarioId)
            .IsRequired();

        construtor
            .Property(transacao => transacao.PlanoId)
            .IsRequired();

        construtor
            .Property(transacao => transacao.Valor)
            .HasPrecision(10, 2)
            .IsRequired();

        construtor
            .Property(transacao => transacao.Situacao)
            .HasConversion<int>()
            .IsRequired();

        construtor
            .Property(transacao => transacao.Mensagem)
            .HasMaxLength(Transacao.TamanhoMaximoMensagem)
            .IsRequired();

        construtor
            .Property(transacao => transacao.CodigoAutorizacao)
            .HasMaxLength(
                Transacao.TamanhoMaximoCodigoAutorizacao)
            .IsRequired(false);

        construtor
            .Property(transacao => transacao.DataHora)
            .HasColumnType("datetime2")
            .IsRequired();

        construtor
            .HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(transacao => transacao.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        construtor
            .HasOne<Plano>()
            .WithMany()
            .HasForeignKey(transacao => transacao.PlanoId)
            .OnDelete(DeleteBehavior.Restrict);

        construtor
            .HasIndex(
                transacao => new
                {
                    transacao.UsuarioId,
                    transacao.DataHora
                })
            .HasDatabaseName(
                "IX_Transacoes_UsuarioId_DataHora");

        construtor
            .HasIndex(transacao => transacao.PlanoId)
            .HasDatabaseName("IX_Transacoes_PlanoId");
    }
}