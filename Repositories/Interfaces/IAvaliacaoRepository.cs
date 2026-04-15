using copiaSTEAM.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace copiaSTEAM.Repositories.Interfaces
{
    public interface IAvaliacaoRepository
    {
        Task<IEnumerable<Avaliacao>> GetAllAsync();
        Task<Avaliacao?> GetByIdAsync(int id);
        Task AddAsync(Avaliacao avaliacao);
        Task UpdateAsync(Avaliacao avaliacao);
        Task DeleteAsync(Avaliacao avaliacao);
        Task<double> GetMediaAsync(int jogoId);
    }
}
