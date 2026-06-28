namespace PlataformaMusical.Aplicacao.Modelos.Transacoes;

public sealed record TransacaoResposta(
    int Id,
    int UsuarioId,
    int PlanoId,
    string NomePlano,
    decimal Valor,
    string Situacao,
    string Mensagem,
    string? CodigoAutorizacao,
    DateTime DataHora);