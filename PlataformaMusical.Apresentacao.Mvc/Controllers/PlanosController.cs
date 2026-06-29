using Microsoft.AspNetCore.Mvc;
using PlataformaMusical.Apresentacao.Mvc.Excecoes;
using PlataformaMusical.Apresentacao.Mvc.Filtros;
using PlataformaMusical.Apresentacao.Mvc.Models.Assinaturas;
using PlataformaMusical.Apresentacao.Mvc.Models.Planos;
using PlataformaMusical.Apresentacao.Mvc.Models.Transacoes;
using PlataformaMusical.Apresentacao.Mvc.Servicos.Api;
using PlataformaMusical.Apresentacao.Mvc.Sessao;

namespace PlataformaMusical.Apresentacao.Mvc.Controllers;

[ExigirUsuarioAutenticado]
[Route("planos")]
public sealed class PlanosController : Controller
{
    private readonly IClienteApi
        _clienteApi;

    private readonly ILogger<PlanosController>
        _logger;

    public PlanosController(
        IClienteApi clienteApi,
        ILogger<PlanosController> logger)
    {
        _clienteApi = clienteApi;
        _logger = logger;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(
        CancellationToken cancellationToken)
    {
        int usuarioId =
            ObterUsuarioId();

        try
        {
            List<PlanoApiResposta> planos =
                await _clienteApi
                    .ObterAsync<List<PlanoApiResposta>>(
                        "api/planos",
                        cancellationToken);

            AssinaturaAtualApiResposta assinaturaAtual =
                await _clienteApi
                    .ObterAsync<AssinaturaAtualApiResposta>(
                        $"api/usuarios/{usuarioId}/assinatura",
                        cancellationToken);

            List<TransacaoApiResposta> transacoes =
                await _clienteApi
                    .ObterAsync<List<TransacaoApiResposta>>(
                        $"api/usuarios/{usuarioId}/transacoes",
                        cancellationToken);

            var modelo =
                new PlanosAssinaturaViewModel
                {
                    Planos = planos,
                    AssinaturaAtual = assinaturaAtual,
                    Transacoes = transacoes
                };

            return View(modelo);
        }
        catch (
            ExcecaoDeComunicacaoComApi excecao)
        {
            _logger.LogWarning(
                excecao,
                "Não foi possível carregar os dados de assinatura do usuário {UsuarioId}.",
                usuarioId);

            var modelo =
                new PlanosAssinaturaViewModel
                {
                    MensagemErro = excecao.Message
                };

            return View(modelo);
        }
    }

    [HttpPost("{planoId:int}/contratar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Contratar(
        int planoId,
        CancellationToken cancellationToken)
    {
        int usuarioId =
            ObterUsuarioId();

        if (planoId <= 0)
        {
            TempData["MensagemErro"] =
                "Selecione um plano válido.";

            return RedirectToAction(
                nameof(Index));
        }

        try
        {
            var entrada =
                new ContratarPlanoApiEntrada
                {
                    UsuarioId = usuarioId,
                    PlanoId = planoId
                };

            ContratacaoDePlanoApiResposta resposta =
                await _clienteApi
                    .EnviarPostAsync<
                        ContratarPlanoApiEntrada,
                        ContratacaoDePlanoApiResposta>(
                        "api/assinaturas/contratar",
                        entrada,
                        cancellationToken);

            if (resposta.Aprovada)
            {
                TempData["MensagemSucesso"] =
                    resposta.Mensagem;
            }
            else
            {
                TempData["MensagemErro"] =
                    resposta.Mensagem;
            }
        }
        catch (
            ExcecaoDeComunicacaoComApi excecao)
        {
            TempData["MensagemErro"] =
                excecao.Message;
        }

        return RedirectToAction(
            nameof(Index));
    }

    private int ObterUsuarioId()
    {
        int? usuarioId =
            HttpContext.Session.GetInt32(
                ChavesDaSessao.UsuarioId);

        if (!usuarioId.HasValue)
        {
            throw new InvalidOperationException(
                "Não foi possível identificar o usuário autenticado.");
        }

        return usuarioId.Value;
    }
}