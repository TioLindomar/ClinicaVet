using ClinicaVet.Application.Services;
using ClinicaVet.Domain.Exceptions;
using ClinicaVet.Web.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace ClinicaVet.Web.Controllers.Api
{
    // API da entidade pai (opcional no trabalho, mas já deixei pronta)
    [ApiController]
    [Route("api/[controller]")]
    public class TutoresController : ControllerBase
    {
        private readonly TutorService _tutorService;

        public TutoresController(TutorService tutorService)
        {
            _tutorService = tutorService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TutorResponseDto>>> Listar()
        {
            var tutores = await _tutorService.ListarAsync();
            return Ok(tutores.Select(TutorResponseDto.DeEntidade));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TutorResponseDto>> ObterPorId(int id)
        {
            var tutor = await _tutorService.ObterAsync(id);
            if (tutor == null)
                return NotFound(new { mensagem = "Tutor não encontrado." });

            return Ok(TutorResponseDto.DeEntidade(tutor));
        }

        [HttpPost]
        public async Task<ActionResult<TutorResponseDto>> Criar([FromBody] TutorRequestDto dto)
        {
            try
            {
                var tutor = await _tutorService.CriarAsync(dto.ParaEntidade());
                return CreatedAtAction(nameof(ObterPorId), new { id = tutor.Id }, TutorResponseDto.DeEntidade(tutor));
            }
            catch (RegraNegocioException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TutorResponseDto>> Atualizar(int id, [FromBody] TutorRequestDto dto)
        {
            try
            {
                await _tutorService.AtualizarAsync(id, dto.ParaEntidade());
                var tutor = await _tutorService.ObterAsync(id);
                return Ok(TutorResponseDto.DeEntidade(tutor!));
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

        [HttpDelete("{id}")]
        public async Task<IActionResult> Excluir(int id)
        {
            try
            {
                await _tutorService.ExcluirAsync(id);
                return NoContent();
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
    }
}
