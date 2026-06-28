using PlataformaMusical.Aplicacao.Modelos.Usuarios;

namespace PlataformaMusical.Aplicacao.Interfaces.Servicos;

public interface IServicoDeCadastroDeUsuario
{
    Task<UsuarioCadastradoResposta> CadastrarAsync(
        CadastrarUsuarioEntrada entrada,
        CancellationToken cancellationToken = default);
}