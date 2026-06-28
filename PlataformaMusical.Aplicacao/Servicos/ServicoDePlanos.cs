using PlataformaMusical.Aplicacao.Interfaces.Servicos;
using PlataformaMusical.Aplicacao.Modelos.Planos;
using PlataformaMusical.Dominio.Entidades;
using PlataformaMusical.Dominio.Interfaces.Repositorios;

namespace PlataformaMusical.Aplicacao.Servicos;

public sealed class ServicoDePlanos : IServicoDePlanos
{
    private readonly IRepositorioDePlanos
        _repositorioDePlanos;

    public ServicoDePlanos(
        IRepositorioDePlanos repositorioDePlanos)
    {
        _repositorioDePlanos =
            repositorioDePlanos;
    }

    public async Task<IReadOnlyList<PlanoResposta>>
        ListarAtivosAsync(
            CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Plano> planos =
            await _repositorioDePlanos
                .ListarAtivosAsync(
                    cancellationToken);

        return planos
            .Select(
                plano => new PlanoResposta(
                    plano.Id,
                    plano.Nome,
                    plano.Valor))
            .ToList();
    }
}