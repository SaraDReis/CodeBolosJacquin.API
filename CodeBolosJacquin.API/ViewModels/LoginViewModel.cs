using System.ComponentModel.DataAnnotations;

namespace CodeBolosJacquin.API.ViewModels
{
    public class LoginViewModel
    {
        [Required (ErrorMessage = "O email é obrigátorio.")]
        [EmailAddress] //já configura as exigencias para ser um email válido
        public string Email { get; set; } = null!; //não pode ser nulo, por isso o null!, isso é só para o compilador não reclamar


        [Required (ErrorMessage = "A senha é obrigátoria.")]
        public string Senha { get; set; }

    }
}
