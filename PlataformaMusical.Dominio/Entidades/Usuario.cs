using System.Net.Mail;
using PlataformaMusical.Dominio.Excecoes;

namespace PlataformaMusical.Dominio.Entidades;

public class Usuario
{
    public const int TamanhoMaximoNome = 120;
    public const int TamanhoMaximoEmail = 180;
    public const int TamanhoMaximoSenhaHash = 500;

    public int Id { get; private set; }

    public string Nome { get; private set; } = string.Empty;

    public string Email { get; private set; } = string.Empty;

    public string SenhaHash { get; private set; } = string.Empty;

    public DateTime DataCriacao { get; private set; }

    private Usuario()
    {
    }

    public Usuario(
        string nome,
        string email,
        string senhaHash)
    {
        AlterarNome(nome);
        AlterarEmail(email);
        AtualizarSenhaHash(senhaHash);

        DataCriacao = DateTime.UtcNow;
    }

    public void AlterarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ExcecaoDeDominio(
                "O nome do usuário é obrigatório.");
        }

        string nomeNormalizado = nome.Trim();

        if (nomeNormalizado.Length > TamanhoMaximoNome)
        {
            throw new ExcecaoDeDominio(
                $"O nome do usuário deve possuir no máximo {TamanhoMaximoNome} caracteres.");
        }

        Nome = nomeNormalizado;
    }

    public void AlterarEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ExcecaoDeDominio(
                "O e-mail do usuário é obrigatório.");
        }

        string emailNormalizado = email
            .Trim()
            .ToLowerInvariant();

        if (emailNormalizado.Length > TamanhoMaximoEmail)
        {
            throw new ExcecaoDeDominio(
                $"O e-mail deve possuir no máximo {TamanhoMaximoEmail} caracteres.");
        }

        if (!MailAddress.TryCreate(emailNormalizado, out MailAddress? endereco))
        {
            throw new ExcecaoDeDominio(
                "O e-mail informado é inválido.");
        }

        if (!string.Equals(
                endereco.Address,
                emailNormalizado,
                StringComparison.OrdinalIgnoreCase))
        {
            throw new ExcecaoDeDominio(
                "O e-mail informado é inválido.");
        }

        Email = emailNormalizado;
    }

    public void AtualizarSenhaHash(string senhaHash)
    {
        if (string.IsNullOrWhiteSpace(senhaHash))
        {
            throw new ExcecaoDeDominio(
                "O hash da senha é obrigatório.");
        }

        string senhaHashNormalizada = senhaHash.Trim();

        if (senhaHashNormalizada.Length > TamanhoMaximoSenhaHash)
        {
            throw new ExcecaoDeDominio(
                $"O hash da senha deve possuir no máximo {TamanhoMaximoSenhaHash} caracteres.");
        }

        SenhaHash = senhaHashNormalizada;
    }
}