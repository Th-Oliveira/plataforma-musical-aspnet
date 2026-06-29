namespace PlataformaMusical.Apresentacao.Mvc.Models.Favoritos;

public sealed record MusicaFavoritadaApiResposta(
    int UsuarioId,
    int MusicaId,
    string Mensagem);