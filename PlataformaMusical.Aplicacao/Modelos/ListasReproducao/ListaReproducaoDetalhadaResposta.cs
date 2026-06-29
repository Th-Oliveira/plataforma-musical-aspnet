using PlataformaMusical.Aplicacao.Modelos.Catalogo;

namespace PlataformaMusical.Aplicacao.Modelos.ListasReproducao;

public sealed record ListaReproducaoDetalhadaResposta(
    int Id,
    int UsuarioId,
    string Nome,
    string? Descricao,
    DateTime DataCriacao,
    int QuantidadeMusicas,
    IReadOnlyList<MusicaResposta> Musicas);