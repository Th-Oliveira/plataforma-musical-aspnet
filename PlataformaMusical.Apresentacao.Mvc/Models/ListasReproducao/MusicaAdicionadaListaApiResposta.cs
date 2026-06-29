namespace PlataformaMusical.Apresentacao.Mvc.Models.ListasReproducao;

public sealed record MusicaAdicionadaListaApiResposta(
    int ListaReproducaoId,
    int MusicaId,
    string Mensagem);