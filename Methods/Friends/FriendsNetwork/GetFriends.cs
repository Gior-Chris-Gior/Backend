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

/// <summary>
/// NEEDS REFINEMENT. ALL THESE DO THE SAME THINGS WITH DIFFERENT QUERIES
/// WE SHOULD HAVE ONE FUNCTION THAT FETCHES COMMENTS BY A PARAMETER QUERY AND ALL THE OTHERS TO JUST CREATE THE QUERY
/// NOT THAT IT MATTERS NOW, THAT WE ARE SO LATE -17.09.2024
/// </summary>
public class GetFriends
{
    private readonly string _connectionString;
    private readonly int LIMIT = 10; //DON'T CHANGE
    private readonly getUser _userService;

    public GetFriends(string connectionString)
    {
        _connectionString = connectionString;
        _userService = new getUser(connectionString);
    }

    public async Task<(string, string)> Status(int user_id, int user_id1)
    {
        string status = null;
        string status1= null;
        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            
            string query = @"
                    SELECT status
                    FROM friends_network
                    WHERE user_id = @Id AND user_id1=@Id1 ";
 

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", user_id);
                command.Parameters.AddWithValue("@Id1", user_id1);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        status=reader.GetString("status");
                    }
                }
            }

            query = @"
                    SELECT status
                    FROM friends_network
                    WHERE user_id = @Id1 AND user_id1=@Id ";


            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", user_id);
                command.Parameters.AddWithValue("@Id1", user_id1);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        status1 = reader.GetString("status");
                    }
                }
            }
        }
        return new (status,status1);
    }

    public async Task<List<int>> FriendIDsList(int user_id, int pageNumber)
    {
        if (pageNumber <= 0)
        {
            return new List<int>();
        }
        int offset = pageNumber * LIMIT;
        var friends = new List<int>();

        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            // Query to fetch articles with author info and their comments
            string query = @"
                    SELECT user_id1
                    FROM friends_network
                    WHERE user_id = @Id AND status='FRIENDS'
                    LIMIT @Limit
                    OFFSET @Offset";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Limit", LIMIT);
                command.Parameters.AddWithValue("@Offset", offset);
                command.Parameters.AddWithValue("@Id", user_id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        friends.Add(reader.GetInt32("user_id1"));
                    }
                }
            }
        }
        return friends;
    }

    // Add user picture
    public async Task<List<object>> FriendsList(int user_id, int pageNumber)
    {
        List<object> friends = new List<object>();
        int offset = pageNumber * LIMIT;
        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
                    SELECT user_id1, user.name, user.lastname, user.profile_description, user.profile_picture
                    FROM friends_network
                    JOIN user ON friends_network.user_id1 = user.id
                    WHERE user_id = @Id AND status='FRIENDS'
                    LIMIT @Limit
                    OFFSET @Offset";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Limit", LIMIT);
                command.Parameters.AddWithValue("@Offset", offset);
                command.Parameters.AddWithValue("@Id", user_id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        object toAdd = new
                        {
                            id = reader.GetInt32("user_id1"),
                            username = reader.GetString("name") + reader.GetString("lastname"),
                            picture = reader.GetString("profile_picture"),
                            description = reader.GetString("profile_description")

                        };
                        friends.Add(toAdd);
                    }
                }
            }
        }
        return friends;
    }

    // user_id is the user that goes on the profile showcase page
    public async Task<string> GetStatus(int user_id, int user_id1)
    {
        string result = "unknown";

        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
                        SELECT status
                        FROM friends_network
                        WHERE user_id = @UserId AND user_id1 = @UserId1";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@UserId", user_id);
                command.Parameters.AddWithValue("@UserId1", user_id1);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        result = reader.GetString("status");
                    }
                }
            }
        }
        return result;
    }
}
