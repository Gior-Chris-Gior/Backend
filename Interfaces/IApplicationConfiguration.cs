namespace Backend.Interfaces
{

	public interface IApplicationConfiguration
	{
		public string connectionString { get; set; }
		public string encoderSecret { get; set; }
	}
}
