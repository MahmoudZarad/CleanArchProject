using CleanArchProject.Domain.Entities;
using CleanArchProject.Domain.Interfaces;
using CleanArchProject.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CleanArchProject.Infrastructure.Repositories;

public class ProductRepository : GenericRepository<Product>, IProductRepository
{
    public ProductRepository(ApplicationDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<bool> IsProductNameUnique(string name)
    {
        return !await _dbContext.Products.AnyAsync(p => p.Name == name);
    }
}