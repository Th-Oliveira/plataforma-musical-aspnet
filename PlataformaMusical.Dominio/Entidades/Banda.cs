using PlataformaMusical.Dominio.Excecoes;

namespace PlataformaMusical.Dominio.Entidades;

public class Banda
{
    public const int TamanhoMaximoNome = 150;
    public const int TamanhoMaximoDescricao = 1000;
    public const int TamanhoMaximoCaminhoImagem = 500;

    public int Id { get; private set; }

    public string Nome { get; private set; } = string.Empty;

    public string Descricao { get; private set; } = string.Empty;

    public string CaminhoImagem { get; private set; } = string.Empty;

    private Banda()
    {
    }

    public Banda(
        string nome,
        string descricao,
        string caminhoImagem)
    {
        AlterarNome(nome);
        AlterarDescricao(descricao);
        AlterarCaminhoImagem(caminhoImagem);
    }

    public void AlterarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ExcecaoDeDominio(
                "O nome da banda é obrigatório.");
        }

        string nomeNormalizado = nome.Trim();

        if (nomeNormalizado.Length > TamanhoMaximoNome)
        {
            throw new ExcecaoDeDominio(
                $"O nome da banda deve possuir no máximo {TamanhoMaximoNome} caracteres.");
        }

        Nome = nomeNormalizado;
    }

    public void AlterarDescricao(string descricao)
    {
        if (string.IsNullOrWhiteSpace(descricao))
        {
            throw new ExcecaoDeDominio(
                "A descrição da banda é obrigatória.");
        }

        string descricaoNormalizada = descricao.Trim();

        if (descricaoNormalizada.Length > TamanhoMaximoDescricao)
        {
            throw new ExcecaoDeDominio(
                $"A descrição da banda deve possuir no máximo {TamanhoMaximoDescricao} caracteres.");
        }

        Descricao = descricaoNormalizada;
    }

    public void AlterarCaminhoImagem(string caminhoImagem)
    {
        if (string.IsNullOrWhiteSpace(caminhoImagem))
        {
            throw new ExcecaoDeDominio(
                "O caminho da imagem da banda é obrigatório.");
        }

        string caminhoNormalizado = caminhoImagem.Trim();

        if (caminhoNormalizado.Length > TamanhoMaximoCaminhoImagem)
        {
            throw new ExcecaoDeDominio(
                $"O caminho da imagem deve possuir no máximo {TamanhoMaximoCaminhoImagem} caracteres.");
        }

        CaminhoImagem = caminhoNormalizado;
    }
}