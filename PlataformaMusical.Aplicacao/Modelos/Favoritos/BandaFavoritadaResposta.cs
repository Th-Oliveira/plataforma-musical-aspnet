namespace PlataformaMusical.Aplicacao.Modelos.Favoritos;

public sealed record BandaFavoritadaResposta(
    int UsuarioId,
    int BandaId,
    string Mensagem);