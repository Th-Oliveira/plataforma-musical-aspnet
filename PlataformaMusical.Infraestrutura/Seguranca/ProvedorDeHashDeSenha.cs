using Microsoft.AspNetCore.Identity;
using PlataformaMusical.Aplicacao.Interfaces.Seguranca;

namespace PlataformaMusical.Infraestrutura.Seguranca;

public sealed class ProvedorDeHashDeSenha
    : IProvedorDeHashDeSenha
{
    private static readonly object UsuarioPadrao = new();

    private readonly PasswordHasher<object> _passwordHasher;

    public ProvedorDeHashDeSenha()
    {
        _passwordHasher = new PasswordHasher<object>();
    }

    public string GerarHash(string senha)
    {
        if (string.IsNullOrWhiteSpace(senha))
        {
            throw new ArgumentException(
                "A senha é obrigatória.",
                nameof(senha));
        }

        return _passwordHasher.HashPassword(
            UsuarioPadrao,
            senha);
    }

    public bool Verificar(
        string senha,
        string senhaHash)
    {
        if (string.IsNullOrWhiteSpace(senha) ||
            string.IsNullOrWhiteSpace(senhaHash))
        {
            return false;
        }

        try
        {
            PasswordVerificationResult resultado =
                _passwordHasher.VerifyHashedPassword(
                    UsuarioPadrao,
                    senhaHash,
                    senha);

            return resultado is
                PasswordVerificationResult.Success or
                PasswordVerificationResult.SuccessRehashNeeded;
        }
        catch (FormatException)
        {
            return false;
        }
        catch (ArgumentException)
        {
            return false;
        }
    }
}