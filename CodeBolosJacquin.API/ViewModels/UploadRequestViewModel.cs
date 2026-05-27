namespace CodeBolosJacquin.API.ViewModels
{
    public class UploadRequestViewModel
    {
        //IFormFile: interface de arquivos, converte imagem em bytes, ou seja, é o tipo de dado que representa um arquivo enviado em uma requisição HTTP
        public IFormFile File { get; set; } = default!; //default!; para dizer que não pode ser nulo
    }
}
