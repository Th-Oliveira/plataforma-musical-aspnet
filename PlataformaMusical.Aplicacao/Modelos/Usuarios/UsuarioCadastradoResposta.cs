namespace PlataformaMusical.Aplicacao.Modelos.Usuarios;

public sealed record UsuarioCadastradoResposta(
    int Id,
    string Nome,
    string Email,
    DateTime DataCriacao);