using PlataformaMusical.Dominio.Entidades;

namespace PlataformaMusical.Dominio.Interfaces.Repositorios;

public interface IRepositorioDeItensListaReproducao
{
    Task AdicionarAsync(
        ItemListaReproducao itemListaReproducao,
        CancellationToken cancellationToken = default);

    Task<ItemListaReproducao?> ObterAsync(
        int listaReproducaoId,
        int musicaId,
        CancellationToken cancellationToken = default);

    Task<bool> ExisteAsync(
        int listaReproducaoId,
        int musicaId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Musica>> ListarMusicasPorListaAsync(
        int listaReproducaoId,
        CancellationToken cancellationToken = default);

    Task<int> ContarPorListaAsync(
        int listaReproducaoId,
        CancellationToken cancellationToken = default);

    void Remover(ItemListaReproducao itemListaReproducao);
}