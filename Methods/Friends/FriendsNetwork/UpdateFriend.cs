using Backend.Methods.Users;
using Backend.Modules;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Threading.Tasks;
using System.Xml.Linq;


public class UpdateFriend
{
    private readonly string _connectionString;

    public UpdateFriend(string connectionString)
    {
        _connectionString = connectionString;
    }
    /// <summary>
    /// SETS USERS AS BLOCKED
    /// </summary>
    /// <param name="user_id"></param>
    /// <param name="user_id1"></param>
    /// <returns></returns>
    public async Task<bool> BLOCK(int user_id, int user_id1 )
    {
        bool blocked_oneside = false;
        bool blocked_twoside = false;
        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            string query = @"
                    UPDATE friends_network
                    SET status = 'BLOCKER'
                    WHERE user_id=@UserId AND user_id1=@UserId1";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserId", user_id);
                command.Parameters.AddWithValue("@UserId1", user_id1);
                int rowsAffected = await command.ExecuteNonQueryAsync();
                blocked_oneside = rowsAffected > 0;
            }

            query = @"
                    UPDATE friends_network
                    SET status = 'BLOCKED'
                    WHERE user_id=@UserId1 AND user_id1=@UserId";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserId", user_id);
                command.Parameters.AddWithValue("@UserId1", user_id1);
                int rowsAffected = await command.ExecuteNonQueryAsync();
                blocked_twoside = rowsAffected > 0;
            }
        }
        return blocked_oneside && blocked_twoside;
    }

    public async Task<bool> UNBLOCK(int user_id, int user_id1)
    {
        bool unblocked_oneside = false;
        bool unblocked_secondside = false;
        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            string query = @"
                    DELETE FROM friends_network
                    WHERE user_id = @UserId AND user_id1 = @UserId1";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserId", user_id);
                command.Parameters.AddWithValue("@UserId1", user_id1);
                int rowsAffected = await command.ExecuteNonQueryAsync();
                unblocked_oneside = rowsAffected > 0;
            }

            query = @"
                    DELETE FROM friends_network
                    WHERE user_id = @UserId1 AND user_id1 = @UserId";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserId", user_id);
                command.Parameters.AddWithValue("@UserId1", user_id1);
                int rowsAffected = await command.ExecuteNonQueryAsync();
                unblocked_secondside = rowsAffected > 0;
            }
        }
        return unblocked_oneside && unblocked_secondside;
    }
}
