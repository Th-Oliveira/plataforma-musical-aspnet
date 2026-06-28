using PlataformaMusical.Dominio.Enumeracoes;
using PlataformaMusical.Dominio.Excecoes;

namespace PlataformaMusical.Dominio.Entidades;

public class Transacao
{
    public const int TamanhoMaximoMensagem = 500;
    public const int TamanhoMaximoCodigoAutorizacao = 100;

    public int Id { get; private set; }

    public int UsuarioId { get; private set; }

    public int PlanoId { get; private set; }

    public decimal Valor { get; private set; }

    public SituacaoTransacao Situacao { get; private set; }

    public string Mensagem { get; private set; } = string.Empty;

    public string? CodigoAutorizacao { get; private set; }

    public DateTime DataHora { get; private set; }

    private Transacao()
    {
    }

    private Transacao(
        int usuarioId,
        int planoId,
        decimal valor,
        SituacaoTransacao situacao,
        string mensagem,
        string? codigoAutorizacao)
    {
        ValidarUsuario(usuarioId);
        ValidarPlano(planoId);
        ValidarValor(valor);
        ValidarMensagem(mensagem);

        UsuarioId = usuarioId;
        PlanoId = planoId;
        Valor = decimal.Round(
            valor,
            2,
            MidpointRounding.AwayFromZero);
        Situacao = situacao;
        Mensagem = mensagem.Trim();
        CodigoAutorizacao = codigoAutorizacao?.Trim();
        DataHora = DateTime.UtcNow;
    }

    public static Transacao CriarAprovada(
        int usuarioId,
        int planoId,
        decimal valor,
        string mensagem,
        string codigoAutorizacao)
    {
        ValidarCodigoAutorizacao(codigoAutorizacao);

        return new Transacao(
            usuarioId,
            planoId,
            valor,
            SituacaoTransacao.Aprovada,
            mensagem,
            codigoAutorizacao);
    }

    public static Transacao CriarNegada(
        int usuarioId,
        int planoId,
        decimal valor,
        string mensagem)
    {
        return new Transacao(
            usuarioId,
            planoId,
            valor,
            SituacaoTransacao.Negada,
            mensagem,
            null);
    }

    private static void ValidarUsuario(int usuarioId)
    {
        if (usuarioId <= 0)
        {
            throw new ExcecaoDeDominio(
                "O identificador do usuário é inválido.");
        }
    }

    private static void ValidarPlano(int planoId)
    {
        if (planoId <= 0)
        {
            throw new ExcecaoDeDominio(
                "O identificador do plano é inválido.");
        }
    }

    private static void ValidarValor(decimal valor)
    {
        if (valor <= 0)
        {
            throw new ExcecaoDeDominio(
                "O valor da transação deve ser maior que zero.");
        }
    }

    private static void ValidarMensagem(string mensagem)
    {
        if (string.IsNullOrWhiteSpace(mensagem))
        {
            throw new ExcecaoDeDominio(
                "A mensagem da transação é obrigatória.");
        }

        if (mensagem.Trim().Length > TamanhoMaximoMensagem)
        {
            throw new ExcecaoDeDominio(
                $"A mensagem deve possuir no máximo {TamanhoMaximoMensagem} caracteres.");
        }
    }

    private static void ValidarCodigoAutorizacao(
        string codigoAutorizacao)
    {
        if (string.IsNullOrWhiteSpace(codigoAutorizacao))
        {
            throw new ExcecaoDeDominio(
                "O código de autorização é obrigatório para uma transação aprovada.");
        }

        if (codigoAutorizacao.Trim().Length >
            TamanhoMaximoCodigoAutorizacao)
        {
            throw new ExcecaoDeDominio(
                $"O código de autorização deve possuir no máximo {TamanhoMaximoCodigoAutorizacao} caracteres.");
        }
    }
}