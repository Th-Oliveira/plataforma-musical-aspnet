using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using PlataformaMusical.Apresentacao.Mvc.Excecoes;

namespace PlataformaMusical.Apresentacao.Mvc.Servicos.Api;

public sealed class ClienteApi : IClienteApi
{
    private readonly HttpClient _clienteHttp;

    public ClienteApi(HttpClient clienteHttp)
    {
        _clienteHttp = clienteHttp;
    }

    public async Task<TResposta> ObterAsync<TResposta>(
        string caminho,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using HttpResponseMessage resposta =
                await _clienteHttp.GetAsync(
                    caminho,
                    cancellationToken);

            return await LerRespostaAsync<TResposta>(
                resposta,
                cancellationToken);
        }
        catch (HttpRequestException excecao)
        {
            throw CriarExcecaoDeConexao(excecao);
        }
    }

    public async Task<TResposta>
        EnviarPostAsync<TEntrada, TResposta>(
            string caminho,
            TEntrada entrada,
            CancellationToken cancellationToken = default)
    {
        try
        {
            using HttpResponseMessage resposta =
                await _clienteHttp.PostAsJsonAsync(
                    caminho,
                    entrada,
                    cancellationToken);

            return await LerRespostaAsync<TResposta>(
                resposta,
                cancellationToken);
        }
        catch (HttpRequestException excecao)
        {
            throw CriarExcecaoDeConexao(excecao);
        }
    }

    public async Task<TResposta>
        EnviarPostSemCorpoAsync<TResposta>(
            string caminho,
            CancellationToken cancellationToken = default)
    {
        try
        {
            using HttpResponseMessage resposta =
                await _clienteHttp.PostAsync(
                    caminho,
                    content: null,
                    cancellationToken);

            return await LerRespostaAsync<TResposta>(
                resposta,
                cancellationToken);
        }
        catch (HttpRequestException excecao)
        {
            throw CriarExcecaoDeConexao(excecao);
        }
    }

    public async Task ExcluirAsync(
        string caminho,
        CancellationToken cancellationToken = default)
    {
        try
        {
            using HttpResponseMessage resposta =
                await _clienteHttp.DeleteAsync(
                    caminho,
                    cancellationToken);

            await GarantirSucessoAsync(
                resposta,
                cancellationToken);
        }
        catch (HttpRequestException excecao)
        {
            throw CriarExcecaoDeConexao(excecao);
        }
    }

    private static async Task<TResposta>
        LerRespostaAsync<TResposta>(
            HttpResponseMessage resposta,
            CancellationToken cancellationToken)
    {
        await GarantirSucessoAsync(
            resposta,
            cancellationToken);

        if (resposta.StatusCode ==
            HttpStatusCode.NoContent)
        {
            throw new ExcecaoDeComunicacaoComApi(
                "A API retornou uma resposta sem conteúdo.",
                resposta.StatusCode);
        }

        try
        {
            TResposta? conteudo =
                await resposta.Content
                    .ReadFromJsonAsync<TResposta>(
                        cancellationToken:
                            cancellationToken);

            if (conteudo is null)
            {
                throw new ExcecaoDeComunicacaoComApi(
                    "A API retornou uma resposta vazia.",
                    resposta.StatusCode);
            }

            return conteudo;
        }
        catch (JsonException excecao)
        {
            throw new ExcecaoDeComunicacaoComApi(
                "A API retornou uma resposta em formato inválido.",
                resposta.StatusCode,
                excecao);
        }
        catch (NotSupportedException excecao)
        {
            throw new ExcecaoDeComunicacaoComApi(
                "Não foi possível interpretar a resposta da API.",
                resposta.StatusCode,
                excecao);
        }
    }

    private static async Task GarantirSucessoAsync(
        HttpResponseMessage resposta,
        CancellationToken cancellationToken)
    {
        if (resposta.IsSuccessStatusCode)
        {
            return;
        }

        string conteudo =
            await resposta.Content.ReadAsStringAsync(
                cancellationToken);

        string mensagem =
            ExtrairMensagemDeErro(conteudo)
            ?? $"A API retornou o status {(int)resposta.StatusCode}.";

        throw new ExcecaoDeComunicacaoComApi(
            mensagem,
            resposta.StatusCode);
    }

    private static string? ExtrairMensagemDeErro(
        string conteudo)
    {
        if (string.IsNullOrWhiteSpace(conteudo))
        {
            return null;
        }

        try
        {
            using JsonDocument documento =
                JsonDocument.Parse(conteudo);

            JsonElement raiz =
                documento.RootElement;

            string? mensagem =
                ObterPropriedadeTexto(
                    raiz,
                    "detail",
                    "mensagem",
                    "message");

            if (!string.IsNullOrWhiteSpace(mensagem))
            {
                return mensagem;
            }

            string? erroDeValidacao =
                ObterPrimeiroErroDeValidacao(raiz);

            if (!string.IsNullOrWhiteSpace(
                erroDeValidacao))
            {
                return erroDeValidacao;
            }

            string? titulo =
                ObterPropriedadeTexto(
                    raiz,
                    "title");

            if (!string.IsNullOrWhiteSpace(titulo))
            {
                return titulo;
            }
        }
        catch (JsonException)
        {
            return conteudo.Trim();
        }

        return conteudo.Trim();
    }

    private static string? ObterPropriedadeTexto(
        JsonElement raiz,
        params string[] nomes)
    {
        foreach (string nome in nomes)
        {
            if (raiz.TryGetProperty(
                    nome,
                    out JsonElement propriedade) &&
                propriedade.ValueKind ==
                    JsonValueKind.String)
            {
                string? valor =
                    propriedade.GetString();

                if (!string.IsNullOrWhiteSpace(valor))
                {
                    return valor;
                }
            }
        }

        return null;
    }

    private static string? ObterPrimeiroErroDeValidacao(
        JsonElement raiz)
    {
        if (!raiz.TryGetProperty(
                "errors",
                out JsonElement erros) ||
            erros.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        foreach (JsonProperty erro in
            erros.EnumerateObject())
        {
            if (erro.Value.ValueKind ==
                JsonValueKind.Array)
            {
                foreach (JsonElement item in
                    erro.Value.EnumerateArray())
                {
                    if (item.ValueKind ==
                        JsonValueKind.String)
                    {
                        string? mensagem =
                            item.GetString();

                        if (!string.IsNullOrWhiteSpace(
                            mensagem))
                        {
                            return mensagem;
                        }
                    }
                }
            }

            if (erro.Value.ValueKind ==
                JsonValueKind.String)
            {
                string? mensagem =
                    erro.Value.GetString();

                if (!string.IsNullOrWhiteSpace(
                    mensagem))
                {
                    return mensagem;
                }
            }
        }

        return null;
    }

    private static ExcecaoDeComunicacaoComApi
        CriarExcecaoDeConexao(
            HttpRequestException excecao)
    {
        return new ExcecaoDeComunicacaoComApi(
            "Não foi possível comunicar com a API. Verifique se ela está em execução.",
            codigoStatus: null,
            excecaoInterna: excecao);
    }
}