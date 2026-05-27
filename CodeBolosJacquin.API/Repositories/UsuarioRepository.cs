using CodeBolosJacquin.API.Context;
using CodeBolosJacquin.API.Domains;
using CodeBolosJacquin.API.Interfaces;
using CodeBolosJacquin.API.Utils;
using CodeBolosJacquin.API.ViewModels;
using Microsoft.EntityFrameworkCore;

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
        public async Task<Usuario?> ValidarEmailESenhaAsync(LoginViewModel login)
        {
            var usuario = await _context.Usuarios
                    .FirstOrDefaultAsync(U => U.Email == login.Email); //verificando se o email existe
            if (usuario == null)
                return null; //se user for nulo, retona nulo

            //verificar se senha já foi transformada em hash:
            if (SenhaUtils.EstaHashada(usuario.Senha)) //se senha já passou pelo processo de hash
            {
                //verificar entre os hashs se a senha bate
                if (SenhaUtils.VerificarSenha(login.Senha, usuario.Senha))
                    return usuario; //retorna usuario se o hash de senha consta no banco de dados

                return null;
            }
            else
            {
                if (usuario.Senha == login.Senha)
                {
                    usuario.Senha = SenhaUtils.HashSenha(login.Senha);
                    await _context.SaveChangesAsync(); //sempre que há alteração nas informações do banco de dados, é necessário salvar as alterações
                    return usuario; 
                    
                }
                return null;
            }




        }


    }
}
