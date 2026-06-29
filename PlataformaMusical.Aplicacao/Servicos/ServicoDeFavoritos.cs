using PlataformaMusical.Aplicacao.Excecoes;
using PlataformaMusical.Aplicacao.Interfaces.Servicos;
using PlataformaMusical.Aplicacao.Modelos.Catalogo;
using PlataformaMusical.Aplicacao.Modelos.Favoritos;
using PlataformaMusical.Dominio.Entidades;
using PlataformaMusical.Dominio.Interfaces;
using PlataformaMusical.Dominio.Interfaces.Repositorios;

namespace PlataformaMusical.Aplicacao.Servicos;

public sealed class ServicoDeFavoritos
    : IServicoDeFavoritos
{
    private readonly IRepositorioDeUsuarios
        _repositorioDeUsuarios;

    private readonly IRepositorioDeMusicas
        _repositorioDeMusicas;

    private readonly IRepositorioDeBandas
        _repositorioDeBandas;

    private readonly IRepositorioDeAlbuns
        _repositorioDeAlbuns;

    private readonly IRepositorioDeMusicasFavoritas
        _repositorioDeMusicasFavoritas;

    private readonly IRepositorioDeBandasFavoritas
        _repositorioDeBandasFavoritas;

    private readonly IUnidadeDeTrabalho
        _unidadeDeTrabalho;

    public ServicoDeFavoritos(
        IRepositorioDeUsuarios repositorioDeUsuarios,
        IRepositorioDeMusicas repositorioDeMusicas,
        IRepositorioDeBandas repositorioDeBandas,
        IRepositorioDeAlbuns repositorioDeAlbuns,
        IRepositorioDeMusicasFavoritas
            repositorioDeMusicasFavoritas,
        IRepositorioDeBandasFavoritas
            repositorioDeBandasFavoritas,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _repositorioDeUsuarios =
            repositorioDeUsuarios;

        _repositorioDeMusicas =
            repositorioDeMusicas;

        _repositorioDeBandas =
            repositorioDeBandas;

        _repositorioDeAlbuns =
            repositorioDeAlbuns;

        _repositorioDeMusicasFavoritas =
            repositorioDeMusicasFavoritas;

        _repositorioDeBandasFavoritas =
            repositorioDeBandasFavoritas;

        _unidadeDeTrabalho =
            unidadeDeTrabalho;
    }

    public async Task<MusicaFavoritadaResposta>
        FavoritarMusicaAsync(
            int usuarioId,
            int musicaId,
            CancellationToken cancellationToken = default)
    {
        Usuario usuario =
            await ObterUsuarioAsync(
                usuarioId,
                cancellationToken);

        Musica musica =
            await ObterMusicaAsync(
                musicaId,
                cancellationToken);

        bool jaEstaFavoritada =
            await _repositorioDeMusicasFavoritas
                .ExisteAsync(
                    usuario.Id,
                    musica.Id,
                    cancellationToken);

        if (jaEstaFavoritada)
        {
            throw new ExcecaoDeAplicacao(
                "A música já está nos favoritos do usuário.");
        }

        var musicaFavorita = new MusicaFavorita(
            usuario.Id,
            musica.Id);

        await _repositorioDeMusicasFavoritas
            .AdicionarAsync(
                musicaFavorita,
                cancellationToken);

        await _unidadeDeTrabalho
            .SalvarAlteracoesAsync(
                cancellationToken);

        return new MusicaFavoritadaResposta(
            usuario.Id,
            musica.Id,
            "A música foi adicionada aos favoritos.");
    }

    public async Task RemoverMusicaFavoritaAsync(
        int usuarioId,
        int musicaId,
        CancellationToken cancellationToken = default)
    {
        Usuario usuario =
            await ObterUsuarioAsync(
                usuarioId,
                cancellationToken);

        ValidarIdentificador(
            musicaId,
            "música");

        MusicaFavorita? musicaFavorita =
            await _repositorioDeMusicasFavoritas
                .ObterAsync(
                    usuario.Id,
                    musicaId,
                    cancellationToken);

        if (musicaFavorita is null)
        {
            throw new ExcecaoDeAplicacao(
                "A música não está nos favoritos do usuário.");
        }

        _repositorioDeMusicasFavoritas.Remover(
            musicaFavorita);

        await _unidadeDeTrabalho
            .SalvarAlteracoesAsync(
                cancellationToken);
    }

    public async Task<IReadOnlyList<MusicaResposta>>
        ListarMusicasFavoritasAsync(
            int usuarioId,
            CancellationToken cancellationToken = default)
    {
        Usuario usuario =
            await ObterUsuarioAsync(
                usuarioId,
                cancellationToken);

        IReadOnlyList<Musica> musicas =
            await _repositorioDeMusicasFavoritas
                .ListarMusicasPorUsuarioAsync(
                    usuario.Id,
                    cancellationToken);

        return await MapearMusicasAsync(
            musicas,
            cancellationToken);
    }

    public async Task<BandaFavoritadaResposta>
        FavoritarBandaAsync(
            int usuarioId,
            int bandaId,
            CancellationToken cancellationToken = default)
    {
        Usuario usuario =
            await ObterUsuarioAsync(
                usuarioId,
                cancellationToken);

        Banda banda =
            await ObterBandaAsync(
                bandaId,
                cancellationToken);

        bool jaEstaFavoritada =
            await _repositorioDeBandasFavoritas
                .ExisteAsync(
                    usuario.Id,
                    banda.Id,
                    cancellationToken);

        if (jaEstaFavoritada)
        {
            throw new ExcecaoDeAplicacao(
                "A banda já está nos favoritos do usuário.");
        }

        var bandaFavorita = new BandaFavorita(
            usuario.Id,
            banda.Id);

        await _repositorioDeBandasFavoritas
            .AdicionarAsync(
                bandaFavorita,
                cancellationToken);

        await _unidadeDeTrabalho
            .SalvarAlteracoesAsync(
                cancellationToken);

        return new BandaFavoritadaResposta(
            usuario.Id,
            banda.Id,
            "A banda foi adicionada aos favoritos.");
    }

    public async Task RemoverBandaFavoritaAsync(
        int usuarioId,
        int bandaId,
        CancellationToken cancellationToken = default)
    {
        Usuario usuario =
            await ObterUsuarioAsync(
                usuarioId,
                cancellationToken);

        ValidarIdentificador(
            bandaId,
            "banda");

        BandaFavorita? bandaFavorita =
            await _repositorioDeBandasFavoritas
                .ObterAsync(
                    usuario.Id,
                    bandaId,
                    cancellationToken);

        if (bandaFavorita is null)
        {
            throw new ExcecaoDeAplicacao(
                "A banda não está nos favoritos do usuário.");
        }

        _repositorioDeBandasFavoritas.Remover(
            bandaFavorita);

        await _unidadeDeTrabalho
            .SalvarAlteracoesAsync(
                cancellationToken);
    }

    public async Task<IReadOnlyList<BandaResposta>>
        ListarBandasFavoritasAsync(
            int usuarioId,
            CancellationToken cancellationToken = default)
    {
        Usuario usuario =
            await ObterUsuarioAsync(
                usuarioId,
                cancellationToken);

        IReadOnlyList<Banda> bandas =
            await _repositorioDeBandasFavoritas
                .ListarBandasPorUsuarioAsync(
                    usuario.Id,
                    cancellationToken);

        return bandas
            .Select(MapearBanda)
            .ToList();
    }

    private async Task<Usuario> ObterUsuarioAsync(
        int usuarioId,
        CancellationToken cancellationToken)
    {
        ValidarIdentificador(
            usuarioId,
            "usuário");

        Usuario? usuario =
            await _repositorioDeUsuarios
                .ObterPorIdAsync(
                    usuarioId,
                    cancellationToken);

        if (usuario is null)
        {
            throw new ExcecaoDeAplicacao(
                "O usuário informado não foi encontrado.");
        }

        return usuario;
    }

    private async Task<Musica> ObterMusicaAsync(
        int musicaId,
        CancellationToken cancellationToken)
    {
        ValidarIdentificador(
            musicaId,
            "música");

        Musica? musica =
            await _repositorioDeMusicas
                .ObterPorIdAsync(
                    musicaId,
                    cancellationToken);

        if (musica is null)
        {
            throw new ExcecaoDeAplicacao(
                "A música informada não foi encontrada.");
        }

        return musica;
    }

    private async Task<Banda> ObterBandaAsync(
        int bandaId,
        CancellationToken cancellationToken)
    {
        ValidarIdentificador(
            bandaId,
            "banda");

        Banda? banda =
            await _repositorioDeBandas
                .ObterPorIdAsync(
                    bandaId,
                    cancellationToken);

        if (banda is null)
        {
            throw new ExcecaoDeAplicacao(
                "A banda informada não foi encontrada.");
        }

        return banda;
    }

    private async Task<Album> ObterAlbumAsync(
        int albumId,
        CancellationToken cancellationToken)
    {
        Album? album =
            await _repositorioDeAlbuns
                .ObterPorIdAsync(
                    albumId,
                    cancellationToken);

        if (album is null)
        {
            throw new ExcecaoDeAplicacao(
                "O álbum associado à música não foi encontrado.");
        }

        return album;
    }

    private async Task<IReadOnlyList<MusicaResposta>>
        MapearMusicasAsync(
            IReadOnlyList<Musica> musicas,
            CancellationToken cancellationToken)
    {
        var albuns =
            new Dictionary<int, Album>();

        var bandas =
            new Dictionary<int, Banda>();

        foreach (int albumId in musicas
            .Select(musica => musica.AlbumId)
            .Distinct())
        {
            Album album =
                await ObterAlbumAsync(
                    albumId,
                    cancellationToken);

            albuns[album.Id] = album;

            if (!bandas.ContainsKey(album.BandaId))
            {
                Banda banda =
                    await ObterBandaAsync(
                        album.BandaId,
                        cancellationToken);

                bandas[banda.Id] = banda;
            }
        }

        return musicas
            .Select(
                musica =>
                {
                    Album album =
                        albuns[musica.AlbumId];

                    Banda banda =
                        bandas[album.BandaId];

                    return MapearMusica(
                        musica,
                        album,
                        banda);
                })
            .ToList();
    }

    private static BandaResposta MapearBanda(
        Banda banda)
    {
        return new BandaResposta(
            banda.Id,
            banda.Nome,
            banda.Descricao,
            banda.CaminhoImagem);
    }

    private static MusicaResposta MapearMusica(
        Musica musica,
        Album album,
        Banda banda)
    {
        return new MusicaResposta(
            musica.Id,
            album.Id,
            album.Titulo,
            banda.Id,
            banda.Nome,
            musica.Titulo,
            musica.DuracaoEmSegundos,
            FormatarDuracao(
                musica.DuracaoEmSegundos),
            musica.CaminhoArquivo,
            album.CaminhoCapa);
    }

    private static string FormatarDuracao(
        int duracaoEmSegundos)
    {
        TimeSpan duracao =
            TimeSpan.FromSeconds(
                duracaoEmSegundos);

        return duracao.TotalHours >= 1
            ? duracao.ToString(@"h\:mm\:ss")
            : duracao.ToString(@"m\:ss");
    }

    private static void ValidarIdentificador(
        int identificador,
        string nomeEntidade)
    {
        if (identificador <= 0)
        {
            throw new ExcecaoDeAplicacao(
                $"O identificador do(a) {nomeEntidade} é inválido.");
        }
    }
}