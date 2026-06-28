using Microsoft.EntityFrameworkCore;
using PlataformaMusical.Dominio.Entidades;
using PlataformaMusical.Dominio.Interfaces.Repositorios;
using PlataformaMusical.Infraestrutura.Dados;

namespace PlataformaMusical.Infraestrutura.Repositorios;

public sealed class RepositorioDeUsuarios
    : IRepositorioDeUsuarios
{
    private readonly ContextoPlataformaMusical _contexto;

    public RepositorioDeUsuarios(
        ContextoPlataformaMusical contexto)
    {
        _contexto = contexto;
    }

    public async Task AdicionarAsync(
        Usuario usuario,
        CancellationToken cancellationToken = default)
    {
        await _contexto.Usuarios.AddAsync(
            usuario,
            cancellationToken);
    }

    public Task<Usuario?> ObterPorIdAsync(
        int usuarioId,
        CancellationToken cancellationToken = default)
    {
        return _contexto
            .Usuarios
            .AsNoTracking()
            .SingleOrDefaultAsync(
                usuario => usuario.Id == usuarioId,
                cancellationToken);
    }

    public Task<Usuario?> ObterPorEmailAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return Task.FromResult<Usuario?>(null);
        }

        string emailNormalizado = email
            .Trim()
            .ToLowerInvariant();

        return _contexto
            .Usuarios
            .AsNoTracking()
            .SingleOrDefaultAsync(
                usuario =>
                    usuario.Email == emailNormalizado,
                cancellationToken);
    }

    public Task<bool> EmailJaCadastradoAsync(
        string email,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return Task.FromResult(false);
        }

        string emailNormalizado = email
            .Trim()
            .ToLowerInvariant();

        return _contexto
            .Usuarios
            .AsNoTracking()
            .AnyAsync(
                usuario =>
                    usuario.Email == emailNormalizado,
                cancellationToken);
    }
}