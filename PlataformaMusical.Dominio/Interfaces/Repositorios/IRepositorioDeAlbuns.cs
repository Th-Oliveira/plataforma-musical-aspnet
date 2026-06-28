using PlataformaMusical.Dominio.Entidades;

namespace PlataformaMusical.Dominio.Interfaces.Repositorios;

public interface IRepositorioDeAlbuns
{
    Task<Album?> ObterPorIdAsync(
        int albumId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Album>> ListarPorBandaAsync(
        int bandaId,
        CancellationToken cancellationToken = default);
}