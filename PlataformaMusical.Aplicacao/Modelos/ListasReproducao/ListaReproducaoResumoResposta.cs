namespace PlataformaMusical.Aplicacao.Modelos.ListasReproducao;

public sealed record ListaReproducaoResumoResposta(
    int Id,
    int UsuarioId,
    string Nome,
    string? Descricao,
    DateTime DataCriacao,
    int QuantidadeMusicas);