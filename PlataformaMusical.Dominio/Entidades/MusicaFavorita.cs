using PlataformaMusical.Dominio.Excecoes;

namespace PlataformaMusical.Dominio.Entidades;

public class MusicaFavorita
{
    public int UsuarioId { get; private set; }

    public int MusicaId { get; private set; }

    public DateTime DataFavoritacao { get; private set; }

    private MusicaFavorita()
    {
    }

    public MusicaFavorita(
        int usuarioId,
        int musicaId)
    {
        ValidarUsuario(usuarioId);
        ValidarMusica(musicaId);

        UsuarioId = usuarioId;
        MusicaId = musicaId;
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

    private static void ValidarMusica(int musicaId)
    {
        if (musicaId <= 0)
        {
            throw new ExcecaoDeDominio(
                "O identificador da música é inválido.");
        }
    }
}