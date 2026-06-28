using PlataformaMusical.Dominio.Entidades;

namespace PlataformaMusical.Dominio.Interfaces.Repositorios;

public interface IRepositorioDeAssinaturas
{
    Task AdicionarAsync(
        Assinatura assinatura,
        CancellationToken cancellationToken = default);

    Task<Assinatura?> ObterAtivaPorUsuarioAsync(
        int usuarioId,
        CancellationToken cancellationToken = default);

    Task<Assinatura?> ObterUltimaPorUsuarioAsync(
        int usuarioId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Assinatura>> ListarPorUsuarioAsync(
        int usuarioId,
        CancellationToken cancellationToken = default);
}