namespace PlataformaMusical.Apresentacao.Mvc.Models.Transacoes;

public sealed record TransacaoApiResposta(
    int Id,
    int UsuarioId,
    int PlanoId,
    string NomePlano,
    decimal Valor,
    string Situacao,
    string Mensagem,
    string? CodigoAutorizacao,
    DateTime DataHora);