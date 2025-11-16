using Microsoft.EntityFrameworkCore;
using MeuEcommerce.Domain.Entities;

namespace MeuEcommerce.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) {}
        public DbSet<Produto> Produtos => Set<Produto>();
    }
}
