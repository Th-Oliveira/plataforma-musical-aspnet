using Microsoft.AspNetCore.Mvc;
using PlataformaMusical.Aplicacao.Interfaces.Servicos;
using PlataformaMusical.Aplicacao.Modelos.Usuarios;

namespace PlataformaMusical.Api.Controllers;

[ApiController]
[Route("api/usuarios")]
public sealed class UsuariosController : ControllerBase
{
    private readonly IServicoDeCadastroDeUsuario
        _servicoDeCadastroDeUsuario;

    public UsuariosController(
        IServicoDeCadastroDeUsuario
            servicoDeCadastroDeUsuario)
    {
        _servicoDeCadastroDeUsuario =
            servicoDeCadastroDeUsuario;
    }

    [HttpPost]
    [ProducesResponseType(
        typeof(UsuarioCadastradoResposta),
        StatusCodes.Status201Created)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<UsuarioCadastradoResposta>>
        CadastrarAsync(
            [FromBody] CadastrarUsuarioEntrada entrada,
            CancellationToken cancellationToken)
    {
        UsuarioCadastradoResposta resposta =
            await _servicoDeCadastroDeUsuario
                .CadastrarAsync(
                    entrada,
                    cancellationToken);

        return StatusCode(
            StatusCodes.Status201Created,
            resposta);
    }
}