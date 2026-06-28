namespace PlataformaMusical.Aplicacao.Modelos.Catalogo;

public sealed record AlbumResposta(
    int Id,
    int BandaId,
    string NomeBanda,
    string Titulo,
    int AnoLancamento,
    string CaminhoCapa);