using Microsoft.EntityFrameworkCore;
using PlataformaMusical.Dominio.Entidades;
using PlataformaMusical.Dominio.Enumeracoes;
using PlataformaMusical.Dominio.Interfaces.Repositorios;
using PlataformaMusical.Infraestrutura.Dados;

namespace PlataformaMusical.Infraestrutura.Repositorios;

public sealed class RepositorioDeAssinaturas
    : IRepositorioDeAssinaturas
{
    private readonly ContextoPlataformaMusical _contexto;

    public RepositorioDeAssinaturas(
        ContextoPlataformaMusical contexto)
    {
        _contexto = contexto;
    }

    public async Task AdicionarAsync(
        Assinatura assinatura,
        CancellationToken cancellationToken = default)
    {
        await _contexto.Assinaturas.AddAsync(
            assinatura,
            cancellationToken);
    }

    public Task<Assinatura?> ObterAtivaPorUsuarioAsync(
        int usuarioId,
        CancellationToken cancellationToken = default)
    {
        return _contexto
            .Assinaturas
            .Where(
                assinatura =>
                    assinatura.UsuarioId == usuarioId &&
                    assinatura.Situacao ==
                        SituacaoAssinatura.Ativa)
            .OrderByDescending(
                assinatura => assinatura.DataInicio)
            .ThenByDescending(
                assinatura => assinatura.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public Task<Assinatura?> ObterUltimaPorUsuarioAsync(
        int usuarioId,
        CancellationToken cancellationToken = default)
    {
        return _contexto
            .Assinaturas
            .AsNoTracking()
            .Where(
                assinatura =>
                    assinatura.UsuarioId == usuarioId)
            .OrderByDescending(
                assinatura => assinatura.DataInicio)
            .ThenByDescending(
                assinatura => assinatura.Id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Assinatura>>
        ListarPorUsuarioAsync(
            int usuarioId,
            CancellationToken cancellationToken = default)
    {
        return await _contexto
            .Assinaturas
            .AsNoTracking()
            .Where(
                assinatura =>
                    assinatura.UsuarioId == usuarioId)
            .OrderByDescending(
                assinatura => assinatura.DataInicio)
            .ThenByDescending(
                assinatura => assinatura.Id)
            .ToListAsync(cancellationToken);
    }
}