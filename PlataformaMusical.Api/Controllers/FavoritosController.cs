using Microsoft.AspNetCore.Mvc;
using PlataformaMusical.Aplicacao.Interfaces.Servicos;
using PlataformaMusical.Aplicacao.Modelos.Catalogo;
using PlataformaMusical.Aplicacao.Modelos.Favoritos;

namespace PlataformaMusical.Api.Controllers;

[ApiController]
[Route("api/usuarios/{usuarioId:int}/favoritos")]
public sealed class FavoritosController : ControllerBase
{
    private readonly IServicoDeFavoritos
        _servicoDeFavoritos;

    public FavoritosController(
        IServicoDeFavoritos servicoDeFavoritos)
    {
        _servicoDeFavoritos =
            servicoDeFavoritos;
    }

    [HttpGet("musicas")]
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
        ListarMusicasFavoritasAsync(
            [FromRoute] int usuarioId,
            CancellationToken cancellationToken)
    {
        IReadOnlyList<MusicaResposta> musicas =
            await _servicoDeFavoritos
                .ListarMusicasFavoritasAsync(
                    usuarioId,
                    cancellationToken);

        return Ok(musicas);
    }

    [HttpPost("musicas/{musicaId:int}")]
    [ProducesResponseType(
        typeof(MusicaFavoritadaResposta),
        StatusCodes.Status201Created)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<MusicaFavoritadaResposta>>
        FavoritarMusicaAsync(
            [FromRoute] int usuarioId,
            [FromRoute] int musicaId,
            CancellationToken cancellationToken)
    {
        MusicaFavoritadaResposta resposta =
            await _servicoDeFavoritos
                .FavoritarMusicaAsync(
                    usuarioId,
                    musicaId,
                    cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            resposta);
    }

    [HttpDelete("musicas/{musicaId:int}")]
    [ProducesResponseType(
        StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult>
        RemoverMusicaFavoritaAsync(
            [FromRoute] int usuarioId,
            [FromRoute] int musicaId,
            CancellationToken cancellationToken)
    {
        await _servicoDeFavoritos
            .RemoverMusicaFavoritaAsync(
                usuarioId,
                musicaId,
                cancellationToken);

        return NoContent();
    }

    [HttpGet("bandas")]
    [ProducesResponseType(
        typeof(IReadOnlyList<BandaResposta>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<
        IReadOnlyList<BandaResposta>>>
        ListarBandasFavoritasAsync(
            [FromRoute] int usuarioId,
            CancellationToken cancellationToken)
    {
        IReadOnlyList<BandaResposta> bandas =
            await _servicoDeFavoritos
                .ListarBandasFavoritasAsync(
                    usuarioId,
                    cancellationToken);

        return Ok(bandas);
    }

    [HttpPost("bandas/{bandaId:int}")]
    [ProducesResponseType(
        typeof(BandaFavoritadaResposta),
        StatusCodes.Status201Created)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<BandaFavoritadaResposta>>
        FavoritarBandaAsync(
            [FromRoute] int usuarioId,
            [FromRoute] int bandaId,
            CancellationToken cancellationToken)
    {
        BandaFavoritadaResposta resposta =
            await _servicoDeFavoritos
                .FavoritarBandaAsync(
                    usuarioId,
                    bandaId,
                    cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            resposta);
    }

    [HttpDelete("bandas/{bandaId:int}")]
    [ProducesResponseType(
        StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult>
        RemoverBandaFavoritaAsync(
            [FromRoute] int usuarioId,
            [FromRoute] int bandaId,
            CancellationToken cancellationToken)
    {
        await _servicoDeFavoritos
            .RemoverBandaFavoritaAsync(
                usuarioId,
                bandaId,
                cancellationToken);

        return NoContent();
    }
}