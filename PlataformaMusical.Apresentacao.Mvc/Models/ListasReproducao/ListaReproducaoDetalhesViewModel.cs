using PlataformaMusical.Apresentacao.Mvc.Models.Catalogo;

namespace PlataformaMusical.Apresentacao.Mvc.Models.ListasReproducao;

public sealed class ListaReproducaoDetalhesViewModel
{
    public string UrlBaseApi { get; init; } =
        string.Empty;

    public ListaReproducaoDetalhadaApiResposta Lista
    {
        get;
        init;
    } = new();

    public IReadOnlyList<MusicaApiResposta>
        MusicasDisponiveis
    {
        get;
        init;
    } = [];
}