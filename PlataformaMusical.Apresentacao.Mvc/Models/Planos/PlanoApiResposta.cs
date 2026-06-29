namespace PlataformaMusical.Apresentacao.Mvc.Models.Planos;

public sealed record PlanoApiResposta(
    int Id,
    string Nome,
    decimal Valor);