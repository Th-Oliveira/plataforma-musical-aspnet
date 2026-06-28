using Microsoft.EntityFrameworkCore;
using PlataformaMusical.Dominio.Entidades;
using PlataformaMusical.Dominio.Interfaces.Repositorios;
using PlataformaMusical.Infraestrutura.Dados;

namespace PlataformaMusical.Infraestrutura.Repositorios;

public sealed class RepositorioDeListasReproducao
    : IRepositorioDeListasReproducao
{
    private readonly ContextoPlataformaMusical _contexto;

    public RepositorioDeListasReproducao(
        ContextoPlataformaMusical contexto)
    {
        _contexto = contexto;
    }

    public async Task AdicionarAsync(
        ListaReproducao listaReproducao,
        CancellationToken cancellationToken = default)
    {
        await _contexto.ListasReproducao.AddAsync(
            listaReproducao,
            cancellationToken);
    }

    public Task<ListaReproducao?> ObterPorIdAsync(
        int listaReproducaoId,
        CancellationToken cancellationToken = default)
    {
        return _contexto
            .ListasReproducao
            .SingleOrDefaultAsync(
                lista =>
                    lista.Id == listaReproducaoId,
                cancellationToken);
    }

    public Task<ListaReproducao?>
        ObterPorIdEUsuarioAsync(
            int listaReproducaoId,
            int usuarioId,
            CancellationToken cancellationToken = default)
    {
        return _contexto
            .ListasReproducao
            .SingleOrDefaultAsync(
                lista =>
                    lista.Id == listaReproducaoId &&
                    lista.UsuarioId == usuarioId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<ListaReproducao>>
        ListarPorUsuarioAsync(
            int usuarioId,
            CancellationToken cancellationToken = default)
    {
        return await _contexto
            .ListasReproducao
            .AsNoTracking()
            .Where(
                lista =>
                    lista.UsuarioId == usuarioId)
            .OrderByDescending(
                lista => lista.DataCriacao)
            .ThenBy(lista => lista.Nome)
            .ThenBy(lista => lista.Id)
            .ToListAsync(cancellationToken);
    }

    public void Remover(
        ListaReproducao listaReproducao)
    {
        _contexto.ListasReproducao.Remove(
            listaReproducao);
    }
}