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


public class DeleteFriend
{
    private readonly string _connectionString;

    public DeleteFriend(string connectionString)
    {
        _connectionString = connectionString;
    }
    /// <summary>
    /// REMOVES A FRIEND
    /// </summary>
    /// <param name="user_id"></param>
    /// <param name="user_id1"></param>
    /// <returns></returns>
    public async Task<bool> REMOVE(int user_id, int user_id1)
    {
        bool deleted_oneside = false;
        bool deleted_twoside = false;
        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            string query = @"
                    DELETE FROM friends_network
                    WHERE user_id=@UserId AND user_id1=@UserId1";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserId", user_id);
                command.Parameters.AddWithValue("@UserId1", user_id1);
                int rowsAffected = await command.ExecuteNonQueryAsync();
                deleted_oneside = rowsAffected > 0;
            }

            query = @"
                    DELETE FROM friends_network
                    WHERE user_id=@UserId1 AND user_id1=@UserId";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserId", user_id);
                command.Parameters.AddWithValue("@UserId1", user_id1);
                int rowsAffected = await command.ExecuteNonQueryAsync();
                deleted_twoside = rowsAffected > 0;
            }
        }

        return deleted_oneside && deleted_twoside;
    }


}
