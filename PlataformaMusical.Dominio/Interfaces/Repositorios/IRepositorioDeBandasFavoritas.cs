using PlataformaMusical.Dominio.Entidades;

namespace PlataformaMusical.Dominio.Interfaces.Repositorios;

public interface IRepositorioDeBandasFavoritas
{
    Task AdicionarAsync(
        BandaFavorita bandaFavorita,
        CancellationToken cancellationToken = default);

    Task<BandaFavorita?> ObterAsync(
        int usuarioId,
        int bandaId,
        CancellationToken cancellationToken = default);

    Task<bool> ExisteAsync(
        int usuarioId,
        int bandaId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Banda>> ListarBandasPorUsuarioAsync(
        int usuarioId,
        CancellationToken cancellationToken = default);

    void Remover(BandaFavorita bandaFavorita);
}