namespace PlataformaMusical.Aplicacao.Modelos.Catalogo;

public sealed record MusicaResposta(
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