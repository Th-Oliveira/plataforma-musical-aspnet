using Microsoft.AspNetCore.Mvc;
using PlataformaMusical.Aplicacao.Interfaces.Servicos;
using PlataformaMusical.Aplicacao.Modelos.Catalogo;

namespace PlataformaMusical.Api.Controllers;

[ApiController]
[Route("api/catalogo")]
public sealed class CatalogoController : ControllerBase
{
    private readonly IServicoDeCatalogo
        _servicoDeCatalogo;

    public CatalogoController(
        IServicoDeCatalogo servicoDeCatalogo)
    {
        _servicoDeCatalogo =
            servicoDeCatalogo;
    }

    [HttpGet("bandas")]
    [ProducesResponseType(
        typeof(IReadOnlyList<BandaResposta>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<
        IReadOnlyList<BandaResposta>>> ListarBandasAsync(
            CancellationToken cancellationToken)
    {
        IReadOnlyList<BandaResposta> bandas =
            await _servicoDeCatalogo
                .ListarBandasAsync(
                    cancellationToken);

        return Ok(bandas);
    }

    [HttpGet("bandas/{bandaId:int}")]
    [ProducesResponseType(
        typeof(BandaResposta),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BandaResposta>>
        ObterBandaAsync(
            [FromRoute] int bandaId,
            CancellationToken cancellationToken)
    {
        BandaResposta banda =
            await _servicoDeCatalogo
                .ObterBandaAsync(
                    bandaId,
                    cancellationToken);

        return Ok(banda);
    }

    [HttpGet("bandas/{bandaId:int}/albuns")]
    [ProducesResponseType(
        typeof(IReadOnlyList<AlbumResposta>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<
        IReadOnlyList<AlbumResposta>>>
        ListarAlbunsPorBandaAsync(
            [FromRoute] int bandaId,
            CancellationToken cancellationToken)
    {
        IReadOnlyList<AlbumResposta> albuns =
            await _servicoDeCatalogo
                .ListarAlbunsPorBandaAsync(
                    bandaId,
                    cancellationToken);

        return Ok(albuns);
    }

    [HttpGet("albuns/{albumId:int}")]
    [ProducesResponseType(
        typeof(AlbumResposta),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AlbumResposta>>
        ObterAlbumAsync(
            [FromRoute] int albumId,
            CancellationToken cancellationToken)
    {
        AlbumResposta album =
            await _servicoDeCatalogo
                .ObterAlbumAsync(
                    albumId,
                    cancellationToken);

        return Ok(album);
    }

    [HttpGet("albuns/{albumId:int}/musicas")]
    [ProducesResponseType(
        typeof(IReadOnlyList<MusicaResposta>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<
        IReadOnlyList<MusicaResposta>>>
        ListarMusicasPorAlbumAsync(
            [FromRoute] int albumId,
            CancellationToken cancellationToken)
    {
        IReadOnlyList<MusicaResposta> musicas =
            await _servicoDeCatalogo
                .ListarMusicasPorAlbumAsync(
                    albumId,
                    cancellationToken);

        return Ok(musicas);
    }

    [HttpGet("musicas")]
    [ProducesResponseType(
        typeof(IReadOnlyList<MusicaResposta>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<
        IReadOnlyList<MusicaResposta>>> ListarMusicasAsync(
            CancellationToken cancellationToken)
    {
        IReadOnlyList<MusicaResposta> musicas =
            await _servicoDeCatalogo
                .ListarMusicasAsync(
                    cancellationToken);

        return Ok(musicas);
    }

    [HttpGet("musicas/{musicaId:int}")]
    [ProducesResponseType(
        typeof(MusicaResposta),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<MusicaResposta>>
        ObterMusicaAsync(
            [FromRoute] int musicaId,
            CancellationToken cancellationToken)
    {
        MusicaResposta musica =
            await _servicoDeCatalogo
                .ObterMusicaAsync(
                    musicaId,
                    cancellationToken);

        return Ok(musica);
    }

    [HttpGet("busca")]
    [ProducesResponseType(
        typeof(ResultadoBuscaResposta),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ResultadoBuscaResposta>>
        BuscarAsync(
            [FromQuery] string? termo,
            CancellationToken cancellationToken,
            [FromQuery] int limite = 10)
    {
        ResultadoBuscaResposta resultado =
            await _servicoDeCatalogo
                .BuscarAsync(
                    termo,
                    limite,
                    cancellationToken);

        return Ok(resultado);
    }
}