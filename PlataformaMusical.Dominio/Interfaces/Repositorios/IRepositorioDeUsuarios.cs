using PlataformaMusical.Dominio.Entidades;

namespace PlataformaMusical.Dominio.Interfaces.Repositorios;

public interface IRepositorioDeUsuarios
{
    Task AdicionarAsync(
        Usuario usuario,
        CancellationToken cancellationToken = default);

    Task<Usuario?> ObterPorIdAsync(
        int usuarioId,
        CancellationToken cancellationToken = default);

    Task<Usuario?> ObterPorEmailAsync(
        string email,
        CancellationToken cancellationToken = default);

    Task<bool> EmailJaCadastradoAsync(
        string email,
        CancellationToken cancellationToken = default);
}