using PlataformaMusical.Aplicacao.Modelos.Catalogo;

namespace PlataformaMusical.Aplicacao.Interfaces.Servicos;

public interface IServicoDeCatalogo
{
    Task<IReadOnlyList<BandaResposta>> ListarBandasAsync(
        CancellationToken cancellationToken = default);

    Task<BandaResposta> ObterBandaAsync(
        int bandaId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<AlbumResposta>>
        ListarAlbunsPorBandaAsync(
            int bandaId,
            CancellationToken cancellationToken = default);

    Task<AlbumResposta> ObterAlbumAsync(
        int albumId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MusicaResposta>> ListarMusicasAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MusicaResposta>>
        ListarMusicasPorAlbumAsync(
            int albumId,
            CancellationToken cancellationToken = default);

    Task<MusicaResposta> ObterMusicaAsync(
        int musicaId,
        CancellationToken cancellationToken = default);

    Task<ResultadoBuscaResposta> BuscarAsync(
        string? termo,
        int limite,
        CancellationToken cancellationToken = default);
}