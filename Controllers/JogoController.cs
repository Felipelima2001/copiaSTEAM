using copiaSTEAM.Models;
using copiaSTEAM.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace copiaSTEAM.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JogoController : ControllerBase
    {
        private readonly IJogoRepository _jogoRepository;

        public JogoController(IJogoRepository jogoRepository)
        {
            _jogoRepository = jogoRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Jogo>>> GetJogos()
        {
            var jogos = await _jogoRepository.GetAllAsync();
            return Ok(jogos);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Jogo>> GetJogo(int id)
        {
            var jogo = await _jogoRepository.GetByIdAsync(id);
            return jogo is null ? NotFound() : Ok(jogo);
        }

        [HttpPost]
        public async Task<ActionResult<Jogo>> CreateJogo([FromBody] Jogo jogo)
        {
            try
            {
                await _jogoRepository.AddAsync(jogo);
                return CreatedAtAction(nameof(GetJogo), new { id = jogo.Id }, jogo);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateJogo(int id, [FromBody] Jogo jogo)
        {
            if (id != jogo.Id)
            {
                return BadRequest("O id da rota deve corresponder ao id do jogo.");
            }

            if (!await _jogoRepository.JogoExistsAsync(id))
            {
                return NotFound();
            }

            try
            {
                await _jogoRepository.UpdateAsync(jogo);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteJogo(int id)
        {
            var jogo = await _jogoRepository.GetByIdAsync(id);
            if (jogo is null)
            {
                return NotFound();
            }

            try
            {
                await _jogoRepository.DeleteAsync(jogo);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return Conflict(ex.Message);
            }
        }
    }
}
