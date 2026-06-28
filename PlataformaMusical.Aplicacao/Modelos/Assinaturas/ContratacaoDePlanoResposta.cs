namespace PlataformaMusical.Aplicacao.Modelos.Assinaturas;

public sealed record ContratacaoDePlanoResposta(
    bool Aprovada,
    string Mensagem,
    int UsuarioId,
    int PlanoId,
    string NomePlano,
    decimal Valor,
    int? TransacaoId,
    int? AssinaturaId);