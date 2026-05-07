using MeuProjeto.Models;

namespace MeuProjeto.interfaces
{
    public interface IUsuarioRepositorio
    {
        LoginViewModel Validar(string email, string senha);

        void CriarConta(LoginViewModel usuario);
    }
}