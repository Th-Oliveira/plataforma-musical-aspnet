using PlataformaMusical.Aplicacao.Excecoes;
using PlataformaMusical.Aplicacao.Interfaces.Servicos;
using PlataformaMusical.Aplicacao.Interfaces.Transacoes;
using PlataformaMusical.Aplicacao.Modelos.Assinaturas;
using PlataformaMusical.Aplicacao.Modelos.Transacoes;
using PlataformaMusical.Dominio.Entidades;
using PlataformaMusical.Dominio.Interfaces;
using PlataformaMusical.Dominio.Interfaces.Repositorios;

namespace PlataformaMusical.Aplicacao.Servicos;

public sealed class ServicoDeContratacaoDePlano
    : IServicoDeContratacaoDePlano
{
    private readonly IRepositorioDeUsuarios
        _repositorioDeUsuarios;

    private readonly IRepositorioDePlanos
        _repositorioDePlanos;

    private readonly IRepositorioDeAssinaturas
        _repositorioDeAssinaturas;

    private readonly IRepositorioDeTransacoes
        _repositorioDeTransacoes;

    private readonly IGatewayDeAutorizacaoDeTransacao
        _gatewayDeAutorizacao;

    private readonly IUnidadeDeTrabalho
        _unidadeDeTrabalho;

    public ServicoDeContratacaoDePlano(
        IRepositorioDeUsuarios repositorioDeUsuarios,
        IRepositorioDePlanos repositorioDePlanos,
        IRepositorioDeAssinaturas repositorioDeAssinaturas,
        IRepositorioDeTransacoes repositorioDeTransacoes,
        IGatewayDeAutorizacaoDeTransacao gatewayDeAutorizacao,
        IUnidadeDeTrabalho unidadeDeTrabalho)
    {
        _repositorioDeUsuarios =
            repositorioDeUsuarios;

        _repositorioDePlanos =
            repositorioDePlanos;

        _repositorioDeAssinaturas =
            repositorioDeAssinaturas;

        _repositorioDeTransacoes =
            repositorioDeTransacoes;

        _gatewayDeAutorizacao =
            gatewayDeAutorizacao;

        _unidadeDeTrabalho =
            unidadeDeTrabalho;
    }

    public async Task<ContratacaoDePlanoResposta>
        ContratarAsync(
            ContratarPlanoEntrada entrada,
            CancellationToken cancellationToken = default)
    {
        ValidarEntrada(entrada);

        Usuario usuario =
            await ObterUsuarioAsync(
                entrada.UsuarioId,
                cancellationToken);

        Plano plano =
            await ObterPlanoAsync(
                entrada.PlanoId,
                cancellationToken);

        Assinatura? assinaturaAtual =
            await _repositorioDeAssinaturas
                .ObterAtivaPorUsuarioAsync(
                    usuario.Id,
                    cancellationToken);

        if (assinaturaAtual?.PlanoId == plano.Id)
        {
            throw new ExcecaoDeAplicacao(
                "O usuário já possui uma assinatura ativa para este plano.");
        }

        var solicitacao = new SolicitacaoDeAutorizacao(
            usuario.Nome,
            plano.Id,
            plano.Nome,
            plano.Valor);

        ResultadoDeAutorizacao autorizacao =
            await _gatewayDeAutorizacao
                .AutorizarAsync(
                    solicitacao,
                    cancellationToken);

        if (!autorizacao.Aprovada)
        {
            return await RegistrarNegacaoAsync(
                usuario,
                plano,
                autorizacao,
                cancellationToken);
        }

        return await RegistrarAprovacaoAsync(
            usuario,
            plano,
            assinaturaAtual,
            autorizacao,
            cancellationToken);
    }

    private async Task<ContratacaoDePlanoResposta>
        RegistrarNegacaoAsync(
            Usuario usuario,
            Plano plano,
            ResultadoDeAutorizacao autorizacao,
            CancellationToken cancellationToken)
    {
        Transacao transacao =
            Transacao.CriarNegada(
                usuario.Id,
                plano.Id,
                plano.Valor,
                autorizacao.Mensagem);

        await _repositorioDeTransacoes
            .AdicionarAsync(
                transacao,
                cancellationToken);

        await _unidadeDeTrabalho
            .SalvarAlteracoesAsync(
                cancellationToken);

        return new ContratacaoDePlanoResposta(
            false,
            autorizacao.Mensagem,
            usuario.Id,
            plano.Id,
            plano.Nome,
            plano.Valor,
            transacao.Id,
            null);
    }

    private async Task<ContratacaoDePlanoResposta>
        RegistrarAprovacaoAsync(
            Usuario usuario,
            Plano plano,
            Assinatura? assinaturaAtual,
            ResultadoDeAutorizacao autorizacao,
            CancellationToken cancellationToken)
    {
        string codigoAutorizacao =
            GerarCodigoDeAutorizacao();

        Transacao transacao =
            Transacao.CriarAprovada(
                usuario.Id,
                plano.Id,
                plano.Valor,
                autorizacao.Mensagem,
                codigoAutorizacao);

        assinaturaAtual?.Encerrar();

        var novaAssinatura = new Assinatura(
            usuario.Id,
            plano.Id);

        await _repositorioDeTransacoes
            .AdicionarAsync(
                transacao,
                cancellationToken);

        await _repositorioDeAssinaturas
            .AdicionarAsync(
                novaAssinatura,
                cancellationToken);

        await _unidadeDeTrabalho
            .SalvarAlteracoesAsync(
                cancellationToken);

        return new ContratacaoDePlanoResposta(
            true,
            autorizacao.Mensagem,
            usuario.Id,
            plano.Id,
            plano.Nome,
            plano.Valor,
            transacao.Id,
            novaAssinatura.Id);
    }

    private async Task<Usuario> ObterUsuarioAsync(
        int usuarioId,
        CancellationToken cancellationToken)
    {
        Usuario? usuario =
            await _repositorioDeUsuarios
                .ObterPorIdAsync(
                    usuarioId,
                    cancellationToken);

        if (usuario is null)
        {
            throw new ExcecaoDeAplicacao(
                "O usuário informado não foi encontrado.");
        }

        return usuario;
    }

    private async Task<Plano> ObterPlanoAsync(
        int planoId,
        CancellationToken cancellationToken)
    {
        Plano? plano =
            await _repositorioDePlanos
                .ObterPorIdAsync(
                    planoId,
                    cancellationToken);

        if (plano is null)
        {
            throw new ExcecaoDeAplicacao(
                "O plano informado não foi encontrado.");
        }

        if (!plano.EstaAtivo)
        {
            throw new ExcecaoDeAplicacao(
                "O plano informado não está disponível para contratação.");
        }

        return plano;
    }

    private static void ValidarEntrada(
        ContratarPlanoEntrada entrada)
    {
        if (entrada is null)
        {
            throw new ExcecaoDeAplicacao(
                "Os dados da contratação são obrigatórios.");
        }

        if (entrada.UsuarioId <= 0)
        {
            throw new ExcecaoDeAplicacao(
                "O identificador do usuário é inválido.");
        }

        if (entrada.PlanoId <= 0)
        {
            throw new ExcecaoDeAplicacao(
                "O identificador do plano é inválido.");
        }
    }

    private static string GerarCodigoDeAutorizacao()
    {
        return $"SIM-{Guid.NewGuid():N}"
            .ToUpperInvariant();
    }
}