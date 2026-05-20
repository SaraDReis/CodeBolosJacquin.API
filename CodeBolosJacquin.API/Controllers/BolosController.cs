using CodeBolosJacquin.API.Interfaces;
using CodeBolosJacquin.API.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CodeBolosJacquin.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BolosController : ControllerBase
    {

        private readonly IBoloRepository _boloRepository;

        public BolosController(IBoloRepository boloRepository)
        {
            _boloRepository = boloRepository;
        }

        //listar todos os bolos:
        [HttpGet]
        public async Task<IActionResult> Get() //get é o nome que demos a ele, poderia ser um nome mais especifico, poremestamos testando nomes variados por agr
        {
            try
            {
                var bolos = await _boloRepository.ListarTodosAsync();
                return Ok(bolos);
            }
            catch(Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao listar os bolos", erro = ex.Message });
            }
        }

        //listar por id:
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            try
            {
                var bolo = await _boloRepository.BuscarPorIdAsync(id);
                if (bolo == null)
                    return NotFound(new { mensagem = "Bolo não encontrado" });

                return Ok(bolo);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao obter o bolo", erro = ex.Message });
            }
        }


        //Atualizar:
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, BoloRequestViewModel request)
        {
            if(!ModelState.IsValid) //verificar se os dados no corpo da requeição não forem validos
                return BadRequest(ModelState); //retorna um status 400 com os erros de validação

            try
            {
                var resultado = await _boloRepository.AtualizarAsync(id, request);

                if (!resultado)
                    return NotFound(new { mensagem = "Bolo não encontrado" });



            return NoContent(); //retorna um status 204 indicando que a atualização foi bem-sucedida

            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
             
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { mensagem = "Erro ao atualizar o bolo", erro = ex.Message });
            }
        }




    }
}
