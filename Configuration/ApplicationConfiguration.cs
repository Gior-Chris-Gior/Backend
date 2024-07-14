namespace Backend.Configuration
{
	using Backend.Interfaces;
	using System;
	using System.IO;

	public class ApplicationConfiguration : IApplicationConfiguration
	{
		public string connectionString { get; set; }
		public string encoderSecret { get; set; }

		public ApplicationConfiguration()
		{
			// Load connection string from text file
			connectionString = LoadConnectionString();
			encoderSecret = LoadEncoderSecret();
		}

		private string LoadConnectionString()
		{
			try
			{
                string workingDirectory = Environment.CurrentDirectory;
				string path = Path.Combine(workingDirectory, "Configuration\\sqlconfig.txt");
                return File.ReadAllText(path).Trim();
			}
			catch (Exception ex)
			{
				// File not found
				Console.WriteLine($"Error loading connection string: {ex.Message}");
				return "";
			}
		}

		private string LoadEncoderSecret()
		{
            try
            {
                string workingDirectory = Environment.CurrentDirectory;
                string path = Path.Combine(workingDirectory, "Configuration\\encoderSecret.txt");
                return File.ReadAllText(path).Trim();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading encoder secret: {ex.Message}");
                return "";
            }
        }
	}
}
