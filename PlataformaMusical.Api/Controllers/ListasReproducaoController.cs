using Microsoft.AspNetCore.Mvc;
using PlataformaMusical.Aplicacao.Interfaces.Servicos;
using PlataformaMusical.Aplicacao.Modelos.ListasReproducao;

namespace PlataformaMusical.Api.Controllers;

[ApiController]
[Route("api/usuarios/{usuarioId:int}/listas-reproducao")]
public sealed class ListasReproducaoController : ControllerBase
{
    private readonly IServicoDeListasReproducao
        _servicoDeListasReproducao;

    public ListasReproducaoController(
        IServicoDeListasReproducao servicoDeListasReproducao)
    {
        _servicoDeListasReproducao =
            servicoDeListasReproducao;
    }

    [HttpPost]
    [ProducesResponseType(
        typeof(ListaReproducaoResumoResposta),
        StatusCodes.Status201Created)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ListaReproducaoResumoResposta>>
        CriarAsync(
            [FromRoute] int usuarioId,
            [FromBody] CriarListaReproducaoEntrada entrada,
            CancellationToken cancellationToken)
    {
        ListaReproducaoResumoResposta resposta =
            await _servicoDeListasReproducao
                .CriarAsync(
                    usuarioId,
                    entrada,
                    cancellationToken);

        return CreatedAtRoute(
            "ObterListaReproducao",
            new
            {
                usuarioId,
                listaReproducaoId = resposta.Id
            },
            resposta);
    }

    [HttpGet]
    [ProducesResponseType(
        typeof(IReadOnlyList<ListaReproducaoResumoResposta>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<
        IReadOnlyList<ListaReproducaoResumoResposta>>>
        ListarAsync(
            [FromRoute] int usuarioId,
            CancellationToken cancellationToken)
    {
        IReadOnlyList<ListaReproducaoResumoResposta> listas =
            await _servicoDeListasReproducao
                .ListarPorUsuarioAsync(
                    usuarioId,
                    cancellationToken);

        return Ok(listas);
    }

    [HttpGet(
        "{listaReproducaoId:int}",
        Name = "ObterListaReproducao")]
    [ProducesResponseType(
        typeof(ListaReproducaoDetalhadaResposta),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ListaReproducaoDetalhadaResposta>>
        ObterAsync(
            [FromRoute] int usuarioId,
            [FromRoute] int listaReproducaoId,
            CancellationToken cancellationToken)
    {
        ListaReproducaoDetalhadaResposta resposta =
            await _servicoDeListasReproducao
                .ObterAsync(
                    usuarioId,
                    listaReproducaoId,
                    cancellationToken);

        return Ok(resposta);
    }

    [HttpPost(
        "{listaReproducaoId:int}/musicas/{musicaId:int}")]
    [ProducesResponseType(
        typeof(MusicaAdicionadaListaResposta),
        StatusCodes.Status201Created)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<MusicaAdicionadaListaResposta>>
        AdicionarMusicaAsync(
            [FromRoute] int usuarioId,
            [FromRoute] int listaReproducaoId,
            [FromRoute] int musicaId,
            CancellationToken cancellationToken)
    {
        MusicaAdicionadaListaResposta resposta =
            await _servicoDeListasReproducao
                .AdicionarMusicaAsync(
                    usuarioId,
                    listaReproducaoId,
                    musicaId,
                    cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            resposta);
    }

    [HttpDelete(
        "{listaReproducaoId:int}/musicas/{musicaId:int}")]
    [ProducesResponseType(
        StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> RemoverMusicaAsync(
        [FromRoute] int usuarioId,
        [FromRoute] int listaReproducaoId,
        [FromRoute] int musicaId,
        CancellationToken cancellationToken)
    {
        await _servicoDeListasReproducao
            .RemoverMusicaAsync(
                usuarioId,
                listaReproducaoId,
                musicaId,
                cancellationToken);

        return NoContent();
    }
}