using System.Net;

namespace PlataformaMusical.Apresentacao.Mvc.Excecoes;

public sealed class ExcecaoDeComunicacaoComApi : Exception
{
    public HttpStatusCode? CodigoStatus { get; }

    public ExcecaoDeComunicacaoComApi(
        string mensagem,
        HttpStatusCode? codigoStatus = null,
        Exception? excecaoInterna = null)
        : base(mensagem, excecaoInterna)
    {
        CodigoStatus = codigoStatus;
    }
}