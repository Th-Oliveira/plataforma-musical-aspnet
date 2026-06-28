using Microsoft.AspNetCore.Mvc;
using PlataformaMusical.Aplicacao.Excecoes;
using PlataformaMusical.Dominio.Excecoes;

namespace PlataformaMusical.Api.Middlewares;

public sealed class TratamentoGlobalDeExcecoesMiddleware
{
    private readonly RequestDelegate _proximo;

    private readonly ILogger<
        TratamentoGlobalDeExcecoesMiddleware> _logger;

    public TratamentoGlobalDeExcecoesMiddleware(
        RequestDelegate proximo,
        ILogger<TratamentoGlobalDeExcecoesMiddleware> logger)
    {
        _proximo = proximo;
        _logger = logger;
    }

    public async Task InvokeAsync(
        HttpContext contexto)
    {
        try
        {
            await _proximo(contexto);
        }
        catch (ExcecaoDeAutenticacao excecao)
        {
            await EscreverProblemaAsync(
                contexto,
                StatusCodes.Status401Unauthorized,
                "Não foi possível realizar o login.",
                excecao.Message);
        }
        catch (ExcecaoDeAplicacao excecao)
        {
            await EscreverProblemaAsync(
                contexto,
                StatusCodes.Status400BadRequest,
                "Não foi possível realizar a operação.",
                excecao.Message);
        }
        catch (ExcecaoDeDominio excecao)
        {
            await EscreverProblemaAsync(
                contexto,
                StatusCodes.Status400BadRequest,
                "Os dados informados são inválidos.",
                excecao.Message);
        }
        catch (OperationCanceledException)
            when (contexto.RequestAborted.IsCancellationRequested)
        {
            _logger.LogInformation(
                "A requisição {TraceIdentifier} foi cancelada pelo cliente.",
                contexto.TraceIdentifier);
        }
        catch (Exception excecao)
        {
            _logger.LogError(
                excecao,
                "Ocorreu um erro não tratado na requisição {TraceIdentifier}.",
                contexto.TraceIdentifier);

            await EscreverProblemaAsync(
                contexto,
                StatusCodes.Status500InternalServerError,
                "Ocorreu um erro interno.",
                "Não foi possível concluir a operação.");
        }
    }

    private static async Task EscreverProblemaAsync(
        HttpContext contexto,
        int codigoDeStatus,
        string titulo,
        string detalhe)
    {
        if (contexto.Response.HasStarted)
        {
            return;
        }

        contexto.Response.Clear();
        contexto.Response.StatusCode = codigoDeStatus;
        contexto.Response.ContentType =
            "application/problem+json";

        var problema = new ProblemDetails
        {
            Status = codigoDeStatus,
            Title = titulo,
            Detail = detalhe,
            Instance = contexto.Request.Path
        };

        problema.Extensions["traceId"] =
            contexto.TraceIdentifier;

        await contexto.Response.WriteAsJsonAsync(
            problema,
            cancellationToken:
                contexto.RequestAborted);
    }
}