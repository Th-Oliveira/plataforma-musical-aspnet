namespace PlataformaMusical.Aplicacao.Modelos.Favoritos;

public sealed record MusicaFavoritadaResposta(
    int UsuarioId,
    int MusicaId,
    string Mensagem);