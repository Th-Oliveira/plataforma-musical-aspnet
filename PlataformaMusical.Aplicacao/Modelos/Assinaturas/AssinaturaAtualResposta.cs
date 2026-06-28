namespace PlataformaMusical.Aplicacao.Modelos.Assinaturas;

public sealed record AssinaturaAtualResposta(
    int UsuarioId,
    bool PossuiAssinatura,
    int? AssinaturaId,
    int? PlanoId,
    string? NomePlano,
    DateTime? DataInicio);