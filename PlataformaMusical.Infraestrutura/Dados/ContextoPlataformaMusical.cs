using Microsoft.EntityFrameworkCore;
using PlataformaMusical.Dominio.Entidades;
using PlataformaMusical.Dominio.Interfaces;
using PlataformaMusical.Infraestrutura.Dados.CargaInicial;

namespace PlataformaMusical.Infraestrutura.Dados;

public sealed class ContextoPlataformaMusical
    : DbContext, IUnidadeDeTrabalho
{
    public ContextoPlataformaMusical(
        DbContextOptions<ContextoPlataformaMusical> opcoes)
        : base(opcoes)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    public DbSet<Plano> Planos => Set<Plano>();

    public DbSet<Assinatura> Assinaturas => Set<Assinatura>();

    public DbSet<Transacao> Transacoes => Set<Transacao>();

    public DbSet<Banda> Bandas => Set<Banda>();

    public DbSet<Album> Albuns => Set<Album>();

    public DbSet<Musica> Musicas => Set<Musica>();

    public DbSet<MusicaFavorita> MusicasFavoritas =>
        Set<MusicaFavorita>();

    public DbSet<BandaFavorita> BandasFavoritas =>
        Set<BandaFavorita>();

    public DbSet<ListaReproducao> ListasReproducao =>
        Set<ListaReproducao>();

    public DbSet<ItemListaReproducao> ItensListaReproducao =>
        Set<ItemListaReproducao>();

    protected override void OnModelCreating(
        ModelBuilder construtorDeModelos)
    {
        base.OnModelCreating(construtorDeModelos);

        construtorDeModelos.ApplyConfigurationsFromAssembly(
            typeof(ContextoPlataformaMusical).Assembly);

        construtorDeModelos.AdicionarCargaInicial();
    }

    public Task<int> SalvarAlteracoesAsync(
        CancellationToken cancellationToken = default)
    {
        return SaveChangesAsync(cancellationToken);
    }
}