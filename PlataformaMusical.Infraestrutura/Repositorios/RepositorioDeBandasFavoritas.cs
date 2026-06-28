using Microsoft.EntityFrameworkCore;
using PlataformaMusical.Dominio.Entidades;
using PlataformaMusical.Dominio.Interfaces.Repositorios;
using PlataformaMusical.Infraestrutura.Dados;

namespace PlataformaMusical.Infraestrutura.Repositorios;

public sealed class RepositorioDeBandasFavoritas
    : IRepositorioDeBandasFavoritas
{
    private readonly ContextoPlataformaMusical _contexto;

    public RepositorioDeBandasFavoritas(
        ContextoPlataformaMusical contexto)
    {
        _contexto = contexto;
    }

    public async Task AdicionarAsync(
        BandaFavorita bandaFavorita,
        CancellationToken cancellationToken = default)
    {
        await _contexto.BandasFavoritas.AddAsync(
            bandaFavorita,
            cancellationToken);
    }

    public Task<BandaFavorita?> ObterAsync(
        int usuarioId,
        int bandaId,
        CancellationToken cancellationToken = default)
    {
        return _contexto
            .BandasFavoritas
            .SingleOrDefaultAsync(
                bandaFavorita =>
                    bandaFavorita.UsuarioId == usuarioId &&
                    bandaFavorita.BandaId == bandaId,
                cancellationToken);
    }

    public Task<bool> ExisteAsync(
        int usuarioId,
        int bandaId,
        CancellationToken cancellationToken = default)
    {
        return _contexto
            .BandasFavoritas
            .AsNoTracking()
            .AnyAsync(
                bandaFavorita =>
                    bandaFavorita.UsuarioId == usuarioId &&
                    bandaFavorita.BandaId == bandaId,
                cancellationToken);
    }

    public async Task<IReadOnlyList<Banda>>
        ListarBandasPorUsuarioAsync(
            int usuarioId,
            CancellationToken cancellationToken = default)
    {
        return await (
            from bandaFavorita in
                _contexto.BandasFavoritas.AsNoTracking()
            join banda in
                _contexto.Bandas.AsNoTracking()
                on bandaFavorita.BandaId equals banda.Id
            where bandaFavorita.UsuarioId == usuarioId
            orderby
                bandaFavorita.DataFavoritacao descending,
                banda.Nome,
                banda.Id
            select banda
        ).ToListAsync(cancellationToken);
    }

    public void Remover(
        BandaFavorita bandaFavorita)
    {
        _contexto.BandasFavoritas.Remove(
            bandaFavorita);
    }
}