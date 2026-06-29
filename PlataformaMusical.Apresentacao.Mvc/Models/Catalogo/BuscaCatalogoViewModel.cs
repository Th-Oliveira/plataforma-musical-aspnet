namespace PlataformaMusical.Apresentacao.Mvc.Models.Catalogo;

public sealed class BuscaCatalogoViewModel
{
    public string Termo { get; init; } =
        string.Empty;

    public string UrlBaseApi { get; init; } =
        string.Empty;

    public bool PesquisaRealizada { get; init; }

    public IReadOnlyList<BandaApiResposta> Bandas
    {
        get;
        init;
    } = [];

    public IReadOnlyList<MusicaApiResposta> Musicas
    {
        get;
        init;
    } = [];

    public string? MensagemErro { get; init; }

    public int QuantidadeResultados =>
        Bandas.Count + Musicas.Count;
}