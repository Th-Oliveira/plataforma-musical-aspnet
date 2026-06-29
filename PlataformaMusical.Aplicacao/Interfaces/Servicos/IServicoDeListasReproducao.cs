using PlataformaMusical.Aplicacao.Modelos.ListasReproducao;

namespace PlataformaMusical.Aplicacao.Interfaces.Servicos;

public interface IServicoDeListasReproducao
{
    Task<ListaReproducaoResumoResposta>
        CriarAsync(
            int usuarioId,
            CriarListaReproducaoEntrada entrada,
            CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ListaReproducaoResumoResposta>>
        ListarPorUsuarioAsync(
            int usuarioId,
            CancellationToken cancellationToken = default);

    Task<ListaReproducaoDetalhadaResposta>
        ObterAsync(
            int usuarioId,
            int listaReproducaoId,
            CancellationToken cancellationToken = default);

    Task<MusicaAdicionadaListaResposta>
        AdicionarMusicaAsync(
            int usuarioId,
            int listaReproducaoId,
            int musicaId,
            CancellationToken cancellationToken = default);

    Task RemoverMusicaAsync(
        int usuarioId,
        int listaReproducaoId,
        int musicaId,
        CancellationToken cancellationToken = default);
}