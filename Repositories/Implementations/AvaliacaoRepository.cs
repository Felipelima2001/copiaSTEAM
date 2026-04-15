using copiaSTEAM.Data;
using copiaSTEAM.Models;
using copiaSTEAM.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace copiaSTEAM.Repositories.Implementations
{
    public class AvaliacaoRepository : IAvaliacaoRepository
    {
        private readonly AppDbContext _context;

        public AvaliacaoRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Avaliacao>> GetAllAsync()
        {
            return await _context.Avaliacoes
                .Include(a => a.Usuario)
                .Include(a => a.Jogo)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Avaliacao?> GetByIdAsync(int id)
        {
            return await _context.Avaliacoes
                .Include(a => a.Usuario)
                .Include(a => a.Jogo)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task AddAsync(Avaliacao avaliacao)
        {
            if (avaliacao.Nota < 0 || avaliacao.Nota > 10)
            {
                throw new ArgumentException("A nota deve estar entre 0 e 10.");
            }

            if (!await _context.Usuarios.AnyAsync(u => u.Id == avaliacao.UsuarioId))
            {
                throw new InvalidOperationException("Usuário não encontrado.");
            }

            if (!await _context.Jogos.AnyAsync(j => j.Id == avaliacao.JogoId))
            {
                throw new InvalidOperationException("Jogo não encontrado.");
            }

            if (!await _context.Bibliotecas.AnyAsync(b => b.UsuarioId == avaliacao.UsuarioId && b.JogoId == avaliacao.JogoId))
            {
                throw new InvalidOperationException("Usuário só pode avaliar jogos que estão na sua biblioteca.");
            }

            if (await _context.Avaliacoes.AnyAsync(a => a.UsuarioId == avaliacao.UsuarioId && a.JogoId == avaliacao.JogoId))
            {
                throw new InvalidOperationException("Este jogo já foi avaliado por este usuário.");
            }

            await _context.Avaliacoes.AddAsync(avaliacao);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Avaliacao avaliacao)
        {
            if (avaliacao.Nota < 0 || avaliacao.Nota > 10)
            {
                throw new ArgumentException("A nota deve estar entre 0 e 10.");
            }

            _context.Avaliacoes.Update(avaliacao);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Avaliacao avaliacao)
        {
            _context.Avaliacoes.Remove(avaliacao);
            await _context.SaveChangesAsync();
        }

        public async Task<double> GetMediaAsync(int jogoId)
        {
            var jogoExists = await _context.Jogos.AnyAsync(j => j.Id == jogoId);
            if (!jogoExists)
            {
                throw new InvalidOperationException("Jogo não encontrado.");
            }

            var notas = await _context.Avaliacoes
                .Where(a => a.JogoId == jogoId)
                .Select(a => a.Nota)
                .ToListAsync();

            return notas.Count == 0 ? 0 : notas.Average();
        }
    }
}
