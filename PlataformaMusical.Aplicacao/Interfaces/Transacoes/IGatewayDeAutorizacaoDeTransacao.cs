using PlataformaMusical.Aplicacao.Modelos.Transacoes;

namespace PlataformaMusical.Aplicacao.Interfaces.Transacoes;

public interface IGatewayDeAutorizacaoDeTransacao
{
    Task<ResultadoDeAutorizacao> AutorizarAsync(
        SolicitacaoDeAutorizacao solicitacao,
        CancellationToken cancellationToken = default);
}