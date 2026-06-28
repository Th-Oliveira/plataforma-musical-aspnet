using PlataformaMusical.Aplicacao.Interfaces.Transacoes;
using PlataformaMusical.Aplicacao.Modelos.Transacoes;

namespace PlataformaMusical.Infraestrutura.Integracoes.Transacoes;

public sealed class GatewayDeAutorizacaoDeTransacaoSimulado
    : IGatewayDeAutorizacaoDeTransacao
{
    private const string PalavraParaSimularNegacao =
        "Negado";

    public Task<ResultadoDeAutorizacao> AutorizarAsync(
        SolicitacaoDeAutorizacao solicitacao,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(solicitacao);

        cancellationToken.ThrowIfCancellationRequested();

        bool deveNegar =
            solicitacao.NomeUsuario.Contains(
                PalavraParaSimularNegacao,
                StringComparison.OrdinalIgnoreCase);

        ResultadoDeAutorizacao resultado =
            deveNegar
                ? new ResultadoDeAutorizacao(
                    false,
                    "Transação negada pelo gateway simulado.")
                : new ResultadoDeAutorizacao(
                    true,
                    "Transação aprovada pelo gateway simulado.");

        return Task.FromResult(resultado);
    }
}