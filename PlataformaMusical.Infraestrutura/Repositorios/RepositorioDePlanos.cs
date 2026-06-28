using Microsoft.EntityFrameworkCore;
using PlataformaMusical.Dominio.Entidades;
using PlataformaMusical.Dominio.Interfaces.Repositorios;
using PlataformaMusical.Infraestrutura.Dados;

namespace PlataformaMusical.Infraestrutura.Repositorios;

public sealed class RepositorioDePlanos
    : IRepositorioDePlanos
{
    private readonly ContextoPlataformaMusical _contexto;

    public RepositorioDePlanos(
        ContextoPlataformaMusical contexto)
    {
        _contexto = contexto;
    }

    public Task<Plano?> ObterPorIdAsync(
        int planoId,
        CancellationToken cancellationToken = default)
    {
        return _contexto
            .Planos
            .AsNoTracking()
            .SingleOrDefaultAsync(
                plano => plano.Id == planoId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Plano>>
        ListarAtivosAsync(
            CancellationToken cancellationToken = default)
    {
        return await _contexto
            .Planos
            .AsNoTracking()
            .Where(plano => plano.EstaAtivo)
            .OrderBy(plano => plano.Valor)
            .ThenBy(plano => plano.Id)
            .ToListAsync(cancellationToken);
    }
}