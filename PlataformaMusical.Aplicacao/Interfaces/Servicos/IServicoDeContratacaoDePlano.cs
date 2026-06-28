using PlataformaMusical.Aplicacao.Modelos.Assinaturas;

namespace PlataformaMusical.Aplicacao.Interfaces.Servicos;

public interface IServicoDeContratacaoDePlano
{
    Task<ContratacaoDePlanoResposta> ContratarAsync(
        ContratarPlanoEntrada entrada,
        CancellationToken cancellationToken = default);
}