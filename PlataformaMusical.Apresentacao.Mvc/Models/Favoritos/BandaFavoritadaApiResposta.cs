namespace PlataformaMusical.Apresentacao.Mvc.Models.Favoritos;

public sealed record BandaFavoritadaApiResposta(
    int UsuarioId,
    int BandaId,
    string Mensagem);