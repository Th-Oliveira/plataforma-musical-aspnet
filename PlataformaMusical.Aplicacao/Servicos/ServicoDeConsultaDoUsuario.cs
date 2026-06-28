using PlataformaMusical.Aplicacao.Excecoes;
using PlataformaMusical.Aplicacao.Interfaces.Servicos;
using PlataformaMusical.Aplicacao.Modelos.Assinaturas;
using PlataformaMusical.Aplicacao.Modelos.Transacoes;
using PlataformaMusical.Dominio.Entidades;
using PlataformaMusical.Dominio.Interfaces.Repositorios;

namespace PlataformaMusical.Aplicacao.Servicos;

public sealed class ServicoDeConsultaDoUsuario
    : IServicoDeConsultaDoUsuario
{
    private readonly IRepositorioDeUsuarios
        _repositorioDeUsuarios;

    private readonly IRepositorioDePlanos
        _repositorioDePlanos;

    private readonly IRepositorioDeAssinaturas
        _repositorioDeAssinaturas;

    private readonly IRepositorioDeTransacoes
        _repositorioDeTransacoes;

    public ServicoDeConsultaDoUsuario(
        IRepositorioDeUsuarios repositorioDeUsuarios,
        IRepositorioDePlanos repositorioDePlanos,
        IRepositorioDeAssinaturas repositorioDeAssinaturas,
        IRepositorioDeTransacoes repositorioDeTransacoes)
    {
        _repositorioDeUsuarios =
            repositorioDeUsuarios;

        _repositorioDePlanos =
            repositorioDePlanos;

        _repositorioDeAssinaturas =
            repositorioDeAssinaturas;

        _repositorioDeTransacoes =
            repositorioDeTransacoes;
    }

    public async Task<AssinaturaAtualResposta>
        ObterAssinaturaAtualAsync(
            int usuarioId,
            CancellationToken cancellationToken = default)
    {
        await ValidarUsuarioAsync(
            usuarioId,
            cancellationToken);

        Assinatura? assinatura =
            await _repositorioDeAssinaturas
                .ObterAtivaPorUsuarioAsync(
                    usuarioId,
                    cancellationToken);

        if (assinatura is null)
        {
            return new AssinaturaAtualResposta(
                usuarioId,
                false,
                null,
                null,
                null,
                null);
        }

        Plano? plano =
            await _repositorioDePlanos
                .ObterPorIdAsync(
                    assinatura.PlanoId,
                    cancellationToken);

        if (plano is null)
        {
            throw new ExcecaoDeAplicacao(
                "O plano associado à assinatura não foi encontrado.");
        }

        return new AssinaturaAtualResposta(
            usuarioId,
            true,
            assinatura.Id,
            plano.Id,
            plano.Nome,
            assinatura.DataInicio);
    }

    public async Task<IReadOnlyList<TransacaoResposta>>
        ListarTransacoesAsync(
            int usuarioId,
            CancellationToken cancellationToken = default)
    {
        await ValidarUsuarioAsync(
            usuarioId,
            cancellationToken);

        IReadOnlyList<Transacao> transacoes =
            await _repositorioDeTransacoes
                .ListarPorUsuarioAsync(
                    usuarioId,
                    cancellationToken);

        var nomesDosPlanos =
            new Dictionary<int, string>();

        IEnumerable<int> identificadoresDosPlanos =
            transacoes
                .Select(transacao => transacao.PlanoId)
                .Distinct();

        foreach (int planoId in identificadoresDosPlanos)
        {
            Plano? plano =
                await _repositorioDePlanos
                    .ObterPorIdAsync(
                        planoId,
                        cancellationToken);

            nomesDosPlanos[planoId] =
                plano?.Nome ?? "Plano não encontrado";
        }

        return transacoes
            .Select(
                transacao => new TransacaoResposta(
                    transacao.Id,
                    transacao.UsuarioId,
                    transacao.PlanoId,
                    nomesDosPlanos[transacao.PlanoId],
                    transacao.Valor,
                    transacao.Situacao.ToString(),
                    transacao.Mensagem,
                    transacao.CodigoAutorizacao,
                    transacao.DataHora))
            .ToList();
    }

    private async Task ValidarUsuarioAsync(
        int usuarioId,
        CancellationToken cancellationToken)
    {
        if (usuarioId <= 0)
        {
            throw new ExcecaoDeAplicacao(
                "O identificador do usuário é inválido.");
        }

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
    }
}