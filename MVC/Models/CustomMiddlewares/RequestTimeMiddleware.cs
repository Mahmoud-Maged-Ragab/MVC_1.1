using System.Diagnostics;

namespace MVC.Models.CustomMiddlewares
{
    public class RequestTimeMiddleware
    {
        private readonly RequestDelegate _next;

        public RequestTimeMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            Stopwatch stopwatch = Stopwatch.StartNew();

            await _next(context);

            stopwatch.Stop();

            Console.WriteLine(
                $"{context.Request.Path} -- {stopwatch.ElapsedMilliseconds} ms"
            );
        }
    }
}