using Microsoft.EntityFrameworkCore;
using PlataformaMusical.Dominio.Entidades;
using PlataformaMusical.Dominio.Interfaces.Repositorios;
using PlataformaMusical.Infraestrutura.Dados;

namespace PlataformaMusical.Infraestrutura.Repositorios;

public sealed class RepositorioDeAlbuns
    : IRepositorioDeAlbuns
{
    private readonly ContextoPlataformaMusical _contexto;

    public RepositorioDeAlbuns(
        ContextoPlataformaMusical contexto)
    {
        _contexto = contexto;
    }

    public Task<Album?> ObterPorIdAsync(
        int albumId,
        CancellationToken cancellationToken = default)
    {
        return _contexto
            .Albuns
            .AsNoTracking()
            .SingleOrDefaultAsync(
                album => album.Id == albumId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Album>>
        ListarPorBandaAsync(
            int bandaId,
            CancellationToken cancellationToken = default)
    {
        return await _contexto
            .Albuns
            .AsNoTracking()
            .Where(album => album.BandaId == bandaId)
            .OrderByDescending(
                album => album.AnoLancamento)
            .ThenBy(album => album.Titulo)
            .ThenBy(album => album.Id)
            .ToListAsync(cancellationToken);
    }
}