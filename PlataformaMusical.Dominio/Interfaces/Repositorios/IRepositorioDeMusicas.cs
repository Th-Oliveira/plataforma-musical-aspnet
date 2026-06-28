using PlataformaMusical.Dominio.Entidades;

namespace PlataformaMusical.Dominio.Interfaces.Repositorios;

public interface IRepositorioDeMusicas
{
    Task<Musica?> ObterPorIdAsync(
        int musicaId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Musica>> ListarAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Musica>> ListarPorAlbumAsync(
        int albumId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Musica>> BuscarPorTituloAsync(
        string termo,
        int limite,
        CancellationToken cancellationToken = default);
}