using System.ComponentModel.DataAnnotations;

namespace PlataformaMusical.Apresentacao.Mvc.Models.Usuarios;

public sealed class CadastroUsuarioViewModel
{
    [Required(
        ErrorMessage =
            "Informe seu nome.")]
    [StringLength(
        120,
        ErrorMessage =
            "O nome deve possuir no máximo 120 caracteres.")]
    [Display(Name = "Nome")]
    public string Nome { get; set; } =
        string.Empty;

    [Required(
        ErrorMessage =
            "Informe seu e-mail.")]
    [StringLength(
        180,
        ErrorMessage =
            "O e-mail deve possuir no máximo 180 caracteres.")]
    [EmailAddress(
        ErrorMessage =
            "Informe um e-mail válido.")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } =
        string.Empty;

    [Required(
        ErrorMessage =
            "Informe uma senha.")]
    [StringLength(
        100,
        MinimumLength = 6,
        ErrorMessage =
            "A senha deve possuir entre 6 e 100 caracteres.")]
    [DataType(DataType.Password)]
    [Display(Name = "Senha")]
    public string Senha { get; set; } =
        string.Empty;

    [Required(
        ErrorMessage =
            "Confirme sua senha.")]
    [DataType(DataType.Password)]
    [Compare(
        nameof(Senha),
        ErrorMessage =
            "A confirmação da senha não corresponde à senha informada.")]
    [Display(Name = "Confirmar senha")]
    public string ConfirmarSenha { get; set; } =
        string.Empty;
}