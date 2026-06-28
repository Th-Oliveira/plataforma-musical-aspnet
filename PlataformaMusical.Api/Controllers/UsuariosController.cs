using Microsoft.AspNetCore.Mvc;
using PlataformaMusical.Aplicacao.Interfaces.Servicos;
using PlataformaMusical.Aplicacao.Modelos.Assinaturas;
using PlataformaMusical.Aplicacao.Modelos.Transacoes;
using PlataformaMusical.Aplicacao.Modelos.Usuarios;

namespace PlataformaMusical.Api.Controllers;

[ApiController]
[Route("api/usuarios")]
public sealed class UsuariosController : ControllerBase
{
    private readonly IServicoDeCadastroDeUsuario
        _servicoDeCadastroDeUsuario;

    private readonly IServicoDeConsultaDoUsuario
        _servicoDeConsultaDoUsuario;

    public UsuariosController(
        IServicoDeCadastroDeUsuario servicoDeCadastroDeUsuario,
        IServicoDeConsultaDoUsuario servicoDeConsultaDoUsuario)
    {
        _servicoDeCadastroDeUsuario =
            servicoDeCadastroDeUsuario;

        _servicoDeConsultaDoUsuario =
            servicoDeConsultaDoUsuario;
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

    [HttpGet("{usuarioId:int}/assinatura")]
    [ProducesResponseType(
        typeof(AssinaturaAtualResposta),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AssinaturaAtualResposta>>
        ObterAssinaturaAtualAsync(
            [FromRoute] int usuarioId,
            CancellationToken cancellationToken)
    {
        AssinaturaAtualResposta resposta =
            await _servicoDeConsultaDoUsuario
                .ObterAssinaturaAtualAsync(
                    usuarioId,
                    cancellationToken);

        return Ok(resposta);
    }

    [HttpGet("{usuarioId:int}/transacoes")]
    [ProducesResponseType(
        typeof(IReadOnlyList<TransacaoResposta>),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<
        IReadOnlyList<TransacaoResposta>>>
        ListarTransacoesAsync(
            [FromRoute] int usuarioId,
            CancellationToken cancellationToken)
    {
        IReadOnlyList<TransacaoResposta> transacoes =
            await _servicoDeConsultaDoUsuario
                .ListarTransacoesAsync(
                    usuarioId,
                    cancellationToken);

        return Ok(transacoes);
    }
}