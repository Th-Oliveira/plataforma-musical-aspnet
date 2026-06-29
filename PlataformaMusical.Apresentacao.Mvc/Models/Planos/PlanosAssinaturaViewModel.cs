using PlataformaMusical.Apresentacao.Mvc.Models.Assinaturas;
using PlataformaMusical.Apresentacao.Mvc.Models.Transacoes;

namespace PlataformaMusical.Apresentacao.Mvc.Models.Planos;

public sealed class PlanosAssinaturaViewModel
{
    public IReadOnlyList<PlanoApiResposta> Planos
    {
        get;
        init;
    } = [];

    public AssinaturaAtualApiResposta AssinaturaAtual
    {
        get;
        init;
    } = new();

    public IReadOnlyList<TransacaoApiResposta> Transacoes
    {
        get;
        init;
    } = [];

    public string? MensagemErro { get; init; }

    public PlanoApiResposta? PlanoAtual
    {
        get
        {
            if (!AssinaturaAtual.PlanoId.HasValue)
            {
                return null;
            }

            return Planos.FirstOrDefault(
                plano =>
                    plano.Id ==
                    AssinaturaAtual.PlanoId.Value);
        }
    }
}