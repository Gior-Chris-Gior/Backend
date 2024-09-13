
using Backend.Modules;
using MySql.Data.MySqlClient;



namespace Backend.Methods

{
	public class GetConvo
	{
		private MySqlConnection _connection;
		private string _connectionString;

		public GetConvo(string connectionString)
		{
			this._connectionString = connectionString;
		}

		public async Task<Message> GetLastMessage(int senderId, int recepeintId)
		{
			Message message = new Message();
			try
			{
				this._connection = new MySqlConnection(this._connectionString);
				await this._connection.OpenAsync();
				string sqlQuery = $"SELECT * from messages where sender_id = {senderId} AND receiver_id = {recepeintId} ORDER BY date DESC LIMIT 1 ";


				using (MySqlCommand command = new MySqlCommand(sqlQuery, this._connection))
				{
					using (MySqlDataReader reader = command.ExecuteReader())
					{
						// Check if the reader has rows
						if (reader.HasRows)
						{

							// Iterate through the rows
							while (reader.Read())
							{

								message.senderId = reader.GetInt32(0);
								message.receiverId = reader.GetInt32(1);
								message.content = reader.GetString(2);
								message.date = reader.GetString(3);


							}

						}
					}
				}
				return message;

			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.ToString());
				return null;
			}

		}

		//to fetch whole convo and not one died parts, giorgouls is a bombastic side eye
		public async Task<List<Message>?> GetConversation(int senderId, int recepeintId, int? count)
		{
			List<Message> messages = new List<Message>();
			try
			{
				this._connection = new MySqlConnection(this._connectionString);
				await this._connection.OpenAsync();
				string sqlQuery = "hallo";
				if (count != null)
				{
					sqlQuery = $"SELECT * from messages where sender_id = {senderId} AND receiver_id = {recepeintId} ORDER BY date LIMIT {count} ";
				}
				else
				{
					sqlQuery = $"SELECT * from messages where sender_id = {senderId} AND receiver_id = {recepeintId} ORDER BY date LIMIT 1 ";
				}

				using (MySqlCommand command = new MySqlCommand(sqlQuery, this._connection))
				{
					using (MySqlDataReader reader = command.ExecuteReader())
					{
						// Check if the reader has rows
						if (reader.HasRows)
						{
							// Iterate through the rows
							while (reader.Read())
							{
								Message message = new Message();
								message.senderId = reader.GetInt32(0);
								message.receiverId = reader.GetInt32(1);
								message.content = reader.GetString(2);
								message.date = reader.GetString(3);
								message.id = reader.GetInt32(4);
								messages.Add(message);

							}
						}
						else
						{
							Console.WriteLine("empty table");
							return (null);
						}
					}
				}
				return messages;
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.ToString());
				return null;
			}

		}
	}
}
