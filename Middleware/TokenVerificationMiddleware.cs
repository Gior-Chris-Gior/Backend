namespace Backend.Middleware
{

	public class TokenVerificationMiddleware
	{
		//TODO: DECODE TOKEN AND CHECK IF IT CORRESPONDS TO THE USER
		private readonly RequestDelegate _next;

		public TokenVerificationMiddleware(RequestDelegate next)
		{
			_next = next;
		}

		public async Task InvokeAsync(HttpContext context)
		{
			await Console.Out.WriteLineAsync("token verification Middleware invoked");
			// Check if the request is for the login endpoint
			if (context.Request.Path.StartsWithSegments("/login"))
			{
				await _next(context);
				return;
			}

			if (context.Request.Path.StartsWithSegments("/swagger"))
			{
				await _next(context);
				return;
			}




			if (!context.Request.Headers.ContainsKey("token"))
			{
				context.Response.StatusCode = 401; // Unauthorized
				await context.Response.WriteAsync("Special token is missing.");
				return;
			}
			else
			{
				await _next(context);
				return;
			}
			//not sure if it should be here
			await _next(context);
		}
	}

	public static class TokenVerificationMiddlewareExtensions
	{
		public static IApplicationBuilder UseTokenVerificationMiddleware(this IApplicationBuilder builder)
		{
			return builder.UseMiddleware<TokenVerificationMiddleware>();
		}
	}


}
