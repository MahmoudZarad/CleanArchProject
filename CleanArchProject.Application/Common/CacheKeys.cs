namespace CleanArchProject.Application.Common;

public static class CacheKeys
{
    public static string ProductKey(int id) => $"product-{id}";
    public static string AllProducts => "all-products-list";
}