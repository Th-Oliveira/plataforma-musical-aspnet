using PlataformaMusical.Dominio.Excecoes;

namespace PlataformaMusical.Dominio.Entidades;

public class BandaFavorita
{
    public int UsuarioId { get; private set; }

    public int BandaId { get; private set; }

    public DateTime DataFavoritacao { get; private set; }

    private BandaFavorita()
    {
    }

    public BandaFavorita(
        int usuarioId,
        int bandaId)
    {
        ValidarUsuario(usuarioId);
        ValidarBanda(bandaId);

        UsuarioId = usuarioId;
        BandaId = bandaId;
        DataFavoritacao = DateTime.UtcNow;
    }

    private static void ValidarUsuario(int usuarioId)
    {
        if (usuarioId <= 0)
        {
            throw new ExcecaoDeDominio(
                "O identificador do usuário é inválido.");
        }
    }

    private static void ValidarBanda(int bandaId)
    {
        if (bandaId <= 0)
        {
            throw new ExcecaoDeDominio(
                "O identificador da banda é inválido.");
        }
    }
}