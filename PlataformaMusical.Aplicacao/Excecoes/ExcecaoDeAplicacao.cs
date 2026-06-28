namespace PlataformaMusical.Aplicacao.Excecoes;

public sealed class ExcecaoDeAplicacao : Exception
{
    public ExcecaoDeAplicacao(string mensagem)
        : base(mensagem)
    {
    }
}