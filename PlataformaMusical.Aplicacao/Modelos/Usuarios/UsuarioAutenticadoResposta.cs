namespace PlataformaMusical.Aplicacao.Modelos.Usuarios;

public sealed record UsuarioAutenticadoResposta(
    int Id,
    string Nome,
    string Email);