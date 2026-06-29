namespace PlataformaMusical.Apresentacao.Mvc.Models.Catalogo;

public sealed record MusicaApiResposta(
    int Id,
    int AlbumId,
    string TituloAlbum,
    int BandaId,
    string NomeBanda,
    string Titulo,
    int DuracaoEmSegundos,
    string DuracaoFormatada,
    string CaminhoArquivo,
    string CaminhoCapa);