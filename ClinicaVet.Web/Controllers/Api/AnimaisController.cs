using ClinicaVet.Application.Services;
using ClinicaVet.Domain.Exceptions;
using ClinicaVet.Web.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVet.Web.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnimaisController : ControllerBase
    {
        private readonly AnimalService _animalService;

        public AnimaisController(AnimalService animalService)
        {
            _animalService = animalService;
        }

        // GET api/animais
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AnimalResponseDto>>> Listar()
        {
            var animais = await _animalService.ListarAsync();
            return Ok(animais.Select(AnimalResponseDto.DeEntidade));
        }

        // GET api/animais/5
        [HttpGet("{id}")]
        public async Task<ActionResult<AnimalResponseDto>> ObterPorId(int id)
        {
            var animal = await _animalService.ObterAsync(id);
            if (animal == null)
                return NotFound(new { mensagem = "Animal não encontrado." });

            return Ok(AnimalResponseDto.DeEntidade(animal));
        }

        // POST api/animais
        [HttpPost]
        public async Task<ActionResult<AnimalResponseDto>> Criar([FromBody] AnimalRequestDto dto)
        {
            try
            {
                var animal = await _animalService.CriarAsync(dto.ParaEntidade());

                // busca de novo pra vir com o nome do tutor
                var criado = await _animalService.ObterAsync(animal.Id);
                return CreatedAtAction(nameof(ObterPorId), new { id = animal.Id }, AnimalResponseDto.DeEntidade(criado!));
            }
            catch (RegraNegocioException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        // PUT api/animais/5
        [HttpPut("{id}")]
        public async Task<ActionResult<AnimalResponseDto>> Atualizar(int id, [FromBody] AnimalRequestDto dto)
        {
            try
            {
                await _animalService.AtualizarAsync(id, dto.ParaEntidade());
                var atualizado = await _animalService.ObterAsync(id);
                return Ok(AnimalResponseDto.DeEntidade(atualizado!));
            }
            catch (NaoEncontradoException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (RegraNegocioException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        // DELETE api/animais/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Excluir(int id)
        {
            try
            {
                await _animalService.ExcluirAsync(id);
                return NoContent();
            }
            catch (NaoEncontradoException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
        }
    }
}
