namespace PlataformaMusical.Apresentacao.Mvc.Models.Usuarios;

public sealed record UsuarioCadastradoApiResposta(
    int Id,
    string Nome,
    string Email,
    DateTime DataCriacao);