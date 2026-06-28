using PlataformaMusical.Aplicacao.Excecoes;
using PlataformaMusical.Aplicacao.Interfaces.Seguranca;
using PlataformaMusical.Aplicacao.Interfaces.Servicos;
using PlataformaMusical.Aplicacao.Modelos.Usuarios;
using PlataformaMusical.Dominio.Entidades;
using PlataformaMusical.Dominio.Interfaces;
using PlataformaMusical.Dominio.Interfaces.Repositorios;

namespace PlataformaMusical.Aplicacao.Servicos;

public sealed class ServicoDeCadastroDeUsuario
    : IServicoDeCadastroDeUsuario
{
    public const int TamanhoMinimoSenha = 6;
    public const int TamanhoMaximoSenha = 100;

    private readonly IRepositorioDeUsuarios
        _repositorioDeUsuarios;

    private readonly IUnidadeDeTrabalho
        _unidadeDeTrabalho;

    private readonly IProvedorDeHashDeSenha
        _provedorDeHashDeSenha;

    public ServicoDeCadastroDeUsuario(
        IRepositorioDeUsuarios repositorioDeUsuarios,
        IUnidadeDeTrabalho unidadeDeTrabalho,
        IProvedorDeHashDeSenha provedorDeHashDeSenha)
    {
        _repositorioDeUsuarios =
            repositorioDeUsuarios;

        _unidadeDeTrabalho =
            unidadeDeTrabalho;

        _provedorDeHashDeSenha =
            provedorDeHashDeSenha;
    }

    public async Task<UsuarioCadastradoResposta>
        CadastrarAsync(
            CadastrarUsuarioEntrada entrada,
            CancellationToken cancellationToken = default)
    {
        if (entrada is null)
        {
            throw new ExcecaoDeAplicacao(
                "Os dados do cadastro são obrigatórios.");
        }

        ValidarSenha(entrada.Senha);

        bool emailJaCadastrado =
            await _repositorioDeUsuarios
                .EmailJaCadastradoAsync(
                    entrada.Email,
                    cancellationToken);

        if (emailJaCadastrado)
        {
            throw new ExcecaoDeAplicacao(
                "Já existe um usuário cadastrado com este e-mail.");
        }

        string senhaHash =
            _provedorDeHashDeSenha.GerarHash(
                entrada.Senha);

        var usuario = new Usuario(
            entrada.Nome,
            entrada.Email,
            senhaHash);

        await _repositorioDeUsuarios.AdicionarAsync(
            usuario,
            cancellationToken);

        await _unidadeDeTrabalho
            .SalvarAlteracoesAsync(
                cancellationToken);

        return new UsuarioCadastradoResposta(
            usuario.Id,
            usuario.Nome,
            usuario.Email,
            usuario.DataCriacao);
    }

    private static void ValidarSenha(string senha)
    {
        if (string.IsNullOrWhiteSpace(senha))
        {
            throw new ExcecaoDeAplicacao(
                "A senha é obrigatória.");
        }

        if (senha.Length < TamanhoMinimoSenha)
        {
            throw new ExcecaoDeAplicacao(
                $"A senha deve possuir pelo menos {TamanhoMinimoSenha} caracteres.");
        }

        if (senha.Length > TamanhoMaximoSenha)
        {
            throw new ExcecaoDeAplicacao(
                $"A senha deve possuir no máximo {TamanhoMaximoSenha} caracteres.");
        }
    }
}