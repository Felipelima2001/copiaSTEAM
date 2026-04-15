using copiaSTEAM.Data;
using copiaSTEAM.Models;
using copiaSTEAM.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace copiaSTEAM.Repositories.Implementations
{
    public class BibliotecaRepository : IBibliotecaRepository
    {
        private readonly AppDbContext _context;

        public BibliotecaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Biblioteca>> GetAllAsync()
        {
            return await _context.Bibliotecas
                .Include(b => b.Usuario)
                .Include(b => b.Jogo)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Biblioteca?> GetByIdAsync(int id)
        {
            return await _context.Bibliotecas
                .Include(b => b.Usuario)
                .Include(b => b.Jogo)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task AddAsync(Biblioteca biblioteca)
        {
            if (!await _context.Usuarios.AnyAsync(u => u.Id == biblioteca.UsuarioId))
            {
                throw new InvalidOperationException("Usuário não encontrado.");
            }

            if (!await _context.Jogos.AnyAsync(j => j.Id == biblioteca.JogoId))
            {
                throw new InvalidOperationException("Jogo não encontrado.");
            }

            if (await ExistsAsync(biblioteca.UsuarioId, biblioteca.JogoId))
            {
                throw new InvalidOperationException("O mesmo jogo já está na biblioteca deste usuário.");
            }

            await _context.Bibliotecas.AddAsync(biblioteca);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Biblioteca biblioteca)
        {
            var existing = await _context.Bibliotecas.FindAsync(biblioteca.Id);
            if (existing is null)
            {
                throw new InvalidOperationException("Biblioteca não encontrada.");
            }

            if (!await _context.Usuarios.AnyAsync(u => u.Id == biblioteca.UsuarioId))
            {
                throw new InvalidOperationException("Usuário não encontrado.");
            }

            if (!await _context.Jogos.AnyAsync(j => j.Id == biblioteca.JogoId))
            {
                throw new InvalidOperationException("Jogo não encontrado.");
            }

            if ((existing.UsuarioId != biblioteca.UsuarioId || existing.JogoId != biblioteca.JogoId) &&
                await ExistsAsync(biblioteca.UsuarioId, biblioteca.JogoId))
            {
                throw new InvalidOperationException("O mesmo jogo já está na biblioteca deste usuário.");
            }

            existing.UsuarioId = biblioteca.UsuarioId;
            existing.JogoId = biblioteca.JogoId;
            _context.Bibliotecas.Update(existing);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Biblioteca biblioteca)
        {
            _context.Bibliotecas.Remove(biblioteca);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int usuarioId, int jogoId)
        {
            return await _context.Bibliotecas.AnyAsync(b => b.UsuarioId == usuarioId && b.JogoId == jogoId);
        }
    }
}
