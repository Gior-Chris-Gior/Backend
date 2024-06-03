namespace Backend.Interfaces
{

	public interface IApplicationConfiguration
	{
		string ConnectionString { get; }
		public string connectionString { get; set; }
	}


}
