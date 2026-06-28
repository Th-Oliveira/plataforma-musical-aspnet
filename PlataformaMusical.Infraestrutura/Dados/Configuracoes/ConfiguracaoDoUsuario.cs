using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PlataformaMusical.Dominio.Entidades;

namespace PlataformaMusical.Infraestrutura.Dados.Configuracoes;

public sealed class ConfiguracaoDoUsuario
    : IEntityTypeConfiguration<Usuario>
{
    public void Configure(
        EntityTypeBuilder<Usuario> construtor)
    {
        construtor.ToTable("Usuarios");

        construtor.HasKey(usuario => usuario.Id);

        construtor
            .Property(usuario => usuario.Id)
            .ValueGeneratedOnAdd();

        construtor
            .Property(usuario => usuario.Nome)
            .HasMaxLength(Usuario.TamanhoMaximoNome)
            .IsRequired();

        construtor
            .Property(usuario => usuario.Email)
            .HasMaxLength(Usuario.TamanhoMaximoEmail)
            .IsRequired();

        construtor
            .Property(usuario => usuario.SenhaHash)
            .HasMaxLength(Usuario.TamanhoMaximoSenhaHash)
            .IsRequired();

        construtor
            .Property(usuario => usuario.DataCriacao)
            .HasColumnType("datetime2")
            .IsRequired();

        construtor
            .HasIndex(usuario => usuario.Email)
            .IsUnique()
            .HasDatabaseName("IX_Usuarios_Email");
    }
}