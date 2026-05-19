using CodeBolosJacquin.API.ViewModels;

namespace CodeBolosJacquin.API.Interfaces
{
    public interface IBoloRepository
    {
        //IEnumerable quer dizer que é uma lista mais simplificada pois não tem aqueles metodos como Add, ToList... é somente para resposta, por isso não será necessario usar estes metodos
        //é um tipo mais otimizado para lidar com dados
        Task<IEnumerable<BoloResponseViewModel>> ListarTodosAsync();


        // ? : pode ser nulo
        Task<BoloResponseViewModel?> BuscarPorIdAsync(int id);


        //sem interrogação pois não pode ser nulo, tem que retornar um bolo
        Task<BoloResponseViewModel> CadastrarAsync(BoloRequestViewModel bolo);


        Task<bool> AtualizarAsync(int id, BoloRequestViewModel bolo);

        Task<bool> RemoverAsync(int id);
    }
}
