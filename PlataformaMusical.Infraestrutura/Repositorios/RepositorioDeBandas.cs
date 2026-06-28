using Microsoft.EntityFrameworkCore;
using PlataformaMusical.Dominio.Entidades;
using PlataformaMusical.Dominio.Interfaces.Repositorios;
using PlataformaMusical.Infraestrutura.Dados;

namespace PlataformaMusical.Infraestrutura.Repositorios;

public sealed class RepositorioDeBandas
    : IRepositorioDeBandas
{
    private const int LimiteMaximoDeResultados = 100;

    private readonly ContextoPlataformaMusical _contexto;

    public RepositorioDeBandas(
        ContextoPlataformaMusical contexto)
    {
        _contexto = contexto;
    }

    public Task<Banda?> ObterPorIdAsync(
        int bandaId,
        CancellationToken cancellationToken = default)
    {
        return _contexto
            .Bandas
            .AsNoTracking()
            .SingleOrDefaultAsync(
                banda => banda.Id == bandaId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Banda>> ListarAsync(
        CancellationToken cancellationToken = default)
    {
        return await _contexto
            .Bandas
            .AsNoTracking()
            .OrderBy(banda => banda.Nome)
            .ThenBy(banda => banda.Id)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Banda>>
        BuscarPorNomeAsync(
            string termo,
            int limite,
            CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(termo) ||
            limite <= 0)
        {
            return Array.Empty<Banda>();
        }

        string termoNormalizado = termo.Trim();

        int limiteSeguro = Math.Min(
            limite,
            LimiteMaximoDeResultados);

        return await _contexto
            .Bandas
            .AsNoTracking()
            .Where(
                banda =>
                    banda.Nome.Contains(termoNormalizado))
            .OrderBy(banda => banda.Nome)
            .ThenBy(banda => banda.Id)
            .Take(limiteSeguro)
            .ToListAsync(cancellationToken);
    }
}