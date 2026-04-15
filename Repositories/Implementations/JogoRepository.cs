using copiaSTEAM.Data;
using copiaSTEAM.Models;
using copiaSTEAM.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace copiaSTEAM.Repositories.Implementations
{
    public class JogoRepository : IJogoRepository
    {
        private readonly AppDbContext _context;

        public JogoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Jogo>> GetAllAsync()
        {
            return await _context.Jogos.AsNoTracking().ToListAsync();
        }

        public async Task<Jogo?> GetByIdAsync(int id)
        {
            return await _context.Jogos.FindAsync(id);
        }

        public async Task AddAsync(Jogo jogo)
        {
            if (jogo.Preco < 0)
            {
                throw new ArgumentException("Preço do jogo não pode ser negativo.");
            }

            await _context.Jogos.AddAsync(jogo);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Jogo jogo)
        {
            if (jogo.Preco < 0)
            {
                throw new ArgumentException("Preço do jogo não pode ser negativo.");
            }

            _context.Jogos.Update(jogo);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Jogo jogo)
        {
            if (await HasAvaliacoesAsync(jogo.Id))
            {
                throw new InvalidOperationException("Não é possível deletar um jogo que possui avaliações.");
            }

            _context.Jogos.Remove(jogo);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> JogoExistsAsync(int id)
        {
            return await _context.Jogos.AnyAsync(j => j.Id == id);
        }

        public async Task<bool> HasAvaliacoesAsync(int jogoId)
        {
            return await _context.Avaliacoes.AnyAsync(a => a.JogoId == jogoId);
        }
    }
}
