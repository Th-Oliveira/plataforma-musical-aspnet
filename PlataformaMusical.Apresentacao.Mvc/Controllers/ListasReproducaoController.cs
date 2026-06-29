using Microsoft.AspNetCore.Mvc;
using PlataformaMusical.Apresentacao.Mvc.Excecoes;
using PlataformaMusical.Apresentacao.Mvc.Filtros;
using PlataformaMusical.Apresentacao.Mvc.Models.Catalogo;
using PlataformaMusical.Apresentacao.Mvc.Models.ListasReproducao;
using PlataformaMusical.Apresentacao.Mvc.Servicos.Api;
using PlataformaMusical.Apresentacao.Mvc.Sessao;

namespace PlataformaMusical.Apresentacao.Mvc.Controllers;

[ExigirUsuarioAutenticado]
[Route("listas-reproducao")]
public sealed class ListasReproducaoController
    : Controller
{
    private readonly IClienteApi
        _clienteApi;

    private readonly IConfiguration
        _configuracao;

    private readonly ILogger<ListasReproducaoController>
        _logger;

    public ListasReproducaoController(
        IClienteApi clienteApi,
        IConfiguration configuracao,
        ILogger<ListasReproducaoController> logger)
    {
        _clienteApi = clienteApi;
        _configuracao = configuracao;
        _logger = logger;
    }

    [HttpGet("")]
    public async Task<IActionResult> Index(
        CancellationToken cancellationToken)
    {
        ListasReproducaoViewModel modelo =
            await CarregarModeloAsync(
                new CriarListaReproducaoViewModel(),
                cancellationToken);

        return View(modelo);
    }

    [HttpPost("criar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Criar(
        CriarListaReproducaoViewModel novaLista,
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            ListasReproducaoViewModel modeloInvalido =
                await CarregarModeloAsync(
                    novaLista,
                    cancellationToken);

            return View(
                nameof(Index),
                modeloInvalido);
        }

        int usuarioId =
            ObterUsuarioId();

        try
        {
            var entrada =
                new CriarListaReproducaoApiEntrada
                {
                    Nome = novaLista.Nome,
                    Descricao = novaLista.Descricao
                };

            ListaReproducaoResumoApiResposta resposta =
                await _clienteApi
                    .EnviarPostAsync<
                        CriarListaReproducaoApiEntrada,
                        ListaReproducaoResumoApiResposta>(
                        $"api/usuarios/{usuarioId}/listas-reproducao",
                        entrada,
                        cancellationToken);

            TempData["MensagemSucesso"] =
                $"A lista \"{resposta.Nome}\" foi criada.";

            return RedirectToAction(
                nameof(Index));
        }
        catch (
            ExcecaoDeComunicacaoComApi excecao)
        {
            _logger.LogWarning(
                excecao,
                "Não foi possível criar uma lista para o usuário {UsuarioId}.",
                usuarioId);

            ModelState.AddModelError(
                string.Empty,
                excecao.Message);

            ListasReproducaoViewModel modeloComErro =
                await CarregarModeloAsync(
                    novaLista,
                    cancellationToken);

            return View(
                nameof(Index),
                modeloComErro);
        }
    }

    [HttpGet("{listaReproducaoId:int}")]
    public async Task<IActionResult> Detalhes(
        int listaReproducaoId,
        CancellationToken cancellationToken)
    {
        int usuarioId =
            ObterUsuarioId();

        try
        {
            ListaReproducaoDetalhadaApiResposta lista =
                await _clienteApi
                    .ObterAsync<
                        ListaReproducaoDetalhadaApiResposta>(
                        $"api/usuarios/{usuarioId}/listas-reproducao/{listaReproducaoId}",
                        cancellationToken);

            List<MusicaApiResposta> todasAsMusicas =
                await _clienteApi
                    .ObterAsync<List<MusicaApiResposta>>(
                        "api/catalogo/musicas",
                        cancellationToken);

            HashSet<int> idsDasMusicasNaLista =
                lista.Musicas
                    .Select(musica => musica.Id)
                    .ToHashSet();

            List<MusicaApiResposta> musicasDisponiveis =
                todasAsMusicas
                    .Where(
                        musica =>
                            !idsDasMusicasNaLista.Contains(
                                musica.Id))
                    .ToList();

            var modelo =
                new ListaReproducaoDetalhesViewModel
                {
                    UrlBaseApi = ObterUrlBaseApi(),
                    Lista = lista,
                    MusicasDisponiveis =
                        musicasDisponiveis
                };

            return View(modelo);
        }
        catch (
            ExcecaoDeComunicacaoComApi excecao)
        {
            _logger.LogWarning(
                excecao,
                "Não foi possível carregar a lista {ListaReproducaoId} do usuário {UsuarioId}.",
                listaReproducaoId,
                usuarioId);

            TempData["MensagemErro"] =
                excecao.Message;

            return RedirectToAction(
                nameof(Index));
        }
    }

    [HttpPost(
        "{listaReproducaoId:int}/musicas/adicionar")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AdicionarMusica(
        int listaReproducaoId,
        int musicaId,
        CancellationToken cancellationToken)
    {
        int usuarioId =
            ObterUsuarioId();

        if (musicaId <= 0)
        {
            TempData["MensagemErro"] =
                "Selecione uma música válida.";

            return RedirectToAction(
                nameof(Detalhes),
                new
                {
                    listaReproducaoId
                });
        }

        try
        {
            MusicaAdicionadaListaApiResposta resposta =
                await _clienteApi
                    .EnviarPostSemCorpoAsync<
                        MusicaAdicionadaListaApiResposta>(
                        $"api/usuarios/{usuarioId}" +
                        $"/listas-reproducao/{listaReproducaoId}" +
                        $"/musicas/{musicaId}",
                        cancellationToken);

            TempData["MensagemSucesso"] =
                resposta.Mensagem;
        }
        catch (
            ExcecaoDeComunicacaoComApi excecao)
        {
            TempData["MensagemErro"] =
                excecao.Message;
        }

        return RedirectToAction(
            nameof(Detalhes),
            new
            {
                listaReproducaoId
            });
    }

    [HttpPost(
        "{listaReproducaoId:int}/musicas/{musicaId:int}/remover")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoverMusica(
        int listaReproducaoId,
        int musicaId,
        CancellationToken cancellationToken)
    {
        int usuarioId =
            ObterUsuarioId();

        try
        {
            await _clienteApi
                .ExcluirAsync(
                    $"api/usuarios/{usuarioId}" +
                    $"/listas-reproducao/{listaReproducaoId}" +
                    $"/musicas/{musicaId}",
                    cancellationToken);

            TempData["MensagemSucesso"] =
                "A música foi removida da lista de reprodução.";
        }
        catch (
            ExcecaoDeComunicacaoComApi excecao)
        {
            TempData["MensagemErro"] =
                excecao.Message;
        }

        return RedirectToAction(
            nameof(Detalhes),
            new
            {
                listaReproducaoId
            });
    }

    private async Task<ListasReproducaoViewModel>
        CarregarModeloAsync(
            CriarListaReproducaoViewModel novaLista,
            CancellationToken cancellationToken)
    {
        int usuarioId =
            ObterUsuarioId();

        try
        {
            List<ListaReproducaoResumoApiResposta> listas =
                await _clienteApi
                    .ObterAsync<
                        List<ListaReproducaoResumoApiResposta>>(
                        $"api/usuarios/{usuarioId}/listas-reproducao",
                        cancellationToken);

            return new ListasReproducaoViewModel
            {
                NovaLista = novaLista,
                Listas = listas
            };
        }
        catch (
            ExcecaoDeComunicacaoComApi excecao)
        {
            _logger.LogWarning(
                excecao,
                "Não foi possível carregar as listas do usuário {UsuarioId}.",
                usuarioId);

            return new ListasReproducaoViewModel
            {
                NovaLista = novaLista,
                MensagemErro = excecao.Message
            };
        }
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
}