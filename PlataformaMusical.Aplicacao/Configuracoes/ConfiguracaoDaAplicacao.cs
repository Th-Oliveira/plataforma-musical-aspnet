using Microsoft.Extensions.DependencyInjection;
using PlataformaMusical.Aplicacao.Interfaces.Servicos;
using PlataformaMusical.Aplicacao.Servicos;

namespace PlataformaMusical.Aplicacao.Configuracoes;

public static class ConfiguracaoDaAplicacao
{
    public static IServiceCollection AdicionarAplicacao(
        this IServiceCollection servicos)
    {
        servicos.AddScoped<
            IServicoDeCadastroDeUsuario,
            ServicoDeCadastroDeUsuario>();

            servicos.AddScoped<
            IServicoDeAutenticacao,
            ServicoDeAutenticacao>();

            servicos.AddScoped<
            IServicoDePlanos,
            ServicoDePlanos>();

            servicos.AddScoped<
            IServicoDeContratacaoDePlano,
            ServicoDeContratacaoDePlano>();

            servicos.AddScoped<
            IServicoDeConsultaDoUsuario,
            ServicoDeConsultaDoUsuario>();

            servicos.AddScoped<
            IServicoDeCatalogo,
            ServicoDeCatalogo>();

            servicos.AddScoped<
            IServicoDeFavoritos,
            ServicoDeFavoritos>();

            servicos.AddScoped<
            IServicoDeListasReproducao,
            ServicoDeListasReproducao>();

        return servicos;
    }
}