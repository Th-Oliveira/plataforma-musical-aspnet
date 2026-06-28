namespace PlataformaMusical.Aplicacao.Modelos.Usuarios;

public sealed class CadastrarUsuarioEntrada
{
    public string Nome { get; init; } = string.Empty;

    public string Email { get; init; } = string.Empty;

    public string Senha { get; init; } = string.Empty;
}