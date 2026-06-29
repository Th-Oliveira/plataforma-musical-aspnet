namespace PlataformaMusical.Apresentacao.Mvc.Models.Catalogo;

public sealed class ResultadoBuscaApiResposta
{
    public string Termo { get; init; } =
        string.Empty;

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
}