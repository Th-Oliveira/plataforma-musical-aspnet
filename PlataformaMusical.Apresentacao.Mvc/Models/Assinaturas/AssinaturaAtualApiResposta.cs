namespace PlataformaMusical.Apresentacao.Mvc.Models.Assinaturas;

public sealed class AssinaturaAtualApiResposta
{
    public int UsuarioId { get; init; }

    public bool PossuiAssinatura { get; init; }

    public int? AssinaturaId { get; init; }

    public int? PlanoId { get; init; }

    public string? NomePlano { get; init; }

    public DateTime? DataInicio { get; init; }
}