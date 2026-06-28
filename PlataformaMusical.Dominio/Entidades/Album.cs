using PlataformaMusical.Dominio.Excecoes;

namespace PlataformaMusical.Dominio.Entidades;

public class Album
{
    public const int TamanhoMaximoTitulo = 200;
    public const int TamanhoMaximoCaminhoCapa = 500;
    public const int AnoMinimoLancamento = 1900;

    public int Id { get; private set; }

    public int BandaId { get; private set; }

    public string Titulo { get; private set; } = string.Empty;

    public int AnoLancamento { get; private set; }

    public string CaminhoCapa { get; private set; } = string.Empty;

    private Album()
    {
    }

    public Album(
        int bandaId,
        string titulo,
        int anoLancamento,
        string caminhoCapa)
    {
        AlterarBanda(bandaId);
        AlterarTitulo(titulo);
        AlterarAnoLancamento(anoLancamento);
        AlterarCaminhoCapa(caminhoCapa);
    }

    public void AlterarBanda(int bandaId)
    {
        if (bandaId <= 0)
        {
            throw new ExcecaoDeDominio(
                "O identificador da banda é inválido.");
        }

        BandaId = bandaId;
    }

    public void AlterarTitulo(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
        {
            throw new ExcecaoDeDominio(
                "O título do álbum é obrigatório.");
        }

        string tituloNormalizado = titulo.Trim();

        if (tituloNormalizado.Length > TamanhoMaximoTitulo)
        {
            throw new ExcecaoDeDominio(
                $"O título do álbum deve possuir no máximo {TamanhoMaximoTitulo} caracteres.");
        }

        Titulo = tituloNormalizado;
    }

    public void AlterarAnoLancamento(int anoLancamento)
    {
        int anoAtual = DateTime.UtcNow.Year;

        if (anoLancamento < AnoMinimoLancamento ||
            anoLancamento > anoAtual)
        {
            throw new ExcecaoDeDominio(
                $"O ano de lançamento deve estar entre {AnoMinimoLancamento} e {anoAtual}.");
        }

        AnoLancamento = anoLancamento;
    }

    public void AlterarCaminhoCapa(string caminhoCapa)
    {
        if (string.IsNullOrWhiteSpace(caminhoCapa))
        {
            throw new ExcecaoDeDominio(
                "O caminho da capa do álbum é obrigatório.");
        }

        string caminhoNormalizado = caminhoCapa.Trim();

        if (caminhoNormalizado.Length > TamanhoMaximoCaminhoCapa)
        {
            throw new ExcecaoDeDominio(
                $"O caminho da capa deve possuir no máximo {TamanhoMaximoCaminhoCapa} caracteres.");
        }

        CaminhoCapa = caminhoNormalizado;
    }
}