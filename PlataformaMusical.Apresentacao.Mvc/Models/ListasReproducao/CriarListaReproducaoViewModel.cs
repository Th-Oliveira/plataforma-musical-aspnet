using System.ComponentModel.DataAnnotations;

namespace PlataformaMusical.Apresentacao.Mvc.Models.ListasReproducao;

public sealed class CriarListaReproducaoViewModel
{
    [Required(
        ErrorMessage =
            "O nome da lista é obrigatório.")]
    [StringLength(
        120,
        ErrorMessage =
            "O nome deve possuir no máximo 120 caracteres.")]
    [Display(Name = "Nome da lista")]
    public string Nome { get; set; } =
        string.Empty;

    [StringLength(
        500,
        ErrorMessage =
            "A descrição deve possuir no máximo 500 caracteres.")]
    [Display(Name = "Descrição")]
    public string? Descricao { get; set; }
}