namespace PlataformaMusical.Apresentacao.Mvc.Models.ListasReproducao;

public sealed record ListaReproducaoResumoApiResposta(
    int Id,
    int UsuarioId,
    string Nome,
    string? Descricao,
    DateTime DataCriacao,
    int QuantidadeMusicas);