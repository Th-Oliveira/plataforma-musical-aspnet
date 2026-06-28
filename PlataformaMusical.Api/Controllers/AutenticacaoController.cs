using Microsoft.AspNetCore.Mvc;
using PlataformaMusical.Aplicacao.Interfaces.Servicos;
using PlataformaMusical.Aplicacao.Modelos.Usuarios;

namespace PlataformaMusical.Api.Controllers;

[ApiController]
[Route("api/autenticacao")]
public sealed class AutenticacaoController : ControllerBase
{
    private readonly IServicoDeAutenticacao
        _servicoDeAutenticacao;

    public AutenticacaoController(
        IServicoDeAutenticacao servicoDeAutenticacao)
    {
        _servicoDeAutenticacao =
            servicoDeAutenticacao;
    }

    [HttpPost("login")]
    [ProducesResponseType(
        typeof(UsuarioAutenticadoResposta),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UsuarioAutenticadoResposta>>
        RealizarLoginAsync(
            [FromBody] RealizarLoginEntrada entrada,
            CancellationToken cancellationToken)
    {
        UsuarioAutenticadoResposta resposta =
            await _servicoDeAutenticacao
                .RealizarLoginAsync(
                    entrada,
                    cancellationToken);

        return Ok(resposta);
    }
}