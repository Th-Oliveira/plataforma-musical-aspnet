using PlataformaMusical.Dominio.Excecoes;

namespace PlataformaMusical.Dominio.Entidades;

public class Musica
{
    public const int TamanhoMaximoTitulo = 200;
    public const int TamanhoMaximoCaminhoArquivo = 500;

    public int Id { get; private set; }

    public int AlbumId { get; private set; }

    public string Titulo { get; private set; } = string.Empty;

    public int DuracaoEmSegundos { get; private set; }

    public string CaminhoArquivo { get; private set; } = string.Empty;

    private Musica()
    {
    }

    public Musica(
        int albumId,
        string titulo,
        int duracaoEmSegundos,
        string caminhoArquivo)
    {
        AlterarAlbum(albumId);
        AlterarTitulo(titulo);
        AlterarDuracao(duracaoEmSegundos);
        AlterarCaminhoArquivo(caminhoArquivo);
    }

    public void AlterarAlbum(int albumId)
    {
        if (albumId <= 0)
        {
            throw new ExcecaoDeDominio(
                "O identificador do álbum é inválido.");
        }

        AlbumId = albumId;
    }

    public void AlterarTitulo(string titulo)
    {
        if (string.IsNullOrWhiteSpace(titulo))
        {
            throw new ExcecaoDeDominio(
                "O título da música é obrigatório.");
        }

        string tituloNormalizado = titulo.Trim();

        if (tituloNormalizado.Length > TamanhoMaximoTitulo)
        {
            throw new ExcecaoDeDominio(
                $"O título da música deve possuir no máximo {TamanhoMaximoTitulo} caracteres.");
        }

        Titulo = tituloNormalizado;
    }

    public void AlterarDuracao(int duracaoEmSegundos)
    {
        if (duracaoEmSegundos <= 0)
        {
            throw new ExcecaoDeDominio(
                "A duração da música deve ser maior que zero.");
        }

        DuracaoEmSegundos = duracaoEmSegundos;
    }

    public void AlterarCaminhoArquivo(string caminhoArquivo)
    {
        if (string.IsNullOrWhiteSpace(caminhoArquivo))
        {
            throw new ExcecaoDeDominio(
                "O caminho do arquivo da música é obrigatório.");
        }

        string caminhoNormalizado = caminhoArquivo.Trim();

        if (caminhoNormalizado.Length > TamanhoMaximoCaminhoArquivo)
        {
            throw new ExcecaoDeDominio(
                $"O caminho do arquivo deve possuir no máximo {TamanhoMaximoCaminhoArquivo} caracteres.");
        }

        CaminhoArquivo = caminhoNormalizado;
    }
}