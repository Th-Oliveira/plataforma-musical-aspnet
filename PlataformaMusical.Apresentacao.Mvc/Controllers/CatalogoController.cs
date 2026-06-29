using Microsoft.AspNetCore.Mvc;
using PlataformaMusical.Apresentacao.Mvc.Excecoes;
using PlataformaMusical.Apresentacao.Mvc.Filtros;
using PlataformaMusical.Apresentacao.Mvc.Models.Catalogo;
using PlataformaMusical.Apresentacao.Mvc.Servicos.Api;

namespace PlataformaMusical.Apresentacao.Mvc.Controllers;

[ExigirUsuarioAutenticado]
[Route("catalogo")]
public sealed class CatalogoController : Controller
{
    private const int LimiteDaBusca = 20;

    private readonly IClienteApi
        _clienteApi;

    private readonly IConfiguration
        _configuracao;

    private readonly ILogger<CatalogoController>
        _logger;

    public CatalogoController(
        IClienteApi clienteApi,
        IConfiguration configuracao,
        ILogger<CatalogoController> logger)
    {
        _clienteApi = clienteApi;
        _configuracao = configuracao;
        _logger = logger;
    }

    [HttpGet("busca")]
    public async Task<IActionResult> Busca(
        string? termo,
        CancellationToken cancellationToken)
    {
        string urlBaseApi =
            ObterUrlBaseApi();

        if (string.IsNullOrWhiteSpace(termo))
        {
            var modeloInicial =
                new BuscaCatalogoViewModel
                {
                    UrlBaseApi = urlBaseApi,
                    PesquisaRealizada = false
                };

            return View(modeloInicial);
        }

        string termoNormalizado =
            termo.Trim();

        try
        {
            string termoCodificado =
                Uri.EscapeDataString(
                    termoNormalizado);

            ResultadoBuscaApiResposta resultado =
                await _clienteApi
                    .ObterAsync<ResultadoBuscaApiResposta>(
                        "api/catalogo/busca" +
                        $"?termo={termoCodificado}" +
                        $"&limite={LimiteDaBusca}",
                        cancellationToken);

            var modelo =
                new BuscaCatalogoViewModel
                {
                    Termo = resultado.Termo,
                    UrlBaseApi = urlBaseApi,
                    PesquisaRealizada = true,
                    Bandas = resultado.Bandas,
                    Musicas = resultado.Musicas
                };

            return View(modelo);
        }
        catch (
            ExcecaoDeComunicacaoComApi excecao)
        {
            _logger.LogWarning(
                excecao,
                "Não foi possível realizar a busca por {Termo}.",
                termoNormalizado);

            var modelo =
                new BuscaCatalogoViewModel
                {
                    Termo = termoNormalizado,
                    UrlBaseApi = urlBaseApi,
                    PesquisaRealizada = true,
                    MensagemErro = excecao.Message
                };

            return View(modelo);
        }
    }

    private string ObterUrlBaseApi()
    {
        string? urlBase =
            _configuracao[
                "ApiPlataformaMusical:UrlBase"];

        if (string.IsNullOrWhiteSpace(urlBase))
        {
            throw new InvalidOperationException(
                "A URL base da API não foi configurada.");
        }

        return urlBase.TrimEnd('/');
    }
}