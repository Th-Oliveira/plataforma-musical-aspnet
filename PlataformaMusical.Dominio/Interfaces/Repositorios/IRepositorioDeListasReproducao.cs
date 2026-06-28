using PlataformaMusical.Dominio.Entidades;

namespace PlataformaMusical.Dominio.Interfaces.Repositorios;

public interface IRepositorioDeListasReproducao
{
    Task AdicionarAsync(
        ListaReproducao listaReproducao,
        CancellationToken cancellationToken = default);

    Task<ListaReproducao?> ObterPorIdAsync(
        int listaReproducaoId,
        CancellationToken cancellationToken = default);

    Task<ListaReproducao?> ObterPorIdEUsuarioAsync(
        int listaReproducaoId,
        int usuarioId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ListaReproducao>> ListarPorUsuarioAsync(
        int usuarioId,
        CancellationToken cancellationToken = default);

    void Remover(ListaReproducao listaReproducao);
}