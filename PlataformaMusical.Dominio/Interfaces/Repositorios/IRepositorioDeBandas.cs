using PlataformaMusical.Dominio.Entidades;

namespace PlataformaMusical.Dominio.Interfaces.Repositorios;

public interface IRepositorioDeBandas
{
    Task<Banda?> ObterPorIdAsync(
        int bandaId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Banda>> ListarAsync(
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Banda>> BuscarPorNomeAsync(
        string termo,
        int limite,
        CancellationToken cancellationToken = default);
}