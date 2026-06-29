using PlataformaMusical.Apresentacao.Mvc.Models.Catalogo;

namespace PlataformaMusical.Apresentacao.Mvc.Models.ListasReproducao;

public sealed class ListaReproducaoDetalhadaApiResposta
{
    public int Id { get; init; }

    public int UsuarioId { get; init; }

    public string Nome { get; init; } =
        string.Empty;

    public string? Descricao { get; init; }

    public DateTime DataCriacao { get; init; }

    public int QuantidadeMusicas { get; init; }

    public IReadOnlyList<MusicaApiResposta> Musicas
    {
        get;
        init;
    } = [];
}