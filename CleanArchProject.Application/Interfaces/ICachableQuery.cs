namespace CleanArchProject.Application.Interfaces;

public interface ICachableQuery
{
    string CacheKey { get; }
    TimeSpan? Expiration { get; }
}