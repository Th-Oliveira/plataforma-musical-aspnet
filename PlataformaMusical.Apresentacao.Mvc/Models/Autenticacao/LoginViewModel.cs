using System.ComponentModel.DataAnnotations;

namespace PlataformaMusical.Apresentacao.Mvc.Models.Autenticacao;

public sealed class LoginViewModel
{
    [Required(
        ErrorMessage = "O e-mail é obrigatório.")]
    [EmailAddress(
        ErrorMessage = "Informe um e-mail válido.")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(
        ErrorMessage = "A senha é obrigatória.")]
    [DataType(DataType.Password)]
    public string Senha { get; set; } = string.Empty;

    public string? UrlRetorno { get; set; }
}