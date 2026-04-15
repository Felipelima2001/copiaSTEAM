using copiaSTEAM.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace copiaSTEAM.Repositories.Interfaces
{
    public interface IBibliotecaRepository
    {
        Task<IEnumerable<Biblioteca>> GetAllAsync();
        Task<Biblioteca?> GetByIdAsync(int id);
        Task AddAsync(Biblioteca biblioteca);
        Task UpdateAsync(Biblioteca biblioteca);
        Task DeleteAsync(Biblioteca biblioteca);
        Task<bool> ExistsAsync(int usuarioId, int jogoId);
    }
}
