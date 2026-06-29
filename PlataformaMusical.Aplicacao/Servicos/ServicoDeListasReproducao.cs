using PlataformaMusical.Aplicacao.Excecoes;
using PlataformaMusical.Aplicacao.Interfaces.Servicos;
using PlataformaMusical.Aplicacao.Modelos.Catalogo;
using PlataformaMusical.Aplicacao.Modelos.ListasReproducao;
using PlataformaMusical.Dominio.Entidades;
using PlataformaMusical.Dominio.Interfaces;
using PlataformaMusical.Dominio.Interfaces.Repositorios;

namespace PlataformaMusical.Aplicacao.Servicos;

public sealed class ServicoDeListasReproducao
    : IServicoDeListasReproducao
{
    private readonly IRepositorioDeUsuarios
        _repositorioDeUsuarios;

    private readonly IRepositorioDeListasReproducao
        _repositorioDeListasReproducao;

    private readonly IRepositorioDeItensListaReproducao
        _repositorioDeItensListaReproducao;

    private readonly IRepositorioDeMusicas
        _repositorioDeMusicas;

    private readonly IRepositorioDeAlbuns
        _repositorioDeAlbuns;

    private readonly IRepositorioDeBandas
        _repositorioDeBandas;

    private readonly IUnidadeDeTrabalho
        _unidadeDeTrabalho;

    public ServicoDeListasReproducao(
        IRepositorioDeUsuarios repositorioDeUsuarios,
        IRepositorioDeListasReproducao
            repositorioDeListasReproducao,
        IRepositorioDeItensListaReproducao
            repositorioDeItensListaReproducao,
        IRepositorioDeMusicas repositorioDeMusicas,
        IRepositorioDeAlbuns repositorioDeAlbuns,
        IRepositorioDeBandas repositorioDeBandas,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _repositorioDeUsuarios =
            repositorioDeUsuarios;

        _repositorioDeListasReproducao =
            repositorioDeListasReproducao;

        _repositorioDeItensListaReproducao =
            repositorioDeItensListaReproducao;

        _repositorioDeMusicas =
            repositorioDeMusicas;

        _repositorioDeAlbuns =
            repositorioDeAlbuns;

        _repositorioDeBandas =
            repositorioDeBandas;

        _unidadeDeTrabalho =
            unidadeDeTrabalho;
    }

    public async Task<ListaReproducaoResumoResposta>
        CriarAsync(
            int usuarioId,
            CriarListaReproducaoEntrada entrada,
            CancellationToken cancellationToken = default)
    {
        Usuario usuario =
            await ObterUsuarioAsync(
                usuarioId,
                cancellationToken);

        if (entrada is null)
        {
            throw new ExcecaoDeAplicacao(
                "Os dados da lista de reprodução são obrigatórios.");
        }

        var listaReproducao =
            new ListaReproducao(
                usuario.Id,
                entrada.Nome,
                entrada.Descricao);

        await _repositorioDeListasReproducao
            .AdicionarAsync(
                listaReproducao,
                cancellationToken);

        await _unidadeDeTrabalho
            .SalvarAlteracoesAsync(
                cancellationToken);

        return MapearResumo(
            listaReproducao,
            0);
    }

    public async Task<
        IReadOnlyList<ListaReproducaoResumoResposta>>
        ListarPorUsuarioAsync(
            int usuarioId,
            CancellationToken cancellationToken = default)
    {
        Usuario usuario =
            await ObterUsuarioAsync(
                usuarioId,
                cancellationToken);

        IReadOnlyList<ListaReproducao> listas =
            await _repositorioDeListasReproducao
                .ListarPorUsuarioAsync(
                    usuario.Id,
                    cancellationToken);

        var respostas =
            new List<ListaReproducaoResumoResposta>();

        foreach (ListaReproducao lista in listas)
        {
            int quantidadeMusicas =
                await _repositorioDeItensListaReproducao
                    .ContarPorListaAsync(
                        lista.Id,
                        cancellationToken);

            respostas.Add(
                MapearResumo(
                    lista,
                    quantidadeMusicas));
        }

        return respostas;
    }

    public async Task<ListaReproducaoDetalhadaResposta>
        ObterAsync(
            int usuarioId,
            int listaReproducaoId,
            CancellationToken cancellationToken = default)
    {
        Usuario usuario =
            await ObterUsuarioAsync(
                usuarioId,
                cancellationToken);

        ListaReproducao lista =
            await ObterListaDoUsuarioAsync(
                usuario.Id,
                listaReproducaoId,
                cancellationToken);

        IReadOnlyList<Musica> musicas =
            await _repositorioDeItensListaReproducao
                .ListarMusicasPorListaAsync(
                    lista.Id,
                    cancellationToken);

        IReadOnlyList<MusicaResposta> musicasResposta =
            await MapearMusicasAsync(
                musicas,
                cancellationToken);

        return new ListaReproducaoDetalhadaResposta(
            lista.Id,
            lista.UsuarioId,
            lista.Nome,
            lista.Descricao,
            lista.DataCriacao,
            musicasResposta.Count,
            musicasResposta);
    }

    public async Task<MusicaAdicionadaListaResposta>
        AdicionarMusicaAsync(
            int usuarioId,
            int listaReproducaoId,
            int musicaId,
            CancellationToken cancellationToken = default)
    {
        Usuario usuario =
            await ObterUsuarioAsync(
                usuarioId,
                cancellationToken);

        ListaReproducao lista =
            await ObterListaDoUsuarioAsync(
                usuario.Id,
                listaReproducaoId,
                cancellationToken);

        Musica musica =
            await ObterMusicaAsync(
                musicaId,
                cancellationToken);

        bool musicaJaAdicionada =
            await _repositorioDeItensListaReproducao
                .ExisteAsync(
                    lista.Id,
                    musica.Id,
                    cancellationToken);

        if (musicaJaAdicionada)
        {
            throw new ExcecaoDeAplicacao(
                "A música já está na lista de reprodução.");
        }

        var itemListaReproducao =
            new ItemListaReproducao(
                lista.Id,
                musica.Id);

        await _repositorioDeItensListaReproducao
            .AdicionarAsync(
                itemListaReproducao,
                cancellationToken);

        await _unidadeDeTrabalho
            .SalvarAlteracoesAsync(
                cancellationToken);

        return new MusicaAdicionadaListaResposta(
            lista.Id,
            musica.Id,
            "A música foi adicionada à lista de reprodução.");
    }

    public async Task RemoverMusicaAsync(
        int usuarioId,
        int listaReproducaoId,
        int musicaId,
        CancellationToken cancellationToken = default)
    {
        Usuario usuario =
            await ObterUsuarioAsync(
                usuarioId,
                cancellationToken);

        ListaReproducao lista =
            await ObterListaDoUsuarioAsync(
                usuario.Id,
                listaReproducaoId,
                cancellationToken);

        ValidarIdentificador(
            musicaId,
            "música");

        ItemListaReproducao? item =
            await _repositorioDeItensListaReproducao
                .ObterAsync(
                    lista.Id,
                    musicaId,
                    cancellationToken);

        if (item is null)
        {
            throw new ExcecaoDeAplicacao(
                "A música não está na lista de reprodução.");
        }

        _repositorioDeItensListaReproducao
            .Remover(item);

        await _unidadeDeTrabalho
            .SalvarAlteracoesAsync(
                cancellationToken);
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

    private async Task<ListaReproducao>
        ObterListaDoUsuarioAsync(
            int usuarioId,
            int listaReproducaoId,
            CancellationToken cancellationToken)
    {
        ValidarIdentificador(
            listaReproducaoId,
            "lista de reprodução");

        ListaReproducao? lista =
            await _repositorioDeListasReproducao
                .ObterPorIdEUsuarioAsync(
                    listaReproducaoId,
                    usuarioId,
                    cancellationToken);

        if (lista is null)
        {
            throw new ExcecaoDeAplicacao(
                "A lista de reprodução informada não foi encontrada para o usuário.");
        }

        return lista;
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

    private async Task<Banda> ObterBandaAsync(
        int bandaId,
        CancellationToken cancellationToken)
    {
        Banda? banda =
            await _repositorioDeBandas
                .ObterPorIdAsync(
                    bandaId,
                    cancellationToken);

        if (banda is null)
        {
            throw new ExcecaoDeAplicacao(
                "A banda associada ao álbum não foi encontrada.");
        }

        return banda;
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

    private static ListaReproducaoResumoResposta
        MapearResumo(
            ListaReproducao lista,
            int quantidadeMusicas)
    {
        return new ListaReproducaoResumoResposta(
            lista.Id,
            lista.UsuarioId,
            lista.Nome,
            lista.Descricao,
            lista.DataCriacao,
            quantidadeMusicas);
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
                $"O identificador de {nomeEntidade} é inválido.");
        }
    }
}