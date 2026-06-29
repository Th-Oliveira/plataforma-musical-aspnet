using PlataformaMusical.Apresentacao.Mvc.Models.Catalogo;

namespace PlataformaMusical.Apresentacao.Mvc.Models.Favoritos;

public sealed class FavoritosViewModel
{
    public string UrlBaseApi { get; init; } =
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

    public string? MensagemErro { get; init; }

    public int QuantidadeTotal =>
        Bandas.Count + Musicas.Count;
}