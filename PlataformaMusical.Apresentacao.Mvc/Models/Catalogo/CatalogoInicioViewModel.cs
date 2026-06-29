namespace PlataformaMusical.Apresentacao.Mvc.Models.Catalogo;

public sealed class CatalogoInicioViewModel
{
    public string UsuarioNome { get; init; } =
        string.Empty;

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
}