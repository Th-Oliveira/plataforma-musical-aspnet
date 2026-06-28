using Microsoft.AspNetCore.Mvc;
using PlataformaMusical.Aplicacao.Interfaces.Servicos;
using PlataformaMusical.Aplicacao.Modelos.Assinaturas;

namespace PlataformaMusical.Api.Controllers;

[ApiController]
[Route("api/assinaturas")]
public sealed class AssinaturasController : ControllerBase
{
    private readonly IServicoDeContratacaoDePlano
        _servicoDeContratacaoDePlano;

    public AssinaturasController(
        IServicoDeContratacaoDePlano
            servicoDeContratacaoDePlano)
    {
        _servicoDeContratacaoDePlano =
            servicoDeContratacaoDePlano;
    }

    [HttpPost("contratar")]
    [ProducesResponseType(
        typeof(ContratacaoDePlanoResposta),
        StatusCodes.Status201Created)]
    [ProducesResponseType(
        typeof(ContratacaoDePlanoResposta),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<ContratacaoDePlanoResposta>>
        ContratarAsync(
            [FromBody] ContratarPlanoEntrada entrada,
            CancellationToken cancellationToken)
    {
        ContratacaoDePlanoResposta resposta =
            await _servicoDeContratacaoDePlano
                .ContratarAsync(
                    entrada,
                    cancellationToken);

        if (!resposta.Aprovada)
        {
            return Ok(resposta);
        }

        return StatusCode(
            StatusCodes.Status201Created,
            resposta);
    }
}