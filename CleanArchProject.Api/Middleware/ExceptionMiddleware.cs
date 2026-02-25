namespace CleanArchProject.Api.Middleware;

public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    public ExceptionMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        try { await _next(context); }
        catch (Exception ex)
        {
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = ex switch
            {
                FluentValidation.ValidationException => 400,
                _ => 500
            };
            // رجع الإيرور بشكل منظم JSON
            await context.Response.WriteAsJsonAsync(new { error = ex.Message });
        }
    }
}