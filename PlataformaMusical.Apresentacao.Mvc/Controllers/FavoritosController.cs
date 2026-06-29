using Microsoft.AspNetCore.Mvc;
using PlataformaMusical.Apresentacao.Mvc.Excecoes;
using PlataformaMusical.Apresentacao.Mvc.Filtros;
using PlataformaMusical.Apresentacao.Mvc.Models.Catalogo;
using PlataformaMusical.Apresentacao.Mvc.Models.Favoritos;
using PlataformaMusical.Apresentacao.Mvc.Servicos.Api;
using PlataformaMusical.Apresentacao.Mvc.Sessao;

namespace PlataformaMusical.Apresentacao.Mvc.Controllers;

[ExigirUsuarioAutenticado]
[Route("favoritos")]
public sealed class FavoritosController : Controller
{
    private readonly IClienteApi _clienteApi;
    private readonly IConfiguration _configuracao;
    private readonly ILogger<FavoritosController> _logger;

    public FavoritosController(
        IClienteApi clienteApi,
        IConfiguration configuracao,
        ILogger<FavoritosController> logger)
    {
        _clienteApi = clienteApi;
        _configuracao = configuracao;
        _logger = logger;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(
        CancellationToken cancellationToken)
    {
        int usuarioId = ObterUsuarioId();

        try
        {
            List<MusicaApiResposta> musicas =
                await _clienteApi
                    .ObterAsync<List<MusicaApiResposta>>(
                        $"api/usuarios/{usuarioId}/favoritos/musicas",
                        cancellationToken);

            List<BandaApiResposta> bandas =
                await _clienteApi
                    .ObterAsync<List<BandaApiResposta>>(
                        $"api/usuarios/{usuarioId}/favoritos/bandas",
                        cancellationToken);

            var modelo = new FavoritosViewModel
            {
                UrlBaseApi = ObterUrlBaseApi(),
                Musicas = musicas,
                Bandas = bandas
            };

            return View(modelo);
        }
        catch (ExcecaoDeComunicacaoComApi excecao)
        {
            _logger.LogWarning(
                excecao,
                "Não foi possível carregar os favoritos do usuário {UsuarioId}.",
                usuarioId);

            var modelo = new FavoritosViewModel
            {
                UrlBaseApi = ObterUrlBaseApi(),
                MensagemErro = excecao.Message
            };

            return View(modelo);
        }
    }

    [HttpPost("musicas/{musicaId:int}/adicionar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdicionarMusica(
        int musicaId,
        string? urlRetorno,
        CancellationToken cancellationToken)
    {
        int usuarioId = ObterUsuarioId();

        try
        {
            MusicaFavoritadaApiResposta resposta =
                await _clienteApi
                    .EnviarPostSemCorpoAsync<
                        MusicaFavoritadaApiResposta>(
                        $"api/usuarios/{usuarioId}/favoritos/musicas/{musicaId}",
                        cancellationToken);

            TempData["MensagemSucesso"] =
                resposta.Mensagem;
        }
        catch (ExcecaoDeComunicacaoComApi excecao)
        {
            TempData["MensagemErro"] =
                excecao.Message;
        }

        return Redirecionar(urlRetorno);
    }

    [HttpPost("musicas/{musicaId:int}/remover")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoverMusica(
        int musicaId,
        string? urlRetorno,
        CancellationToken cancellationToken)
    {
        int usuarioId = ObterUsuarioId();

        try
        {
            await _clienteApi.ExcluirAsync(
                $"api/usuarios/{usuarioId}/favoritos/musicas/{musicaId}",
                cancellationToken);

            TempData["MensagemSucesso"] =
                "A música foi removida dos favoritos.";
        }
        catch (ExcecaoDeComunicacaoComApi excecao)
        {
            TempData["MensagemErro"] =
                excecao.Message;
        }

        return Redirecionar(urlRetorno);
    }

    [HttpPost("bandas/{bandaId:int}/adicionar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdicionarBanda(
        int bandaId,
        string? urlRetorno,
        CancellationToken cancellationToken)
    {
        int usuarioId = ObterUsuarioId();

        try
        {
            BandaFavoritadaApiResposta resposta =
                await _clienteApi
                    .EnviarPostSemCorpoAsync<
                        BandaFavoritadaApiResposta>(
                        $"api/usuarios/{usuarioId}/favoritos/bandas/{bandaId}",
                        cancellationToken);

            TempData["MensagemSucesso"] =
                resposta.Mensagem;
        }
        catch (ExcecaoDeComunicacaoComApi excecao)
        {
            TempData["MensagemErro"] =
                excecao.Message;
        }

        return Redirecionar(urlRetorno);
    }

    [HttpPost("bandas/{bandaId:int}/remover")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoverBanda(
        int bandaId,
        string? urlRetorno,
        CancellationToken cancellationToken)
    {
        int usuarioId = ObterUsuarioId();

        try
        {
            await _clienteApi.ExcluirAsync(
                $"api/usuarios/{usuarioId}/favoritos/bandas/{bandaId}",
                cancellationToken);

            TempData["MensagemSucesso"] =
                "A banda foi removida dos favoritos.";
        }
        catch (ExcecaoDeComunicacaoComApi excecao)
        {
            TempData["MensagemErro"] =
                excecao.Message;
        }

        return Redirecionar(urlRetorno);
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

    private IActionResult Redirecionar(
        string? urlRetorno)
    {
        if (!string.IsNullOrWhiteSpace(urlRetorno) &&
            Url.IsLocalUrl(urlRetorno))
        {
            return LocalRedirect(urlRetorno);
        }

        return RedirectToAction(nameof(Index));
    }
}