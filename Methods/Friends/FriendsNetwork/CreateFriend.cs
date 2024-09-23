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


public class CreateFriend
{
    private readonly string _connectionString;

    public CreateFriend(string connectionString)
    {
        _connectionString = connectionString;
    }
    /// <summary>
    /// ACCEPTS A FRIEND REQUEST. WON'T ALLOW IF THE REQUEST ISN'T THERE
    /// </summary>
    /// <param name="user_id"></param>
    /// <param name="user_id1"></param>
    /// <returns></returns
    public async Task<bool> ACCEPT(int user_id, int user_id1)
    {
        bool acceptd_oneside = false;
        bool acceptd_twoside = false;
        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            string query = @"
                    UPDATE friends_network
                    SET status = @Status
                    WHERE user_id=@UserId AND user_id1=@UserId1 AND (status='SENT' OR status='PENDING')";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserId", user_id);
                command.Parameters.AddWithValue("@UserId1", user_id1);
                command.Parameters.AddWithValue("@Status", "FRIENDS");
                int rowsAffected = await command.ExecuteNonQueryAsync();
                acceptd_oneside = rowsAffected > 0;
            }

            query = @"
                    UPDATE friends_network
                    SET status = @Status
                    WHERE user_id=@UserId1 AND user_id1=@UserId AND (status='SENT' OR status='PENDING')";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserId", user_id);
                command.Parameters.AddWithValue("@UserId1", user_id1);
                command.Parameters.AddWithValue("@Status", "FRIENDS");
                int rowsAffected = await command.ExecuteNonQueryAsync();
                acceptd_twoside = rowsAffected > 0;
            }
            return acceptd_oneside && acceptd_twoside;
        }
    }


    /// <summary>
    /// LOGS THE USER IN THE NETWORK TABLE AND CRETES SENT/PENDING STATE
    /// </summary>
    /// <param name="user_id"></param>
    /// <param name="user_id1"></param>
    /// <returns></returns>
    public async Task<bool> SEND_REQUEST(int user_id, int user_id1)
    {
        bool sent = false;
        bool received = false;
        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            string query = @"
                    INSERT INTO friends_network (user_id, user_id1, status)
                    VALUES (@UserId, @UserId1, @Status)";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserId", user_id);
                command.Parameters.AddWithValue("@UserId1", user_id1);
                command.Parameters.AddWithValue("@Status", "SENT");
                int rowsAffected = await command.ExecuteNonQueryAsync();
                sent =  rowsAffected > 0;
            }

            query = @"
                    INSERT INTO friends_network (user_id, user_id1, status)
                    VALUES (@UserId1, @UserId, @Status)";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserId", user_id);
                command.Parameters.AddWithValue("@UserId1", user_id1);
                command.Parameters.AddWithValue("@Status", "PENDING");
                int rowsAffected = await command.ExecuteNonQueryAsync();
                received = rowsAffected > 0;
            }

            return sent && received;
        }
    }


}
