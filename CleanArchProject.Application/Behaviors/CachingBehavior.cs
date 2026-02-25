using CleanArchProject.Application.Interfaces;
using MediatR;
using Microsoft.Extensions.Caching.Distributed; // التغيير هنا
using System.Text.Json; // عشان نحول الـ Object لـ JSON
using System.Diagnostics;

namespace CleanArchProject.Application.Behaviors;

public class CachingBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : ICachableQuery
{
    private readonly IDistributedCache _cache;

    public CachingBehavior(IDistributedCache cache) => _cache = cache;

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        var stopwatch = Stopwatch.StartNew();

        // Get cached data from Redis
        var cachedData = await _cache.GetStringAsync(request.CacheKey, ct);

        if (cachedData != null)
        {
            stopwatch.Stop();
            Console.WriteLine($"[REDIS HIT]: {request.CacheKey} ({stopwatch.ElapsedMilliseconds} ms)");

            // Deserialize the cached JSON data back to the expected response type
            return JsonSerializer.Deserialize<TResponse>(cachedData)!;
        }
        // If not in cache, proceed to the next handler and cache the result
        var response = await next();

        // Cache the response in Redis with an expiration time
        var cacheOptions = new DistributedCacheEntryOptions
        {
            AbsoluteExpirationRelativeToNow = request.Expiration ?? TimeSpan.FromMinutes(5)
        };

        // Serialize the response to JSON before caching
        var serializedData = JsonSerializer.Serialize(response);
        await _cache.SetStringAsync(request.CacheKey, serializedData, cacheOptions, ct);

        stopwatch.Stop();
        Console.WriteLine($"[REDIS MISS]: {request.CacheKey}. Added to Redis in {stopwatch.ElapsedMilliseconds} ms.");

        return response;
    }
}