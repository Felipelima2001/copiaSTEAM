using copiaSTEAM.Models;
using copiaSTEAM.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace copiaSTEAM.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BibliotecaController : ControllerBase
    {
        private readonly IBibliotecaRepository _bibliotecaRepository;

        public BibliotecaController(IBibliotecaRepository bibliotecaRepository)
        {
            _bibliotecaRepository = bibliotecaRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Biblioteca>>> GetBibliotecas()
        {
            var bibliotecas = await _bibliotecaRepository.GetAllAsync();
            return Ok(bibliotecas);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Biblioteca>> GetBiblioteca(int id)
        {
            var biblioteca = await _bibliotecaRepository.GetByIdAsync(id);
            return biblioteca is null ? NotFound() : Ok(biblioteca);
        }

        [HttpPost]
        public async Task<ActionResult<Biblioteca>> CreateBiblioteca([FromBody] Biblioteca biblioteca)
        {
            try
            {
                await _bibliotecaRepository.AddAsync(biblioteca);
                return CreatedAtAction(nameof(GetBiblioteca), new { id = biblioteca.Id }, biblioteca);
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
        public async Task<IActionResult> UpdateBiblioteca(int id, [FromBody] Biblioteca biblioteca)
        {
            if (id != biblioteca.Id)
            {
                return BadRequest("O id da rota deve corresponder ao id da biblioteca.");
            }

            var existing = await _bibliotecaRepository.GetByIdAsync(id);
            if (existing is null)
            {
                return NotFound();
            }

            try
            {
                await _bibliotecaRepository.UpdateAsync(biblioteca);
                return NoContent();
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

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBiblioteca(int id)
        {
            var biblioteca = await _bibliotecaRepository.GetByIdAsync(id);
            if (biblioteca is null)
            {
                return NotFound();
            }

            await _bibliotecaRepository.DeleteAsync(biblioteca);
            return NoContent();
        }
    }
}
