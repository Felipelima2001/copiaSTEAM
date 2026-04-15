using copiaSTEAM.Models;
using copiaSTEAM.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace copiaSTEAM.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AvaliacaoController : ControllerBase
    {
        private readonly IAvaliacaoRepository _avaliacaoRepository;

        public AvaliacaoController(IAvaliacaoRepository avaliacaoRepository)
        {
            _avaliacaoRepository = avaliacaoRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Avaliacao>>> GetAvaliacoes()
        {
            var avaliacoes = await _avaliacaoRepository.GetAllAsync();
            return Ok(avaliacoes);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Avaliacao>> GetAvaliacao(int id)
        {
            var avaliacao = await _avaliacaoRepository.GetByIdAsync(id);
            return avaliacao is null ? NotFound() : Ok(avaliacao);
        }

        [HttpPost]
        public async Task<ActionResult<Avaliacao>> CreateAvaliacao([FromBody] Avaliacao avaliacao)
        {
            try
            {
                await _avaliacaoRepository.AddAsync(avaliacao);
                return CreatedAtAction(nameof(GetAvaliacao), new { id = avaliacao.Id }, avaliacao);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAvaliacao(int id, [FromBody] Avaliacao avaliacao)
        {
            if (id != avaliacao.Id)
            {
                return BadRequest("O id da rota deve corresponder ao id da avaliação.");
            }

            var existing = await _avaliacaoRepository.GetByIdAsync(id);
            if (existing is null)
            {
                return NotFound();
            }

            try
            {
                existing.Nota = avaliacao.Nota;
                await _avaliacaoRepository.UpdateAsync(existing);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAvaliacao(int id)
        {
            var avaliacao = await _avaliacaoRepository.GetByIdAsync(id);
            if (avaliacao is null)
            {
                return NotFound();
            }

            await _avaliacaoRepository.DeleteAsync(avaliacao);
            return NoContent();
        }

        [HttpGet("jogo/{jogoId}/media")]
        public async Task<ActionResult<object>> GetMediaAvaliacao(int jogoId)
        {
            try
            {
                var media = await _avaliacaoRepository.GetMediaAsync(jogoId);
                return Ok(new { JogoId = jogoId, Media = Math.Round(media, 2) });
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(ex.Message);
            }
        }
    }
}
