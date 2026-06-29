using PlataformaMusical.Aplicacao.Excecoes;
using PlataformaMusical.Aplicacao.Interfaces.Servicos;
using PlataformaMusical.Aplicacao.Modelos.Catalogo;
using PlataformaMusical.Dominio.Entidades;
using PlataformaMusical.Dominio.Interfaces.Repositorios;

namespace PlataformaMusical.Aplicacao.Servicos;

public sealed class ServicoDeCatalogo : IServicoDeCatalogo
{

    private const int LimiteMinimoDeBusca = 1;
    private const int LimiteMaximoDeBusca = 50;

    private readonly IRepositorioDeBandas
        _repositorioDeBandas;

    private readonly IRepositorioDeAlbuns
        _repositorioDeAlbuns;

    private readonly IRepositorioDeMusicas
        _repositorioDeMusicas;

    public ServicoDeCatalogo(
        IRepositorioDeBandas repositorioDeBandas,
        IRepositorioDeAlbuns repositorioDeAlbuns,
        IRepositorioDeMusicas repositorioDeMusicas)
    {
        _repositorioDeBandas =
            repositorioDeBandas;

        _repositorioDeAlbuns =
            repositorioDeAlbuns;

        _repositorioDeMusicas =
            repositorioDeMusicas;
    }

    public async Task<IReadOnlyList<BandaResposta>>
        ListarBandasAsync(
            CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Banda> bandas =
            await _repositorioDeBandas
                .ListarAsync(cancellationToken);

        return bandas
            .Select(MapearBanda)
            .ToList();
    }

    public async Task<BandaResposta> ObterBandaAsync(
        int bandaId,
        CancellationToken cancellationToken = default)
    {
        Banda banda =
            await ObterEntidadeBandaAsync(
                bandaId,
                cancellationToken);

        return MapearBanda(banda);
    }

    public async Task<IReadOnlyList<AlbumResposta>>
        ListarAlbunsPorBandaAsync(
            int bandaId,
            CancellationToken cancellationToken = default)
    {
        Banda banda =
            await ObterEntidadeBandaAsync(
                bandaId,
                cancellationToken);

        IReadOnlyList<Album> albuns =
            await _repositorioDeAlbuns
                .ListarPorBandaAsync(
                    bandaId,
                    cancellationToken);

        return albuns
            .Select(
                album => MapearAlbum(
                    album,
                    banda.Nome))
            .ToList();
    }

    public async Task<AlbumResposta> ObterAlbumAsync(
        int albumId,
        CancellationToken cancellationToken = default)
    {
        Album album =
            await ObterEntidadeAlbumAsync(
                albumId,
                cancellationToken);

        Banda banda =
            await ObterEntidadeBandaAsync(
                album.BandaId,
                cancellationToken);

        return MapearAlbum(
            album,
            banda.Nome);
    }

    public async Task<IReadOnlyList<MusicaResposta>>
        ListarMusicasAsync(
            CancellationToken cancellationToken = default)
    {
        IReadOnlyList<Musica> musicas =
            await _repositorioDeMusicas
                .ListarAsync(cancellationToken);

        return await MapearMusicasAsync(
            musicas,
            cancellationToken);
    }

    public async Task<IReadOnlyList<MusicaResposta>>
        ListarMusicasPorAlbumAsync(
            int albumId,
            CancellationToken cancellationToken = default)
    {
        Album album =
            await ObterEntidadeAlbumAsync(
                albumId,
                cancellationToken);

        Banda banda =
            await ObterEntidadeBandaAsync(
                album.BandaId,
                cancellationToken);

        IReadOnlyList<Musica> musicas =
            await _repositorioDeMusicas
                .ListarPorAlbumAsync(
                    albumId,
                    cancellationToken);

        return musicas
            .Select(
                musica => MapearMusica(
                    musica,
                    album,
                    banda))
            .ToList();
    }

    public async Task<MusicaResposta> ObterMusicaAsync(
        int musicaId,
        CancellationToken cancellationToken = default)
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

        Album album =
            await ObterEntidadeAlbumAsync(
                musica.AlbumId,
                cancellationToken);

        Banda banda =
            await ObterEntidadeBandaAsync(
                album.BandaId,
                cancellationToken);

        return MapearMusica(
            musica,
            album,
            banda);
    }

    public async Task<ResultadoBuscaResposta> BuscarAsync(
        string? termo,
        int limite,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(termo))
        {
            throw new ExcecaoDeAplicacao(
                "O termo da busca é obrigatório.");
        }

        if (limite < LimiteMinimoDeBusca ||
            limite > LimiteMaximoDeBusca)
        {
            throw new ExcecaoDeAplicacao(
                $"O limite da busca deve estar entre {LimiteMinimoDeBusca} e {LimiteMaximoDeBusca}.");
        }

        string termoNormalizado = termo.Trim();

        IReadOnlyList<Banda> bandas =
            await _repositorioDeBandas
                .BuscarPorNomeAsync(
                    termoNormalizado,
                    limite,
                    cancellationToken);

        IReadOnlyList<Musica> musicas =
            await _repositorioDeMusicas
                .BuscarPorTituloAsync(
                    termoNormalizado,
                    limite,
                    cancellationToken);

        IReadOnlyList<BandaResposta> bandasResposta =
            bandas
                .Select(MapearBanda)
                .ToList();

        IReadOnlyList<MusicaResposta> musicasResposta =
            await MapearMusicasAsync(
                musicas,
                cancellationToken);

        return new ResultadoBuscaResposta(
            termoNormalizado,
            bandasResposta,
            musicasResposta);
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
                await ObterEntidadeAlbumAsync(
                    albumId,
                    cancellationToken);

            albuns[album.Id] = album;

            if (!bandas.ContainsKey(album.BandaId))
            {
                Banda banda =
                    await ObterEntidadeBandaAsync(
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

    private async Task<Banda> ObterEntidadeBandaAsync(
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

    private async Task<Album> ObterEntidadeAlbumAsync(
        int albumId,
        CancellationToken cancellationToken)
    {
        ValidarIdentificador(
            albumId,
            "álbum");

        Album? album =
            await _repositorioDeAlbuns
                .ObterPorIdAsync(
                    albumId,
                    cancellationToken);

        if (album is null)
        {
            throw new ExcecaoDeAplicacao(
                "O álbum informado não foi encontrado.");
        }

        return album;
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

    private static AlbumResposta MapearAlbum(
        Album album,
        string nomeBanda)
    {
        return new AlbumResposta(
            album.Id,
            album.BandaId,
            nomeBanda,
            album.Titulo,
            album.AnoLancamento,
            album.CaminhoCapa);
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
                $"O identificador da {nomeEntidade} é inválido.");
        }
    }
}