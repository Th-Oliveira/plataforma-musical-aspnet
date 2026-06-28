namespace PlataformaMusical.Aplicacao.Modelos.Transacoes;

public sealed record SolicitacaoDeAutorizacao(
    string NomeUsuario,
    int PlanoId,
    string NomePlano,
    decimal Valor);