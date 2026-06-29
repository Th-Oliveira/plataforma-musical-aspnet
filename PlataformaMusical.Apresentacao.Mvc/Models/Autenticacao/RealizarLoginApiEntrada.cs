namespace PlataformaMusical.Apresentacao.Mvc.Models.Autenticacao;

public sealed class RealizarLoginApiEntrada
{
    public string Email { get; init; } = string.Empty;

    public string Senha { get; init; } = string.Empty;
}