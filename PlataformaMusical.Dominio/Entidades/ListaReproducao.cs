using PlataformaMusical.Dominio.Excecoes;

namespace PlataformaMusical.Dominio.Entidades;

public class ListaReproducao
{
    public const int TamanhoMaximoNome = 120;
    public const int TamanhoMaximoDescricao = 500;

    public int Id { get; private set; }

    public int UsuarioId { get; private set; }

    public string Nome { get; private set; } = string.Empty;

    public string? Descricao { get; private set; }

    public DateTime DataCriacao { get; private set; }

    private ListaReproducao()
    {
    }

    public ListaReproducao(
        int usuarioId,
        string nome,
        string? descricao)
    {
        ValidarUsuario(usuarioId);
        AlterarNome(nome);
        AlterarDescricao(descricao);

        UsuarioId = usuarioId;
        DataCriacao = DateTime.UtcNow;
    }

    public void AlterarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ExcecaoDeDominio(
                "O nome da lista de reprodução é obrigatório.");
        }

        string nomeNormalizado = nome.Trim();

        if (nomeNormalizado.Length > TamanhoMaximoNome)
        {
            throw new ExcecaoDeDominio(
                $"O nome da lista deve possuir no máximo {TamanhoMaximoNome} caracteres.");
        }

        Nome = nomeNormalizado;
    }

    public void AlterarDescricao(string? descricao)
    {
        if (string.IsNullOrWhiteSpace(descricao))
        {
            Descricao = null;
            return;
        }

        string descricaoNormalizada = descricao.Trim();

        if (descricaoNormalizada.Length > TamanhoMaximoDescricao)
        {
            throw new ExcecaoDeDominio(
                $"A descrição da lista deve possuir no máximo {TamanhoMaximoDescricao} caracteres.");
        }

        Descricao = descricaoNormalizada;
    }

    private static void ValidarUsuario(int usuarioId)
    {
        if (usuarioId <= 0)
        {
            throw new ExcecaoDeDominio(
                "O identificador do usuário é inválido.");
        }
    }
}