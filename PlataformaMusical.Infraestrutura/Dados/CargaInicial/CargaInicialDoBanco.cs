using Microsoft.EntityFrameworkCore;
using PlataformaMusical.Dominio.Entidades;

namespace PlataformaMusical.Infraestrutura.Dados.CargaInicial;

public static class CargaInicialDoBanco
{
    public static void AdicionarCargaInicial(
        this ModelBuilder construtorDeModelos)
    {
        AdicionarPlanos(construtorDeModelos);
        AdicionarBandas(construtorDeModelos);
        AdicionarAlbuns(construtorDeModelos);
        AdicionarMusicas(construtorDeModelos);
    }

    private static void AdicionarPlanos(
        ModelBuilder construtorDeModelos)
    {
        construtorDeModelos
            .Entity<Plano>()
            .HasData(
                new
                {
                    Id = 1,
                    Nome = "Básico",
                    Descricao =
                        "Plano individual com acesso ao catálogo musical e criação de listas de reprodução.",
                    Valor = 9.90m,
                    EstaAtivo = true
                },
                new
                {
                    Id = 2,
                    Nome = "Premium",
                    Descricao =
                        "Plano com acesso completo ao catálogo, favoritos e listas de reprodução personalizadas.",
                    Valor = 19.90m,
                    EstaAtivo = true
                },
                new
                {
                    Id = 3,
                    Nome = "Família",
                    Descricao =
                        "Plano destinado ao uso familiar, com acesso completo às funcionalidades da plataforma.",
                    Valor = 29.90m,
                    EstaAtivo = true
                });
    }

    private static void AdicionarBandas(
        ModelBuilder construtorDeModelos)
    {
        construtorDeModelos
            .Entity<Banda>()
            .HasData(
                new
                {
                    Id = 1,
                    Nome = "Aurora Urbana",
                    Descricao =
                        "Banda de pop alternativo inspirada no cotidiano das grandes cidades.",
                    CaminhoImagem =
                        "/midias/imagens/bandas/aurora-urbana.svg"
                },
                new
                {
                    Id = 2,
                    Nome = "Horizonte Azul",
                    Descricao =
                        "Grupo instrumental com composições inspiradas no mar e em paisagens naturais.",
                    CaminhoImagem =
                        "/midias/imagens/bandas/horizonte-azul.svg"
                },
                new
                {
                    Id = 3,
                    Nome = "Circuito Lunar",
                    Descricao =
                        "Banda de música eletrônica com sonoridade espacial e experimental.",
                    CaminhoImagem =
                        "/midias/imagens/bandas/circuito-lunar.svg"
                });
    }

    private static void AdicionarAlbuns(
        ModelBuilder construtorDeModelos)
    {
        construtorDeModelos
            .Entity<Album>()
            .HasData(
                new
                {
                    Id = 1,
                    BandaId = 1,
                    Titulo = "Luzes da Cidade",
                    AnoLancamento = 2024,
                    CaminhoCapa =
                        "/midias/imagens/albuns/luzes-da-cidade.svg"
                },
                new
                {
                    Id = 2,
                    BandaId = 1,
                    Titulo = "Entre Ruas",
                    AnoLancamento = 2025,
                    CaminhoCapa =
                        "/midias/imagens/albuns/entre-ruas.svg"
                },
                new
                {
                    Id = 3,
                    BandaId = 2,
                    Titulo = "Mar Aberto",
                    AnoLancamento = 2023,
                    CaminhoCapa =
                        "/midias/imagens/albuns/mar-aberto.svg"
                },
                new
                {
                    Id = 4,
                    BandaId = 3,
                    Titulo = "Órbita",
                    AnoLancamento = 2025,
                    CaminhoCapa =
                        "/midias/imagens/albuns/orbita.svg"
                });
    }

    private static void AdicionarMusicas(
        ModelBuilder construtorDeModelos)
    {
        construtorDeModelos
            .Entity<Musica>()
            .HasData(
                new
                {
                    Id = 1,
                    AlbumId = 1,
                    Titulo = "Primeira Luz",
                    DuracaoEmSegundos = 192,
                    CaminhoArquivo =
                        "/midias/musicas/primeira-luz.wav"
                },
                new
                {
                    Id = 2,
                    AlbumId = 1,
                    Titulo = "Cidade Acordada",
                    DuracaoEmSegundos = 215,
                    CaminhoArquivo =
                        "/midias/musicas/cidade-acordada.wav"
                },
                new
                {
                    Id = 3,
                    AlbumId = 2,
                    Titulo = "Passos no Asfalto",
                    DuracaoEmSegundos = 204,
                    CaminhoArquivo =
                        "/midias/musicas/passos-no-asfalto.wav"
                },
                new
                {
                    Id = 4,
                    AlbumId = 2,
                    Titulo = "Último Trem",
                    DuracaoEmSegundos = 228,
                    CaminhoArquivo =
                        "/midias/musicas/ultimo-trem.wav"
                },
                new
                {
                    Id = 5,
                    AlbumId = 3,
                    Titulo = "Horizonte Distante",
                    DuracaoEmSegundos = 210,
                    CaminhoArquivo =
                        "/midias/musicas/horizonte-distante.wav"
                },
                new
                {
                    Id = 6,
                    AlbumId = 3,
                    Titulo = "Vento do Norte",
                    DuracaoEmSegundos = 198,
                    CaminhoArquivo =
                        "/midias/musicas/vento-do-norte.wav"
                },
                new
                {
                    Id = 7,
                    AlbumId = 4,
                    Titulo = "Gravidade Zero",
                    DuracaoEmSegundos = 222,
                    CaminhoArquivo =
                        "/midias/musicas/gravidade-zero.wav"
                },
                new
                {
                    Id = 8,
                    AlbumId = 4,
                    Titulo = "Sinais da Lua",
                    DuracaoEmSegundos = 206,
                    CaminhoArquivo =
                        "/midias/musicas/sinais-da-lua.wav"
                });
    }
}