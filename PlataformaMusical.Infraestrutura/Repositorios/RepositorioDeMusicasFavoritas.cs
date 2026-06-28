using Microsoft.EntityFrameworkCore;
using PlataformaMusical.Dominio.Entidades;
using PlataformaMusical.Dominio.Interfaces.Repositorios;
using PlataformaMusical.Infraestrutura.Dados;

namespace PlataformaMusical.Infraestrutura.Repositorios;

public sealed class RepositorioDeMusicasFavoritas
    : IRepositorioDeMusicasFavoritas
{
    private readonly ContextoPlataformaMusical _contexto;

    public RepositorioDeMusicasFavoritas(
        ContextoPlataformaMusical contexto)
    {
        _contexto = contexto;
    }

    public async Task AdicionarAsync(
        MusicaFavorita musicaFavorita,
        CancellationToken cancellationToken = default)
    {
        await _contexto.MusicasFavoritas.AddAsync(
            musicaFavorita,
            cancellationToken);
    }

    public Task<MusicaFavorita?> ObterAsync(
        int usuarioId,
        int musicaId,
        CancellationToken cancellationToken = default)
    {
        return _contexto
            .MusicasFavoritas
            .SingleOrDefaultAsync(
                musicaFavorita =>
                    musicaFavorita.UsuarioId == usuarioId &&
                    musicaFavorita.MusicaId == musicaId,
                cancellationToken);
    }

    public Task<bool> ExisteAsync(
        int usuarioId,
        int musicaId,
        CancellationToken cancellationToken = default)
    {
        return _contexto
            .MusicasFavoritas
            .AsNoTracking()
            .AnyAsync(
                musicaFavorita =>
                    musicaFavorita.UsuarioId == usuarioId &&
                    musicaFavorita.MusicaId == musicaId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Musica>>
        ListarMusicasPorUsuarioAsync(
            int usuarioId,
            CancellationToken cancellationToken = default)
    {
        return await (
            from musicaFavorita in
                _contexto.MusicasFavoritas.AsNoTracking()
            join musica in
                _contexto.Musicas.AsNoTracking()
                on musicaFavorita.MusicaId equals musica.Id
            where musicaFavorita.UsuarioId == usuarioId
            orderby
                musicaFavorita.DataFavoritacao descending,
                musica.Titulo,
                musica.Id
            select musica
        ).ToListAsync(cancellationToken);
    }

    public void Remover(
        MusicaFavorita musicaFavorita)
    {
        _contexto.MusicasFavoritas.Remove(
            musicaFavorita);
    }
}