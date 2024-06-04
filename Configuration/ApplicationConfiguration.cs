namespace Backend.Configuration
{
	using Backend.Interfaces;
	using System;
	using System.IO;

	public class ApplicationConfiguration : IApplicationConfiguration
	{
		public string ConnectionString { get => "server=ls-4d948f657b2b098eb64f63fbe0a0a866cde68d7c.csozwguafcz0.eu-central-1.rds.amazonaws.com;uid=dbmasteruser;pwd=Ogiorgouleinaimiapapia;database=mydb"; }
		public string connectionString { get; set; }

		public ApplicationConfiguration()
		{
			// Load connection string from text file
			connectionString = LoadConnectionString();
		}

		private string LoadConnectionString()
		{
			try
			{



				string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "sqlconfig.txt");
				return File.ReadAllText(filePath).Trim();
			}
			catch (Exception ex)
			{
				// Handle exception (e.g., file not found, unable to read file)
				Console.WriteLine($"Error loading connection string: {ex.Message}");
				return null;
			}
		}
	}
}
