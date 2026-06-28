using PlataformaMusical.Dominio.Entidades;

namespace PlataformaMusical.Dominio.Interfaces.Repositorios;

public interface IRepositorioDeTransacoes
{
    Task AdicionarAsync(
        Transacao transacao,
        CancellationToken cancellationToken = default);

    Task<Transacao?> ObterUltimaPorUsuarioAsync(
        int usuarioId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Transacao>> ListarPorUsuarioAsync(
        int usuarioId,
        CancellationToken cancellationToken = default);
}