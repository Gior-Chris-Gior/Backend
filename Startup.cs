
using Backend.Configuration;
using Backend.Interfaces;
using Backend.Middleware;


namespace DatabaseCommunication
{
	public class Startup
	{
		public Startup(IConfiguration configuration)
		{
			Configuration = configuration;
		}

		public IConfiguration Configuration { get; }

		public void ConfigureServices(IServiceCollection services)
		{
			// Register the database connection service as a singleton
			//services.AddSingleton<IDatabaseConnectService, DatabaseConnectService>();

			services.AddSingleton<IApplicationConfiguration, ApplicationConfiguration>();

			services.AddControllers();
            services.AddCors(options =>
				{
					options.AddPolicy("AllowAll", builder =>
						builder.AllowAnyHeader().AllowAnyMethod().AllowCredentials().AllowAnyOrigin());
				}
			);
        }

		public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
		{
            app.UseCors("AllowAll");
            //app.UseTokenVerificationMiddleware();
			app.UseDontCrashMiddleware();

			if (env.IsDevelopment())
			{
				app.UseDeveloperExceptionPage();
			}

			app.UseRouting();

			app.UseEndpoints(endpoints =>
			{
				endpoints.MapControllers();
			});

        }
	}
}

