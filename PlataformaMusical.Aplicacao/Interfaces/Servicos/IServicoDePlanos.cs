using PlataformaMusical.Aplicacao.Modelos.Planos;

namespace PlataformaMusical.Aplicacao.Interfaces.Servicos;

public interface IServicoDePlanos
{
    Task<IReadOnlyList<PlanoResposta>> ListarAtivosAsync(
        CancellationToken cancellationToken = default);
}