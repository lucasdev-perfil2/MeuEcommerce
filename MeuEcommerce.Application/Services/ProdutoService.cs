using MeuEcommerce.Application.DTOs;
using MeuEcommerce.Infrastructure.Repositories;
using MeuEcommerce.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace MeuEcommerce.Application.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly IProdutoRepository _repo;
        public ProdutoService(IProdutoRepository repo)=>_repo=repo;

        public async Task<IEnumerable<ProdutoDto>> GetAllAsync() =>
            (await _repo.GetAllAsync()).Select(p=> new ProdutoDto{
                Id=p.Id,Name=p.Name,Description=p.Description,Price=p.Price,StockQuantity=p.StockQuantity});

        public async Task<ProdutoDto?> GetByIdAsync(int id){
            var p=await _repo.GetByIdAsync(id);
            return p==null?null:new ProdutoDto{Id=p.Id,Name=p.Name,Description=p.Description,Price=p.Price,StockQuantity=p.StockQuantity};
        }

        public async Task<ProdutoDto> CreateAsync(ProdutoDto dto){
            var p=new Produto{Name=dto.Name,Description=dto.Description,Price=dto.Price,StockQuantity=dto.StockQuantity};
            await _repo.AddAsync(p); dto.Id=p.Id; return dto;
        }

        public async Task<bool> UpdateAsync(int id, ProdutoDto dto){
            var p=await _repo.GetByIdAsync(id);
            if(p==null)return false;
            p.Name=dto.Name;p.Description=dto.Description;p.Price=dto.Price;p.StockQuantity=dto.StockQuantity;
            await _repo.UpdateAsync(p); return true;
        }

        public async Task<bool> DeleteAsync(int id){
            var p=await _repo.GetByIdAsync(id); if(p==null)return false;
            await _repo.DeleteAsync(id); return true;
        }
    }
}
