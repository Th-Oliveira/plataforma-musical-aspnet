namespace PlataformaMusical.Apresentacao.Mvc.Models.ListasReproducao;

public sealed class ListasReproducaoViewModel
{
    public CriarListaReproducaoViewModel NovaLista
    {
        get;
        init;
    } = new();

    public IReadOnlyList<ListaReproducaoResumoApiResposta>
        Listas
    {
        get;
        init;
    } = [];

    public string? MensagemErro { get; init; }
}