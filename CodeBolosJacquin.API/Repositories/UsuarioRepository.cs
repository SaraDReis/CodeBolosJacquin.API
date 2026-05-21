using CodeBolosJacquin.API.Context;
using CodeBolosJacquin.API.Domains;
using CodeBolosJacquin.API.Interfaces;
using CodeBolosJacquin.API.ViewModels;

namespace CodeBolosJacquin.API.Repositories
{
    public class UsuarioRepository : IUsuarioRepository //interface herdada
    {


        private readonly BolosJacquinContext _context;

        //construtor:
        public UsuarioRepository(BolosJacquinContext context)
        {
            _context = context;
        }


        //classe:
        public Task<Usuario?> ValidarEmailESenhaAsync(LoginViewModel login)
        {
            throw new NotImplementedException();
        }


    }
}
