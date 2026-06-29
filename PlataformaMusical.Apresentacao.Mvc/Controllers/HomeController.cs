using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PlataformaMusical.Apresentacao.Mvc.Excecoes;
using PlataformaMusical.Apresentacao.Mvc.Filtros;
using PlataformaMusical.Apresentacao.Mvc.Models;
using PlataformaMusical.Apresentacao.Mvc.Models.Catalogo;
using PlataformaMusical.Apresentacao.Mvc.Servicos.Api;
using PlataformaMusical.Apresentacao.Mvc.Sessao;

namespace PlataformaMusical.Apresentacao.Mvc.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController>
        _logger;

    private readonly IClienteApi
        _clienteApi;

    private readonly IConfiguration
        _configuracao;

    public HomeController(
        ILogger<HomeController> logger,
        IClienteApi clienteApi,
        IConfiguration configuracao)
    {
        _logger = logger;
        _clienteApi = clienteApi;
        _configuracao = configuracao;
    }

    [ExigirUsuarioAutenticado]
    public async Task<IActionResult> Index(
        CancellationToken cancellationToken)
    {
        string usuarioNome =
            HttpContext.Session.GetString(
                ChavesDaSessao.UsuarioNome)
            ?? "Usuário";

        string urlBaseApi =
            ObterUrlBaseApi();

        try
        {
            List<BandaApiResposta> bandas =
                await _clienteApi
                    .ObterAsync<List<BandaApiResposta>>(
                        "api/catalogo/bandas",
                        cancellationToken);

            List<MusicaApiResposta> musicas =
                await _clienteApi
                    .ObterAsync<List<MusicaApiResposta>>(
                        "api/catalogo/musicas",
                        cancellationToken);

            var modelo =
                new CatalogoInicioViewModel
                {
                    UsuarioNome = usuarioNome,
                    UrlBaseApi = urlBaseApi,
                    Bandas = bandas,
                    Musicas = musicas
                };

            return View(modelo);
        }
        catch (
            ExcecaoDeComunicacaoComApi excecao)
        {
            _logger.LogWarning(
                excecao,
                "Não foi possível carregar o catálogo.");

            var modelo =
                new CatalogoInicioViewModel
                {
                    UsuarioNome = usuarioNome,
                    UrlBaseApi = urlBaseApi,
                    MensagemErro = excecao.Message
                };

            return View(modelo);
        }
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(
        Duration = 0,
        Location = ResponseCacheLocation.None,
        NoStore = true)]
    public IActionResult Error()
    {
        return View(
            new ErrorViewModel
            {
                RequestId =
                    Activity.Current?.Id ??
                    HttpContext.TraceIdentifier
            });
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