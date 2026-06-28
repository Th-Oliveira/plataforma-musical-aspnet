using Microsoft.EntityFrameworkCore;
using PlataformaMusical.Dominio.Entidades;
using PlataformaMusical.Dominio.Interfaces.Repositorios;
using PlataformaMusical.Infraestrutura.Dados;

namespace PlataformaMusical.Infraestrutura.Repositorios;

public sealed class RepositorioDeTransacoes
    : IRepositorioDeTransacoes
{
    private readonly ContextoPlataformaMusical _contexto;

    public RepositorioDeTransacoes(
        ContextoPlataformaMusical contexto)
    {
        _contexto = contexto;
    }

    public async Task AdicionarAsync(
        Transacao transacao,
        CancellationToken cancellationToken = default)
    {
        await _contexto.Transacoes.AddAsync(
            transacao,
            cancellationToken);
    }

    public Task<Transacao?> ObterUltimaPorUsuarioAsync(
        int usuarioId,
        CancellationToken cancellationToken = default)
    {
        return _contexto
            .Transacoes
            .AsNoTracking()
            .Where(
                transacao =>
                    transacao.UsuarioId == usuarioId)
            .OrderByDescending(
                transacao => transacao.DataHora)
            .ThenByDescending(
                transacao => transacao.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Transacao>>
        ListarPorUsuarioAsync(
            int usuarioId,
            CancellationToken cancellationToken = default)
    {
        return await _contexto
            .Transacoes
            .AsNoTracking()
            .Where(
                transacao =>
                    transacao.UsuarioId == usuarioId)
            .OrderByDescending(
                transacao => transacao.DataHora)
            .ThenByDescending(
                transacao => transacao.Id)
            .ToListAsync(cancellationToken);
    }
}