namespace PlataformaMusical.Aplicacao.Interfaces.Seguranca;

public interface IProvedorDeHashDeSenha
{
    string GerarHash(string senha);

    bool Verificar(
        string senha,
        string senhaHash);
}