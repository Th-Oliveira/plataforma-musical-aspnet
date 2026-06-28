using PlataformaMusical.Dominio.Excecoes;

namespace PlataformaMusical.Dominio.Entidades;

public class Plano
{
    public const int TamanhoMaximoNome = 80;
    public const int TamanhoMaximoDescricao = 500;

    public int Id { get; private set; }

    public string Nome { get; private set; } = string.Empty;

    public string Descricao { get; private set; } = string.Empty;

    public decimal Valor { get; private set; }

    public bool EstaAtivo { get; private set; }

    private Plano()
    {
    }

    public Plano(
        string nome,
        string descricao,
        decimal valor)
    {
        AlterarNome(nome);
        AlterarDescricao(descricao);
        AlterarValor(valor);

        EstaAtivo = true;
    }

    public void AlterarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
        {
            throw new ExcecaoDeDominio(
                "O nome do plano é obrigatório.");
        }

        string nomeNormalizado = nome.Trim();

        if (nomeNormalizado.Length > TamanhoMaximoNome)
        {
            throw new ExcecaoDeDominio(
                $"O nome do plano deve possuir no máximo {TamanhoMaximoNome} caracteres.");
        }

        Nome = nomeNormalizado;
    }

    public void AlterarDescricao(string descricao)
    {
        if (string.IsNullOrWhiteSpace(descricao))
        {
            throw new ExcecaoDeDominio(
                "A descrição do plano é obrigatória.");
        }

        string descricaoNormalizada = descricao.Trim();

        if (descricaoNormalizada.Length > TamanhoMaximoDescricao)
        {
            throw new ExcecaoDeDominio(
                $"A descrição do plano deve possuir no máximo {TamanhoMaximoDescricao} caracteres.");
        }

        Descricao = descricaoNormalizada;
    }

    public void AlterarValor(decimal valor)
    {
        if (valor <= 0)
        {
            throw new ExcecaoDeDominio(
                "O valor do plano deve ser maior que zero.");
        }

        Valor = decimal.Round(
            valor,
            2,
            MidpointRounding.AwayFromZero);
    }

    public void Ativar()
    {
        EstaAtivo = true;
    }

    public void Desativar()
    {
        EstaAtivo = false;
    }
}