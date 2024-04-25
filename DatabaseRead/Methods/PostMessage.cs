using DatabaseRead.Modules;
using MySql.Data.MySqlClient;

namespace DatabaseRead.Methods
{
	public class PostMessageMethod
	{
		private Message _message;
		private string _connectionString;
		public PostMessageMethod(string connectionString, Message message)
		{
			this._message = message;
			this._connectionString = connectionString;
		}

		public async Task<string> PostMessage()
		{
			try
			{
				using (MySqlConnection connection = new MySqlConnection(this._connectionString))
				{
					connection.Open();
					string query = "INSERT INTO messages (sender_id, receiver_id, content, date) " +
								   "VALUES (@senderId, @receiverId, @content, @date)";
					using (MySqlCommand command = new MySqlCommand(query, connection))
					{
						command.Parameters.AddWithValue("@senderId", this._message.senderId);
						command.Parameters.AddWithValue("@receiverId", this._message.receiverId);
						command.Parameters.AddWithValue("@content", this._message.content);
						command.Parameters.AddWithValue("@date", DateTime.Now);

						command.ExecuteNonQuery();
						return "done";
					}
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.ToString());
				return ex.Message.ToString();
			}

		}
	}
}



