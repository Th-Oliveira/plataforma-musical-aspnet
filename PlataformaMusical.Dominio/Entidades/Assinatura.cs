using PlataformaMusical.Dominio.Enumeracoes;
using PlataformaMusical.Dominio.Excecoes;

namespace PlataformaMusical.Dominio.Entidades;

public class Assinatura
{
    public int Id { get; private set; }

    public int UsuarioId { get; private set; }

    public int PlanoId { get; private set; }

    public SituacaoAssinatura Situacao { get; private set; }

    public DateTime DataInicio { get; private set; }

    public DateTime? DataEncerramento { get; private set; }

    private Assinatura()
    {
    }

    public Assinatura(
        int usuarioId,
        int planoId)
    {
        ValidarUsuario(usuarioId);
        ValidarPlano(planoId);

        UsuarioId = usuarioId;
        PlanoId = planoId;
        Situacao = SituacaoAssinatura.Ativa;
        DataInicio = DateTime.UtcNow;
    }

    public void Ativar()
    {
        if (Situacao == SituacaoAssinatura.Encerrada)
        {
            throw new ExcecaoDeDominio(
                "Uma assinatura encerrada não pode ser ativada novamente.");
        }

        Situacao = SituacaoAssinatura.Ativa;
    }

    public void Inativar()
    {
        if (Situacao == SituacaoAssinatura.Encerrada)
        {
            throw new ExcecaoDeDominio(
                "Uma assinatura encerrada não pode ser inativada.");
        }

        Situacao = SituacaoAssinatura.Inativa;
    }

    public void Encerrar()
    {
        if (Situacao == SituacaoAssinatura.Encerrada)
        {
            return;
        }

        Situacao = SituacaoAssinatura.Encerrada;
        DataEncerramento = DateTime.UtcNow;
    }

    private static void ValidarUsuario(int usuarioId)
    {
        if (usuarioId <= 0)
        {
            throw new ExcecaoDeDominio(
                "O identificador do usuário é inválido.");
        }
    }

    private static void ValidarPlano(int planoId)
    {
        if (planoId <= 0)
        {
            throw new ExcecaoDeDominio(
                "O identificador do plano é inválido.");
        }
    }
}