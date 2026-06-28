using PlataformaMusical.Dominio.Excecoes;

namespace PlataformaMusical.Dominio.Entidades;

public class ItemListaReproducao
{
    public int ListaReproducaoId { get; private set; }

    public int MusicaId { get; private set; }

    public DateTime DataAdicao { get; private set; }

    private ItemListaReproducao()
    {
    }

    public ItemListaReproducao(
        int listaReproducaoId,
        int musicaId)
    {
        ValidarListaReproducao(listaReproducaoId);
        ValidarMusica(musicaId);

        ListaReproducaoId = listaReproducaoId;
        MusicaId = musicaId;
        DataAdicao = DateTime.UtcNow;
    }

    private static void ValidarListaReproducao(
        int listaReproducaoId)
    {
        if (listaReproducaoId <= 0)
        {
            throw new ExcecaoDeDominio(
                "O identificador da lista de reprodução é inválido.");
        }
    }

    private static void ValidarMusica(int musicaId)
    {
        if (musicaId <= 0)
        {
            throw new ExcecaoDeDominio(
                "O identificador da música é inválido.");
        }
    }
}