namespace PlataformaMusical.Apresentacao.Mvc.Models.Autenticacao;

public sealed record UsuarioAutenticadoApiResposta(
    int Id,
    string Nome,
    string Email);