namespace Backend.Middleware
{
    using Microsoft.AspNetCore.Http.HttpResults;
    using System;
	using System.Diagnostics;

	public class DontCrashMiddleware
	{
		private readonly RequestDelegate _next;

		public DontCrashMiddleware(RequestDelegate next)
		{
			_next = next;
		}

		public async Task Invoke(HttpContext httpContext)
		{
			Stopwatch sw = Stopwatch.StartNew();
			await Console.Out.WriteLineAsync($"Middleware Invoked");
			try
			{
				sw.Stop();
				long elapsedMillis = sw.ElapsedMilliseconds;
				await Console.Out.WriteLineAsync($"Task completed flawless-- Elapsed Time {elapsedMillis} ms.");
				await _next(httpContext);
			}
			catch (Exception ex)
			{

				await Console.Out.WriteLineAsync("Following exception caught by Middleware!!!!");
				await Console.Out.WriteLineAsync($"Error : {ex.ToString()}");
				sw.Stop();
				long elapsedMillis = sw.ElapsedMilliseconds;
				await Console.Out.WriteLineAsync($"Task failed-- Elapsed Time {elapsedMillis} ms.");


                httpContext.Response.StatusCode = 404; // Unauthorized
                await httpContext.Response.WriteAsync("[MIDDLEWARE LOGS] Error:" + ex.Message);

                return;
                //// Return a NotFound response
                //httpContext.Response.StatusCode = StatusCodes.Status404NotFound;
                //await httpContext.Response.WriteAsync("Resource not found");
                //httpContext.Response.StatusCode = StatusCodes.Status423Locked;
                //await httpContext.Response.WriteAsync("Resource not found");

            }

        }




	public static class DontCrashMiddlewareExtension
	{
		public static IApplicationBuilder UseDontCrashMiddleware(this IApplicationBuilder builder)
		{
			return builder.UseMiddleware<Middleware.DontCrashMiddleware>();
		}
	}




}
