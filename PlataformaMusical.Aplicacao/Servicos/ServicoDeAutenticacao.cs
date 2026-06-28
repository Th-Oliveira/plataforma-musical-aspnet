using PlataformaMusical.Aplicacao.Excecoes;
using PlataformaMusical.Aplicacao.Interfaces.Seguranca;
using PlataformaMusical.Aplicacao.Interfaces.Servicos;
using PlataformaMusical.Aplicacao.Modelos.Usuarios;
using PlataformaMusical.Dominio.Entidades;
using PlataformaMusical.Dominio.Interfaces.Repositorios;

namespace PlataformaMusical.Aplicacao.Servicos;

public sealed class ServicoDeAutenticacao
    : IServicoDeAutenticacao
{
    private const string MensagemCredenciaisInvalidas =
        "E-mail ou senha inválidos.";

    private readonly IRepositorioDeUsuarios
        _repositorioDeUsuarios;

    private readonly IProvedorDeHashDeSenha
        _provedorDeHashDeSenha;

    public ServicoDeAutenticacao(
        IRepositorioDeUsuarios repositorioDeUsuarios,
        IProvedorDeHashDeSenha provedorDeHashDeSenha)
    {
        _repositorioDeUsuarios =
            repositorioDeUsuarios;

        _provedorDeHashDeSenha =
            provedorDeHashDeSenha;
    }

    public async Task<UsuarioAutenticadoResposta>
        RealizarLoginAsync(
            RealizarLoginEntrada entrada,
            CancellationToken cancellationToken = default)
    {
        if (entrada is null)
        {
            throw new ExcecaoDeAutenticacao(
                MensagemCredenciaisInvalidas);
        }

        if (string.IsNullOrWhiteSpace(entrada.Email) ||
            string.IsNullOrWhiteSpace(entrada.Senha))
        {
            throw new ExcecaoDeAutenticacao(
                MensagemCredenciaisInvalidas);
        }

        Usuario? usuario =
            await _repositorioDeUsuarios
                .ObterPorEmailAsync(
                    entrada.Email,
                    cancellationToken);

        if (usuario is null)
        {
            throw new ExcecaoDeAutenticacao(
                MensagemCredenciaisInvalidas);
        }

        bool senhaValida =
            _provedorDeHashDeSenha.Verificar(
                entrada.Senha,
                usuario.SenhaHash);

        if (!senhaValida)
        {
            throw new ExcecaoDeAutenticacao(
                MensagemCredenciaisInvalidas);
        }

        return new UsuarioAutenticadoResposta(
            usuario.Id,
            usuario.Nome,
            usuario.Email);
    }
}