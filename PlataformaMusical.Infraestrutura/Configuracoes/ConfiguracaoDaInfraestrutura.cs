using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PlataformaMusical.Dominio.Interfaces;
using PlataformaMusical.Infraestrutura.Dados;
using PlataformaMusical.Dominio.Interfaces.Repositorios;
using PlataformaMusical.Infraestrutura.Repositorios;
using PlataformaMusical.Aplicacao.Interfaces.Seguranca;
using PlataformaMusical.Infraestrutura.Seguranca;
using PlataformaMusical.Aplicacao.Interfaces.Transacoes;
using PlataformaMusical.Infraestrutura.Integracoes.Transacoes;

namespace PlataformaMusical.Infraestrutura.Configuracoes;

public static class ConfiguracaoDaInfraestrutura
{
    public static IServiceCollection AdicionarInfraestrutura(
        this IServiceCollection servicos,
        string stringDeConexao)
    {
        if (string.IsNullOrWhiteSpace(stringDeConexao))
        {
            throw new InvalidOperationException(
                "A string de conexão do banco de dados não foi configurada.");
        }

        servicos.AddDbContext<ContextoPlataformaMusical>(
            opcoes =>
                opcoes.UseSqlServer(stringDeConexao));

        servicos.AddScoped<IUnidadeDeTrabalho>(
            provedorDeServicos =>
                provedorDeServicos.GetRequiredService<
                    ContextoPlataformaMusical>());

        servicos.AddScoped<
            IRepositorioDeUsuarios,
            RepositorioDeUsuarios>();

        servicos.AddScoped<
            IRepositorioDePlanos,
            RepositorioDePlanos>();

        servicos.AddScoped<
            IRepositorioDeAssinaturas,
            RepositorioDeAssinaturas>();

        servicos.AddScoped<
            IRepositorioDeTransacoes,
            RepositorioDeTransacoes>();

        servicos.AddScoped<
            IRepositorioDeBandas,
            RepositorioDeBandas>();

        servicos.AddScoped<
            IRepositorioDeAlbuns,
            RepositorioDeAlbuns>();

        servicos.AddScoped<
            IRepositorioDeMusicas,
            RepositorioDeMusicas>();

        servicos.AddScoped<
            IRepositorioDeMusicasFavoritas,
            RepositorioDeMusicasFavoritas>();

        servicos.AddScoped<
            IRepositorioDeBandasFavoritas,
            RepositorioDeBandasFavoritas>();

        servicos.AddScoped<
            IRepositorioDeListasReproducao,
            RepositorioDeListasReproducao>();

        servicos.AddScoped<
            IRepositorioDeItensListaReproducao,
            RepositorioDeItensListaReproducao>();    
        
        servicos.AddScoped<
            IProvedorDeHashDeSenha,
            ProvedorDeHashDeSenha>();

        servicos.AddScoped<
            IGatewayDeAutorizacaoDeTransacao,
            GatewayDeAutorizacaoDeTransacaoSimulado>();    

        return servicos;
    }
}