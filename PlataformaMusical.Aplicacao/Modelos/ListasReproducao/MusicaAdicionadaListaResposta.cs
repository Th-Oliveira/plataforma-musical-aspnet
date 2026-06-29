namespace PlataformaMusical.Aplicacao.Modelos.ListasReproducao;

public sealed record MusicaAdicionadaListaResposta(
    int ListaReproducaoId,
    int MusicaId,
    string Mensagem);