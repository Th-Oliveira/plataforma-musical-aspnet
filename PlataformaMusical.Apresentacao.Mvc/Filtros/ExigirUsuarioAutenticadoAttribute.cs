using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using PlataformaMusical.Apresentacao.Mvc.Sessao;

namespace PlataformaMusical.Apresentacao.Mvc.Filtros;

[AttributeUsage(
    AttributeTargets.Class |
    AttributeTargets.Method)]
public sealed class ExigirUsuarioAutenticadoAttribute
    : ActionFilterAttribute
{
    public override void OnActionExecuting(
        ActionExecutingContext contexto)
    {
        int? usuarioId =
            contexto.HttpContext.Session
                .GetInt32(
                    ChavesDaSessao.UsuarioId);

        if (usuarioId.HasValue)
        {
            base.OnActionExecuting(contexto);
            return;
        }

        HttpRequest requisicao =
            contexto.HttpContext.Request;

        string urlRetorno =
            $"{requisicao.PathBase}" +
            $"{requisicao.Path}" +
            $"{requisicao.QueryString}";

        contexto.Result =
            new RedirectToActionResult(
                actionName: "Login",
                controllerName: "Autenticacao",
                routeValues: new
                {
                    urlRetorno
                });
    }
}