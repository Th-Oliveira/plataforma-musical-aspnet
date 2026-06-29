using Microsoft.AspNetCore.Mvc;
using PlataformaMusical.Apresentacao.Mvc.Excecoes;
using PlataformaMusical.Apresentacao.Mvc.Models.Autenticacao;
using PlataformaMusical.Apresentacao.Mvc.Servicos.Api;
using PlataformaMusical.Apresentacao.Mvc.Sessao;

namespace PlataformaMusical.Apresentacao.Mvc.Controllers;

[Route("autenticacao")]
public sealed class AutenticacaoController : Controller
{
    private readonly IClienteApi
        _clienteApi;

    public AutenticacaoController(
        IClienteApi clienteApi)
    {
        _clienteApi =
            clienteApi;
    }

    [HttpGet("login")]
    public IActionResult Login(
        string? urlRetorno = null)
    {
        int? usuarioId =
            HttpContext.Session.GetInt32(
                ChavesDaSessao.UsuarioId);

        if (usuarioId.HasValue)
        {
            return RedirecionarAposLogin(
                urlRetorno);
        }

        var modelo = new LoginViewModel
        {
            UrlRetorno = urlRetorno
        };

        return View(modelo);
    }

    [HttpPost("login")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(
        LoginViewModel modelo,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return View(modelo);
        }

        try
        {
            var entrada =
                new RealizarLoginApiEntrada
                {
                    Email = modelo.Email,
                    Senha = modelo.Senha
                };

            UsuarioAutenticadoApiResposta usuario =
                await _clienteApi
                    .EnviarPostAsync<
                        RealizarLoginApiEntrada,
                        UsuarioAutenticadoApiResposta>(
                        "api/autenticacao/login",
                        entrada,
                        cancellationToken);

            HttpContext.Session.SetInt32(
                ChavesDaSessao.UsuarioId,
                usuario.Id);

            HttpContext.Session.SetString(
                ChavesDaSessao.UsuarioNome,
                usuario.Nome);

            HttpContext.Session.SetString(
                ChavesDaSessao.UsuarioEmail,
                usuario.Email);

            TempData["MensagemSucesso"] =
                $"Bem-vindo, {usuario.Nome}!";

            return RedirecionarAposLogin(
                modelo.UrlRetorno);
        }
        catch (
            ExcecaoDeComunicacaoComApi excecao)
        {
            ModelState.AddModelError(
                string.Empty,
                excecao.Message);

            return View(modelo);
        }
    }

    [HttpPost("sair")]
    [ValidateAntiForgeryToken]
    public IActionResult Sair()
    {
        HttpContext.Session.Clear();

        TempData["MensagemSucesso"] =
            "Você saiu da plataforma.";

        return RedirectToAction(
            nameof(Login));
    }

    private IActionResult RedirecionarAposLogin(
        string? urlRetorno)
    {
        if (!string.IsNullOrWhiteSpace(
                urlRetorno) &&
            Url.IsLocalUrl(urlRetorno))
        {
            return LocalRedirect(
                urlRetorno);
        }

        return RedirectToAction(
            "Index",
            "Home");
    }
}