namespace PlataformaMusical.Aplicacao.Modelos.Transacoes;

public sealed record ResultadoDeAutorizacao(
    bool Aprovada,
    string Mensagem);