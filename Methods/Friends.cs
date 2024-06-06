using MySql.Data.MySqlClient;
using System.Data;



namespace Backend.Methods

{

	public class Friends
	{
		/// <summary>
		/// General Notes + Constructor
		/// </summary>
		private MySqlConnection _connection;
		private string _connectionString;

		public Friends(string connectionString)
		{
			this._connectionString = connectionString;
		}

		/// <summary>
		/// returns a friends list, please check querry
		/// list when ok, null when internal error, 000000 as single key when user has no freinds but no error occured
		/// </summary>
		public async Task<List<int>> FriendsList(int userId)
		{
			List<int> friends = new List<int>();
			try
			{
				this._connection = new MySqlConnection(this._connectionString);
				await this._connection.OpenAsync();
				string sqlQuery = $"(SELECT user_id1 FROM friends WHERE user_id2 = {userId}) UNION (SELECT user_id2 AS friend_id FROM friends WHERE user_id1 = {userId};)";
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

								friends.Add(reader.GetInt32(0));

							}

						}
						else
						{
							friends.Add(000000); //indicates zero friends, since null represents internal error. In case where list has only one value and its 000000 then user has yet no friends
						}
					}
				}
				return friends;

			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.ToString());
				return null;
			}

		}


		/// <summary>
		/// returns the active friend requests towards the user
		/// </summary>
		public async Task<List<int>> PendingFriendRequests(int userId)
		{

			List<int> pendingFriendRequests = new List<int>();
			try
			{
				this._connection = new MySqlConnection(this._connectionString);
				await this._connection.OpenAsync();
				string sqlQuery = $"(SELECT user_id1 FROM freindRequests WHERE user_id2 = {userId}) UNION (SELECT user_id2 AS friendRequests FROM friends WHERE user_id1 = {userId};)";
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

								pendingFriendRequests.Add(reader.GetInt32(0));

							}

						}
						else
						{
							pendingFriendRequests.Add(000000); //indicates zero friend requests towards the user, since null represents internal error. In case where list has only one value and its 000000 then user has no active friend requests
						}
					}
				}
				return pendingFriendRequests;

			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.ToString());
				return null;
			}


		}

		/// <summary>
		/// returns the friend requests, the user sent to others
		/// </summary>
		public async Task<List<int>> SentFriendRequests(int userId)
		{
			List<int> sentFriendRequests = new List<int>();
			try
			{
				this._connection = new MySqlConnection(this._connectionString);
				await this._connection.OpenAsync();
				string sqlQuery = $"(SELECT user_id1 FROM freindRequests WHERE user_id2 = {userId}) UNION (SELECT user_id2 AS friendRequests FROM friends WHERE user_id1 = {userId};)";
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

								sentFriendRequests.Add(reader.GetInt32(0));

							}

						}
						else
						{
							sentFriendRequests.Add(000000); //indicates zero friend requests towards the user, since null represents internal error. In case where list has only one value and its 000000 then user has no active friend requests
						}
					}
				}
				return sentFriendRequests;

			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.ToString());
				return null;
			}

		}


		/// <summary>
		/// returns the active friend requests towards the user
		/// TRUE TO ACCEPT, FALSE TO REJECT -> 0 success, 1 sql denial,  2 internal error
		/// </summary>
		public async Task<int> HandleRequest(int userId, int userId1, bool handle)
		{
			try
			{
				this._connection = new MySqlConnection(this._connectionString);
				await this._connection.OpenAsync();

				string sqlQuery;
				MySqlCommand command;
				int rowsAffected;

				if (handle)
				{
					// Accept the request, move them to friends
					sqlQuery = $"INSERT INTO friends (user_id, friend_id) VALUES ({userId}, {userId1}), ({userId1}, {userId})";
					command = new MySqlCommand(sqlQuery, this._connection);
					await command.ExecuteNonQueryAsync();
				}

				// Delete the friend request
				sqlQuery = $"DELETE FROM friend_requests WHERE user_id = {userId} AND other_id = {userId1}";
				command = new MySqlCommand(sqlQuery, this._connection);
				rowsAffected = await command.ExecuteNonQueryAsync();

				if (rowsAffected == 0)
				{
					return 1; // Failed to affect any rows
				}
				else
				{
					return 0; // Succeeded
				}
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.ToString());
				return 2; // Internal error
			}
			finally
			{
				if (this._connection != null && this._connection.State == ConnectionState.Open)
				{
					this._connection.Close();
				}
			}
		}

		/// <summary>
		/// RETURNS 1 if succes, 2 if alreay exists, 3 if internal error
		/// </summary>
		public async Task<int> SendFriendRequest(int userId, int userId2)
		{
			try
			{
				this._connection = new MySqlConnection(this._connectionString);
				await this._connection.OpenAsync();

				// Check if the friend request already exists
				string checkQuery = $"SELECT COUNT(*) FROM friend_requests WHERE user_id = {userId} AND other_id = {userId2}";
				MySqlCommand checkCommand = new MySqlCommand(checkQuery, this._connection);
				int existingRequests = Convert.ToInt32(await checkCommand.ExecuteScalarAsync());

				if (existingRequests > 0)
				{
					return 2; // Request already exists
				}

				// Insert the friend request
				string insertQuery = $"INSERT INTO friend_requests (user_id, other_id) VALUES ({userId}, {userId2})";
				MySqlCommand insertCommand = new MySqlCommand(insertQuery, this._connection);
				int rowsAffected = await insertCommand.ExecuteNonQueryAsync();

				return 1; // Return true if at least one row was affected
			}
			catch (Exception ex)
			{
				Console.WriteLine(ex.ToString());
				return 3; // Failed to send friend request
			}
			finally
			{
				if (this._connection != null && this._connection.State == ConnectionState.Open)
				{
					this._connection.Close();
				}
			}
		}
	}
}
