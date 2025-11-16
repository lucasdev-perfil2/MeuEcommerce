using MeuEcommerce.Application.DTOs;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace MeuEcommerce.Application.Services
{
    public interface IProdutoService
    {
        Task<IEnumerable<ProdutoDto>> GetAllAsync();
        Task<ProdutoDto?> GetByIdAsync(int id);
        Task<ProdutoDto> CreateAsync(ProdutoDto dto);
        Task<bool> UpdateAsync(int id, ProdutoDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
