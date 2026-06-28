using PlataformaMusical.Aplicacao.Modelos.Usuarios;

namespace PlataformaMusical.Aplicacao.Interfaces.Servicos;

public interface IServicoDeAutenticacao
{
    Task<UsuarioAutenticadoResposta> RealizarLoginAsync(
        RealizarLoginEntrada entrada,
        CancellationToken cancellationToken = default);
}