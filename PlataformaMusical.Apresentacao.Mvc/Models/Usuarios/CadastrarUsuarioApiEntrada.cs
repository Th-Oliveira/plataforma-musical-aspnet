namespace PlataformaMusical.Apresentacao.Mvc.Models.Usuarios;

public sealed class CadastrarUsuarioApiEntrada
{
    public string Nome { get; init; } =
        string.Empty;

    public string Email { get; init; } =
        string.Empty;

    public string Senha { get; init; } =
        string.Empty;
}