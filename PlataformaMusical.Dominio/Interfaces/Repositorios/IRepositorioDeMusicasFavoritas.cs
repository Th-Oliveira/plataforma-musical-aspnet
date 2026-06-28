using PlataformaMusical.Dominio.Entidades;

namespace PlataformaMusical.Dominio.Interfaces.Repositorios;

public interface IRepositorioDeMusicasFavoritas
{
    Task AdicionarAsync(
        MusicaFavorita musicaFavorita,
        CancellationToken cancellationToken = default);

    Task<MusicaFavorita?> ObterAsync(
        int usuarioId,
        int musicaId,
        CancellationToken cancellationToken = default);

    Task<bool> ExisteAsync(
        int usuarioId,
        int musicaId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Musica>> ListarMusicasPorUsuarioAsync(
        int usuarioId,
        CancellationToken cancellationToken = default);

    void Remover(MusicaFavorita musicaFavorita);
}