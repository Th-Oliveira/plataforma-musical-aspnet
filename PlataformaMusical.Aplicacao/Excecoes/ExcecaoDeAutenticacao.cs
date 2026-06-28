namespace PlataformaMusical.Aplicacao.Excecoes;

public sealed class ExcecaoDeAutenticacao : Exception
{
    public ExcecaoDeAutenticacao(string mensagem)
        : base(mensagem)
    {
    }
}