using Backend.Configuration;
using Backend.Interfaces;
using Backend.Methods.Users;
using JWT;
using JWT.Algorithms;
using JWT.Exceptions;
using JWT.Serializers;
using Microsoft.AspNetCore.DataProtection;

namespace Backend.Middleware
{

	public class TokenVerificationMiddleware
	{
		private readonly RequestDelegate _next;
		private readonly string _encoderSecret;

		private readonly getUser _userService;

		public TokenVerificationMiddleware(RequestDelegate next, IApplicationConfiguration appConfig)
		{
			_next = next;
			_encoderSecret = appConfig.encoderSecret;
			_userService = new getUser(appConfig.connectionString);
		}

		public async Task InvokeAsync(HttpContext context)
		{
			await Console.Out.WriteLineAsync("token verification Middleware invoked");
			// Check if the request is for the login endpoint
			if (context.Request.Path.StartsWithSegments("/api/users/login"))
			{
				await _next(context);
				return;
			}

			if (context.Request.Path.StartsWithSegments("/api/users/SignUp"))
			{
				await _next(context);
				return;
			}

			if (context.Request.Path.StartsWithSegments("/swagger"))
			{
				await _next(context);
				return;
			}

            if (context.Request.Path.StartsWithSegments("/ping"))
            {
                await _next(context);
                return;
            }

            if (!context.Request.Headers.ContainsKey("token"))
			{
				context.Response.StatusCode = 401; // Unauthorized
				await context.Response.WriteAsync("JWT is missing.");
				return;
			}
			else
			{
				// Validate token for protected routes.
				var token = context.Request.Headers["token"];
				var payload = new Dictionary<string, object>();
				try
				{
					IJsonSerializer serializer = new JsonNetSerializer();
					IDateTimeProvider provider = new UtcDateTimeProvider();
					IJwtValidator validator = new JwtValidator(serializer, provider);
					IBase64UrlEncoder urlEncoder = new JwtBase64UrlEncoder();
					IJwtAlgorithm algorithm = new HMACSHA256Algorithm();
					IJwtDecoder decoder = new JwtDecoder(serializer, validator, urlEncoder, algorithm);
					var json = decoder.Decode(token, _encoderSecret);
					payload = decoder.DecodeToObject<Dictionary<string, object>>(token, _encoderSecret);
                }
                catch (TokenNotYetValidException)
				{
					context.Response.StatusCode = 401;
					await context.Response.WriteAsync("JWT not yet valid.");
					return;
				}
				catch (TokenExpiredException)
				{
					context.Response.StatusCode = 401;
					await context.Response.WriteAsync("JWT expired.");
					return;
				}
				catch (SignatureVerificationException)
				{
					context.Response.StatusCode = 401;
                    await context.Response.WriteAsync("JWT has invalid signature.");
					return;
                }
				int requestId = -1;
				int requestRole = -1;
				try
				{
					requestId = Int32.Parse(context.Request.Headers["userId"]);
					requestRole = Int32.Parse(context.Request.Headers["role"]);
				}
				catch (FormatException)
				{
                    context.Response.StatusCode = 400;
                    await context.Response.WriteAsync("Invalid request User ID / Role.");
					return;
                }
				long tokenId = (long)payload["id"];
				if (requestId != tokenId)
				{
					context.Response.StatusCode = 401;
					await context.Response.WriteAsync("Request User ID / token User ID mismatch.");
					return;
				}
                long roleFromToken = (long)payload["role"];
                if (context.Request.Path.StartsWithSegments("/ping/admin"))
                {
					
					if (roleFromToken != 1)
					{
						context.Response.StatusCode = 401;
						await context.Response.WriteAsync("You do not have access to this resource.");
						return;
					}
                    await _next(context);
                    return;
                }

				if (context.Request.Path.StartsWithSegments("/api/moderator"))
				{
					if (roleFromToken != 1)
					{

						context.Response.StatusCode = 401;
						await context.Response.WriteAsync("You do not have access to this resource.");
						return;
					}
					await _next(context);
					return;
				}
                await _next(context);
                return;
            

                  

// 				if (context.Request.Path.StartsWithSegments("/api/notifications"))
// 				{
// 					// Extract the 'id' parameter from the query string
// 					if (context.Request.Query.TryGetValue("id", out var idValue))
// 					{
// 						// Convert the id to an integer if needed
// 						if (int.TryParse(idValue, out int userId))
// 						{

// 							// Check if the id matches the tokenId
// 							if (userId != tokenId)
// 							{
// 								context.Response.StatusCode = 401; // Unauthorized
// 								await context.Response.WriteAsync("This user has no access to notification of other users");
// 								return;
// 							}
// 						}
// 						else
// 						{
// 							context.Response.StatusCode = 400; // Bad Request
// 							await context.Response.WriteAsync("Invalid id format");
// 							return;
// 						}
// 					}
// 					else
// 					{
// 						context.Response.StatusCode = 400; // Bad Request
// 						await context.Response.WriteAsync("Id parameter is missing");
// 						return;
// 					}




					await _next(context);
					return;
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
