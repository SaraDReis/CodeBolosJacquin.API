using CodeBolosJacquin.API.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodeBolosJacquin.API.Controllers
{
    //data anottation
    [Produces("application/json")] //para só funcionar em objetos do tipo json, ou seja, só aceita requisições com json
    [Route("api/[controller]")]
    [ApiController]
    public class UploadController : ControllerBase
    {
        
        private readonly IWebHostEnvironment _environment;
        //Contrutor para receber o ambiente de hospedagem
        public UploadController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        //endpoint para imagens
        [HttpPost]
        [Consumes("multipart/form-data")] //para aceitar arquivos enviados em formato multipart/form-data
        public async Task<IActionResult> Upload([FromForm] UploadRequestViewModel request) //[FromForm] significa que os dados que eu passar vão ser fornecidos pelo corpo da requisição
        {
            var file = request.File; //pega o arquivo enviado pelo user

            if (file == null || file.Length == 0)
                return BadRequest("Arquivo não informado ou vazio.");

            var uploadsFolder = Path.Combine(_environment.ContentRootPath, "Uploads");

            //criar caso não encontre o diretorio/pasta, ele ira criar
            Directory.CreateDirectory(uploadsFolder);

            var fileName = Path.GetFileName(file.FileName);

            var filePath = Path.Combine(uploadsFolder, fileName); //aqui ocorre como se fosse uma concatenação com os nomes, dentro da pasta uploads

            await using var fileStream = System.IO.File.Create(filePath); //uisng serve para fazer uma operação temporaria, assim que carregar ele remove da memoria

            await file.CopyToAsync(fileStream);

            //vai retornar no post de um novo bolo esse caminho
            //essa var vai armazenar o caminho de forma relativa, ou seja, o caminho é esse, mas oq muda é o fileName/nome da imagem
            var relativePath = $"Uploads/{fileName}";

            return Ok(new
            {
                //fez o caminho, retornou na pasta e ficou o caminho p imagem
                CaminhoImagem = relativePath
            });
            
        }
    }
}
