using Microsoft.AspNetCore.Mvc;
using PlataformaMusical.Aplicacao.Interfaces.Servicos;
using PlataformaMusical.Aplicacao.Modelos.Planos;

namespace PlataformaMusical.Api.Controllers;

[ApiController]
[Route("api/planos")]
public sealed class PlanosController : ControllerBase
{
    private readonly IServicoDePlanos
        _servicoDePlanos;

    public PlanosController(
        IServicoDePlanos servicoDePlanos)
    {
        _servicoDePlanos =
            servicoDePlanos;
    }

    [HttpGet]
    [ProducesResponseType(
        typeof(IReadOnlyList<PlanoResposta>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<
        IReadOnlyList<PlanoResposta>>> ListarAsync(
            CancellationToken cancellationToken)
    {
        IReadOnlyList<PlanoResposta> planos =
            await _servicoDePlanos
                .ListarAtivosAsync(
                    cancellationToken);

        return Ok(planos);
    }
}