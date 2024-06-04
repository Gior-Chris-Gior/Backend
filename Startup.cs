using Backend.Configuration;
using Backend.Interfaces;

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
		}



		public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
		{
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

