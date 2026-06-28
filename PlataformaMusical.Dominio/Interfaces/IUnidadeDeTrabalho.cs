namespace PlataformaMusical.Dominio.Interfaces;

public interface IUnidadeDeTrabalho
{
    Task<int> SalvarAlteracoesAsync(
        CancellationToken cancellationToken = default);
}