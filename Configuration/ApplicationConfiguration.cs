namespace Backend.Configuration
{
	using Backend.Interfaces;
	using System;
	using System.IO;

	public class ApplicationConfiguration : IApplicationConfiguration
	{
		public string ConnectionString { get; }

		public ApplicationConfiguration()
		{
			// Load connection string from text file
			ConnectionString = LoadConnectionString();
		}

		private string LoadConnectionString()
		{
			try
			{
				// Replace "ConnectionString.txt" with the actual name of your text file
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
