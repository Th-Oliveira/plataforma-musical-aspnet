namespace PlataformaMusical.Apresentacao.Mvc.Models.Assinaturas;

public sealed record ContratacaoDePlanoApiResposta(
    bool Aprovada,
    string Mensagem,
    int UsuarioId,
    int PlanoId,
    string NomePlano,
    decimal Valor,
    int? TransacaoId,
    int? AssinaturaId);