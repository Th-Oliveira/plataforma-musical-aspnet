namespace PlataformaMusical.Apresentacao.Mvc.Servicos.Api;

public interface IClienteApi
{
    Task<TResposta> ObterAsync<TResposta>(
        string caminho,
        CancellationToken cancellationToken = default);

    Task<TResposta> EnviarPostAsync<TEntrada, TResposta>(
        string caminho,
        TEntrada entrada,
        CancellationToken cancellationToken = default);

    Task<TResposta> EnviarPostSemCorpoAsync<TResposta>(
        string caminho,
        CancellationToken cancellationToken = default);

    Task ExcluirAsync(
        string caminho,
        CancellationToken cancellationToken = default);
}