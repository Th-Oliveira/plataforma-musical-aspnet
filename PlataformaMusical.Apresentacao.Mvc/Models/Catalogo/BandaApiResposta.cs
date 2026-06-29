namespace PlataformaMusical.Apresentacao.Mvc.Models.Catalogo;

public sealed record BandaApiResposta(
    int Id,
    string Nome,
    string Descricao,
    string CaminhoImagem);