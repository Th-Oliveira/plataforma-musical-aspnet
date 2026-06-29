namespace PlataformaMusical.Aplicacao.Modelos.Catalogo;

public sealed record ResultadoBuscaResposta(
    string Termo,
    IReadOnlyList<BandaResposta> Bandas,
    IReadOnlyList<MusicaResposta> Musicas);