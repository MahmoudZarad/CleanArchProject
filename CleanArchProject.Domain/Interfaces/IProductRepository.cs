namespace CleanArchProject.Domain.Interfaces;

public interface IProductRepository : IGenericRepository<Entities.Product>
{
    Task<bool> IsProductNameUnique(string name);
}