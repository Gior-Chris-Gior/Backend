using Backend.Methods.Users;
using Backend.Modules;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Threading.Tasks;

/// <summary>
/// NEEDS REFINEMENT. ALL THESE DO THE SAME THINGS WITH DIFFERENT QUERIES
/// WE SHOULD HAVE ONE FUNCTION THAT FETCHES COMMENTS BY A PARAMETER QUERY AND ALL THE OTHERS TO JUST CREATE THE QUERY
/// NOT THAT IT MATTERS NOW, THAT WE ARE SO LATE -17.09.2024
/// </summary>
public class GetFriendRequests
{
    private readonly string _connectionString;
    private readonly int LIMIT = 10; //DON'T CHANGE
    private readonly getUser _userService;

    public GetFriendRequests(string connectionString)
    {
        _connectionString = connectionString;
        _userService = new getUser(connectionString);
    }

    public async Task<List<int>> GetFriendRequestsSent(int sender_id, int pageNumber)
    {
        if (pageNumber <= 0)
        {
            return new List<int>();
        }
        int offset = pageNumber * LIMIT;
        var friendRequestsSent = new List<int>();

        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            // Query to fetch articles with author info and their comments
            string query = @"
            SELECT receiver 
            FROM pending_friend_request
            WHERE sender = @SenderId
            LIMIT @Limit
            OFFSET @Offset";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Limit", LIMIT);
                command.Parameters.AddWithValue("@Offset", offset);
                command.Parameters.AddWithValue("@SenderId", sender_id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        friendRequestsSent.Add(reader.GetInt32("receiver"));
                    }
                }
            }
        }
        return friendRequestsSent;
    }

    public async Task<List<User>> GetFriendRequestsSentExtended(int sender_id, int pageNumber)
    {
        List<User> friendRequestsSent = new List<User>();
        List<int> ids = await GetFriendRequestsSent(sender_id, pageNumber);
        foreach(int id in ids)
        {
            friendRequestsSent.Add(await _userService.GetUser(id));
        }
        return friendRequestsSent;
    }
    public async Task<List<int>> GetFriendRequestsReceived(int receiver_id, int pageNumber)
    {
        if (pageNumber <= 0)
        {
            return new List<int>();
        }
        int offset = pageNumber * LIMIT;
        var friendRequestsSent = new List<int>();

        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            // Query to fetch articles with author info and their comments
            string query = @"
            SELECT sender 
            FROM pending_friend_request
            WHERE receiver = @ReceiverId
            LIMIT @Limit
            OFFSET @Offset";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Limit", LIMIT);
                command.Parameters.AddWithValue("@Offset", offset);
                command.Parameters.AddWithValue("@ReceiverId", receiver_id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        friendRequestsSent.Add(reader.GetInt32("sender"));
                    }
                }
            }
        }
        return friendRequestsSent;
    }

    public async Task<List<User>> GetFriendRequestsReceivedExtended(int sender_id, int pageNumber)
    {
        List<User> friendRequestsSent = new List<User>();
        List<int> ids = await GetFriendRequestsReceived(sender_id, pageNumber);
        foreach (int id in ids)
        {
            friendRequestsSent.Add(await _userService.GetUser(id));
        }
        return friendRequestsSent;
    }

}
