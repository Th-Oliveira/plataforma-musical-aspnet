using PlataformaMusical.Aplicacao.Modelos.Assinaturas;
using PlataformaMusical.Aplicacao.Modelos.Transacoes;

namespace PlataformaMusical.Aplicacao.Interfaces.Servicos;

public interface IServicoDeConsultaDoUsuario
{
    Task<AssinaturaAtualResposta>
        ObterAssinaturaAtualAsync(
            int usuarioId,
            CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TransacaoResposta>>
        ListarTransacoesAsync(
            int usuarioId,
            CancellationToken cancellationToken = default);
}