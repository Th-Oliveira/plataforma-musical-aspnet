using PlataformaMusical.Dominio.Entidades;

namespace PlataformaMusical.Dominio.Interfaces.Repositorios;

public interface IRepositorioDePlanos
{
    Task<Plano?> ObterPorIdAsync(
        int planoId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Plano>> ListarAtivosAsync(
        CancellationToken cancellationToken = default);
}