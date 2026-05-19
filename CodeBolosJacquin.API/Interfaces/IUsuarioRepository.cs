using CodeBolosJacquin.API.Domains;
using CodeBolosJacquin.API.ViewModels;

namespace CodeBolosJacquin.API.Interfaces
{
    public interface IUsuarioRepository
    {
        // ? : pode ser nulo, visto que pode ser um login invalido/com dados incorretos
        Task<Usuario?> ValidarEmailESenhaAsync(LoginViewModel login); //objeto login do tipo LoginViewModel
    }
}
