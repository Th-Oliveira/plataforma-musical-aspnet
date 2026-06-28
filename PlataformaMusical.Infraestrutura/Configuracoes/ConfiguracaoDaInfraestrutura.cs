using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using PlataformaMusical.Dominio.Interfaces;
using PlataformaMusical.Infraestrutura.Dados;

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

        return servicos;
    }
}