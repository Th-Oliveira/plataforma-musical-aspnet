using Microsoft.EntityFrameworkCore;
using PlataformaMusical.Dominio.Entidades;
using PlataformaMusical.Dominio.Interfaces.Repositorios;
using PlataformaMusical.Infraestrutura.Dados;

namespace PlataformaMusical.Infraestrutura.Repositorios;

public sealed class RepositorioDeMusicas
    : IRepositorioDeMusicas
{
    private const int LimiteMaximoDeResultados = 100;

    private readonly ContextoPlataformaMusical _contexto;

    public RepositorioDeMusicas(
        ContextoPlataformaMusical contexto)
    {
        _contexto = contexto;
    }

    public Task<Musica?> ObterPorIdAsync(
        int musicaId,
        CancellationToken cancellationToken = default)
    {
        return _contexto
            .Musicas
            .AsNoTracking()
            .SingleOrDefaultAsync(
                musica => musica.Id == musicaId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Musica>> ListarAsync(
        CancellationToken cancellationToken = default)
    {
        return await _contexto
            .Musicas
            .AsNoTracking()
            .OrderBy(musica => musica.Titulo)
            .ThenBy(musica => musica.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Musica>>
        ListarPorAlbumAsync(
            int albumId,
            CancellationToken cancellationToken = default)
    {
        return await _contexto
            .Musicas
            .AsNoTracking()
            .Where(musica => musica.AlbumId == albumId)
            .OrderBy(musica => musica.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Musica>>
        BuscarPorTituloAsync(
            string termo,
            int limite,
            CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(termo) ||
            limite <= 0)
        {
            return Array.Empty<Musica>();
        }

        string termoNormalizado = termo.Trim();

        int limiteSeguro = Math.Min(
            limite,
            LimiteMaximoDeResultados);

        return await _contexto
            .Musicas
            .AsNoTracking()
            .Where(
                musica =>
                    musica.Titulo.Contains(
                        termoNormalizado))
            .OrderBy(musica => musica.Titulo)
            .ThenBy(musica => musica.Id)
            .Take(limiteSeguro)
            .ToListAsync(cancellationToken);
    }
}