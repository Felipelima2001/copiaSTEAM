using copiaSTEAM.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace copiaSTEAM.Repositories.Interfaces
{
    public interface IJogoRepository
    {
        Task<IEnumerable<Jogo>> GetAllAsync();
        Task<Jogo?> GetByIdAsync(int id);
        Task AddAsync(Jogo jogo);
        Task UpdateAsync(Jogo jogo);
        Task DeleteAsync(Jogo jogo);
        Task<bool> JogoExistsAsync(int id);
        Task<bool> HasAvaliacoesAsync(int jogoId);
    }
}
