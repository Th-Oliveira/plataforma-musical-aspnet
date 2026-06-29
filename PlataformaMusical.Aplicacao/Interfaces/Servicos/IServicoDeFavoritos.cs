using PlataformaMusical.Aplicacao.Modelos.Catalogo;
using PlataformaMusical.Aplicacao.Modelos.Favoritos;

namespace PlataformaMusical.Aplicacao.Interfaces.Servicos;

public interface IServicoDeFavoritos
{
    Task<MusicaFavoritadaResposta> FavoritarMusicaAsync(
        int usuarioId,
        int musicaId,
        CancellationToken cancellationToken = default);

    Task RemoverMusicaFavoritaAsync(
        int usuarioId,
        int musicaId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<MusicaResposta>>
        ListarMusicasFavoritasAsync(
            int usuarioId,
            CancellationToken cancellationToken = default);

    Task<BandaFavoritadaResposta> FavoritarBandaAsync(
        int usuarioId,
        int bandaId,
        CancellationToken cancellationToken = default);

    Task RemoverBandaFavoritaAsync(
        int usuarioId,
        int bandaId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BandaResposta>>
        ListarBandasFavoritasAsync(
            int usuarioId,
            CancellationToken cancellationToken = default);
}