using CleanArchProject.Domain.Interfaces;
using CleanArchProject.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CleanArchProject.Infrastructure.Repositories;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly ApplicationDbContext _dbContext;

    public GenericRepository(ApplicationDbContext dbContext) => _dbContext = dbContext;

    public async Task<T?> GetByIdAsync(int id) => await _dbContext.Set<T>().FindAsync(id);

    public async Task<IReadOnlyList<T>> GetAllAsync() => await _dbContext.Set<T>().ToListAsync();

    public async Task AddAsync(T entity) => await _dbContext.Set<T>().AddAsync(entity);

    public async Task Update(T entity) => _dbContext.Entry(entity).State = EntityState.Modified;

    public async Task Delete(T entity) => _dbContext.Set<T>().Remove(entity);
}