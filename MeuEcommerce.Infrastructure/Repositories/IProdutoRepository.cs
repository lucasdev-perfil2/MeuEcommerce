using MeuEcommerce.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace MeuEcommerce.Infrastructure.Repositories
{
    public interface IProdutoRepository
    {
        Task<IEnumerable<Produto>> GetAllAsync();
        Task<Produto?> GetByIdAsync(int id);
        Task<Produto> AddAsync(Produto produto);
        Task UpdateAsync(Produto produto);
        Task DeleteAsync(int id);
    }
}
