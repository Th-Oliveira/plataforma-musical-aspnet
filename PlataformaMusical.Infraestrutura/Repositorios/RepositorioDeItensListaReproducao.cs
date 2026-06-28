using Microsoft.EntityFrameworkCore;
using PlataformaMusical.Dominio.Entidades;
using PlataformaMusical.Dominio.Interfaces.Repositorios;
using PlataformaMusical.Infraestrutura.Dados;

namespace PlataformaMusical.Infraestrutura.Repositorios;

public sealed class RepositorioDeItensListaReproducao
    : IRepositorioDeItensListaReproducao
{
    private readonly ContextoPlataformaMusical _contexto;

    public RepositorioDeItensListaReproducao(
        ContextoPlataformaMusical contexto)
    {
        _contexto = contexto;
    }

    public async Task AdicionarAsync(
        ItemListaReproducao itemListaReproducao,
        CancellationToken cancellationToken = default)
    {
        await _contexto.ItensListaReproducao.AddAsync(
            itemListaReproducao,
            cancellationToken);
    }

    public Task<ItemListaReproducao?> ObterAsync(
        int listaReproducaoId,
        int musicaId,
        CancellationToken cancellationToken = default)
    {
        return _contexto
            .ItensListaReproducao
            .SingleOrDefaultAsync(
                item =>
                    item.ListaReproducaoId ==
                        listaReproducaoId &&
                    item.MusicaId == musicaId,
                cancellationToken);
    }

    public Task<bool> ExisteAsync(
        int listaReproducaoId,
        int musicaId,
        CancellationToken cancellationToken = default)
    {
        return _contexto
            .ItensListaReproducao
            .AsNoTracking()
            .AnyAsync(
                item =>
                    item.ListaReproducaoId ==
                        listaReproducaoId &&
                    item.MusicaId == musicaId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Musica>>
        ListarMusicasPorListaAsync(
            int listaReproducaoId,
            CancellationToken cancellationToken = default)
    {
        return await (
            from item in
                _contexto.ItensListaReproducao.AsNoTracking()
            join musica in
                _contexto.Musicas.AsNoTracking()
                on item.MusicaId equals musica.Id
            where
                item.ListaReproducaoId ==
                    listaReproducaoId
            orderby
                item.DataAdicao,
                musica.Titulo,
                musica.Id
            select musica
        ).ToListAsync(cancellationToken);
    }

    public Task<int> ContarPorListaAsync(
        int listaReproducaoId,
        CancellationToken cancellationToken = default)
    {
        return _contexto
            .ItensListaReproducao
            .AsNoTracking()
            .CountAsync(
                item =>
                    item.ListaReproducaoId ==
                        listaReproducaoId,
                cancellationToken);
    }

    public void Remover(
        ItemListaReproducao itemListaReproducao)
    {
        _contexto.ItensListaReproducao.Remove(
            itemListaReproducao);
    }
}