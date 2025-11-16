using Microsoft.EntityFrameworkCore;
using MeuEcommerce.Domain.Entities;
using MeuEcommerce.Infrastructure.Data;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace MeuEcommerce.Infrastructure.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly AppDbContext _ctx;
        public async Task<IEnumerable<Produto>> GetAllAsync() => await _ctx.Produtos.ToListAsync();
        public async Task<Produto?> GetByIdAsync(int id) => await _ctx.Produtos.FindAsync(id);
        public async Task<Produto> AddAsync(Produto p) { _ctx.Produtos.Add(p); await _ctx.SaveChangesAsync(); return p; }
        public async Task UpdateAsync(Produto p){ _ctx.Produtos.Update(p); await _ctx.SaveChangesAsync();}
        public async Task DeleteAsync(int id){ var p=await _ctx.Produtos.FindAsync(id); if(p!=null){_ctx.Produtos.Remove(p); await _ctx.SaveChangesAsync();}}

        Task<IEnumerable<Produto>> IProdutoRepository.GetAllAsync()
        {
            throw new System.NotImplementedException();
        }

        Task<Produto> IProdutoRepository.GetByIdAsync(int id)
        {
            throw new System.NotImplementedException();
        }

        Task<Produto> IProdutoRepository.AddAsync(Produto produto)
        {
            throw new System.NotImplementedException();
        }

        Task IProdutoRepository.UpdateAsync(Produto produto)
        {
            throw new System.NotImplementedException();
        }

        Task IProdutoRepository.DeleteAsync(int id)
        {
            throw new System.NotImplementedException();
        }
    }
}
