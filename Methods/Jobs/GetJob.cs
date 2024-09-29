using Backend.Modules;
using Microsoft.JSInterop.Infrastructure;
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
public class GetJob
{
    private readonly string _connectionString;
    private readonly int LIMIT = 10; //DON'T CHANGE

    public GetJob(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<bool> CheckOwnership(int user_id, int job_id)
    {
        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            // Query to fetch jobs with author info
            string query = @"
                SELECT id, issuer_id
                FROM job_post 
                WHERE id=@Id AND issuer_id=@Issuer

               ";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Issuer", user_id);
                command.Parameters.AddWithValue("@Id", job_id);

                using (var reader = await command.ExecuteReaderAsync())
                {

                    return reader.HasRows;
                }
            }
        }
    }


    public async Task<List<Job>> GetAllJobsAsync()
    {
        var jobs = new List<Job>();

        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            // Query to fetch all articles
            string articlesQuery = @"
                SELECT j.id, j.position, user.name, user.lastname, j.topics, j.created_at, j.multimedia, j.issuer_id
                FROM job_post j
                JOIN user ON j.issuer_id = user.id";

            using (var articlesCommand = new MySqlCommand(articlesQuery, connection))
            {
                using (var reader = await articlesCommand.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var job = new Job
                        {
                            Id = reader.GetInt32("id"),
                            Position = reader.GetString("position"),
                            Issuer = string.Concat(reader.GetString("name"), " ", reader.GetString("lastname")),
                            IssuerId = reader.GetInt32("issuer_id"),
                            Multimedia = reader.GetString("multimedia"),
                            Created_at = reader.GetString("created_at"),
                            Topics = reader["topics"] != DBNull.Value
                                ? reader.GetString("topics").Split(',').Select(topic => topic.Trim()).ToList()
                                : new List<string>()
                        };

                        // Add the article to the list
                        jobs.Add(job);
                    }
                }
            }
        }

        return jobs;
    }



    public async Task<List<object>> SeeWhoApplied(int job_id)
    {
        string resume_id = string.Empty;
        List<object> response = new List<object>();
        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            // Query to fetch jobs with author info
            string query = @"
                SELECT u.name, u.lastname, u.id, u.profile_picture, j.resume_id
                FROM user u
                JOIN user_applies_on_job j ON u.id = j.user_id
                WHERE j.job_id = @JobId;
               ";
            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@JobId", job_id);


                using (var reader = await command.ExecuteReaderAsync())
                {

                    while (await reader.ReadAsync())
                    {
                        // Create an anonymous object with the required fields
                        try
                        {
                            resume_id = reader.GetString("resume_id");
                        }
                        catch (Exception ex) {

                            resume_id = "not found";
                        }
                            
                        var dot = new
                        {
                            Id = reader.GetValue("id"),
                            Username = reader.GetString("name") + " " + reader.GetString("lastname"),
                            Pic = reader.GetString("profile_picture"),
                            ResumeId= resume_id,
                            
                        };
                        

                        response.Add(dot); // Add the anonymous object to the list
                    }
                }
                return response;
            }
        }

    }
    /// <summary>
    /// Returns Jobs in Pages/Batches
    /// </summary>
    /// <param name="pageNumber"></param>
    /// <returns></returns>
    public async Task<List<object>> GetJobsAsync(int pageNumber = 0)
    {
        if (pageNumber < 0)
        {
            return new List<object>();
        }

        int offset = pageNumber * LIMIT;
        var jobsList = new List<object>(); // List to store only the required fields

        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            // Query to fetch jobs with author info
            string query = @"
                SELECT j.id, j.position, user.name, user.lastname, j.topics, j.created_at, j.multimedia
                FROM job_post j
                JOIN user ON j.issuer_id = user.id
                LIMIT @Limit
                OFFSET @Offset";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Limit", LIMIT);
                command.Parameters.AddWithValue("@Offset", offset);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        // Create an anonymous object with the required fields
                        var jobInfo = new
                        {
                            Id= reader.GetInt32("id"),
                            Issuer = $"{reader.GetString("name")} {reader.GetString("lastname")}", // Issuer (name + lastname)
                            Position = reader.GetString("position"), // Position
                            CreatedAt = reader.GetString("created_at"), // Created at
                            Topics = reader["topics"] != DBNull.Value
                                ? reader.GetString("topics").Split(',').Select(topic => topic.Trim()).ToList() // Topics as a list
                                : new List<string>(),
                            Multimedia = reader.GetString("multimedia")
                        };

                        jobsList.Add(jobInfo); // Add the anonymous object to the list
                    }
                }
            }
        }

        return jobsList;
    }



    public async Task<List<object>> GetJobsByIssuer(int id)
    {
        List<object> jobs = new List<object>();
        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            string articleQuery = @"
        SELECT jp.id as Id, jp.position as Position
        FROM job_post jp
        WHERE jp.issuer_id = @Id";
            using (var articleCommand = new MySqlCommand(articleQuery, connection))
            {
                articleCommand.Parameters.AddWithValue("@Id", id);

                using (var reader = await articleCommand.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        object to_add = new
                        {
                            Id = reader.GetInt32("Id"),
                            Title = reader.GetString("Position"),

                        };
                        jobs.Add(to_add);
                    }
                }
            }
        }
        return jobs;
    }


    /// <summary>
    /// Fetch Job on id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Job> GetJobAsync(int id)
    {
        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
            SELECT j.id as JId, j.position, user.name, user.lastname, j.description, j.multimedia, j.apply_count, j.topics, j.issuer_id, j.created_at
            FROM job_post j
            JOIN user on j.issuer_id = user.id
            WHERE j.id = @Id";

            Job job = new Job();
            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {

                        job.Id = reader.GetInt32("JId");
                        job.Position = reader.GetString("position");
                        job.IssuerId = reader.GetInt32("issuer_id");
                        job.Issuer = string.Concat(reader.GetString("name"), " ", reader.GetString("lastname"));
                        job.Description = reader.GetString("description");
                        job.Multimedia = reader.GetString("multimedia");
                        job.ApplyCount = reader.GetInt32("apply_count");
                        job.Created_at = reader.GetString("created_at");
                        job.Topics = reader["topics"] != DBNull.Value
                                ? reader.GetString("topics").Split(',').Select(topic => topic.Trim()).ToList()
                                : new List<string>();
                       

                    }
                }
            }
            if (job.Id == 0 && job.Description is null)
            {
                return null;
            }
            else
            {
                return job;
            }
        }
        
    }



    public async Task<List<Job>> SearchJobsByContentAsync(string searchText)
    {
        var jobs = new List<Job>();

        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            // Query to fetch articles with author info and their comments
            string query = @"
                        SELECT 
                            j.id AS JId, 
                            j.position, 
                            j.description, 
                            j.multimedia, 
                            j.apply_count, 
                            j.topics, 
                            j.issuer_id, 
                            j.created_at,
                            u.name, 
                            u.lastname
                        FROM 
                            job_post j
                        JOIN 
                            user u ON j.issuer_id = u.id
                        WHERE 
                            j.description LIKE @searchText";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@searchText", "%" + searchText + "%");

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {

                        Job job = new Job
                        {
                            Id = reader.GetInt32("JId"),                           
                            Position = reader.GetString("position"),
                            Issuer = string.Concat(reader.GetString("name"), " ", reader.GetString("lastname")),
                            IssuerId = reader.GetInt32("issuer_id"),
                            Description = reader.GetString("description"),
                            Multimedia = reader.GetString("multimedia"),
                            ApplyCount = reader.GetInt32("apply_count"),
                            Topics = reader["topics"] != DBNull.Value
                                ? reader.GetString("topics").Split(',').Select(topic => topic.Trim()).ToList()
                                : new List<string>(),
                            Created_at = reader.GetString("created_at")
                        };
                        jobs.Add(job);
                    }
                }
            }
        }

        return jobs; // Return the list of articles
    }



    public async Task<List<Job>> SearchJobsByPositionAsync(string searchText)
    {
        var jobs = new List<Job>();

        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            // Query to fetch articles with author info and their comments
            string query = @"
                        SELECT 
                            j.id AS JId, 
                            j.position, 
                            j.description, 
                            j.multimedia, 
                            j.apply_count, 
                            j.topics, 
                            j.issuer_id, 
                            j.created_at,
                            u.name, 
                            u.lastname
                        FROM 
                            job_post j
                        JOIN 
                            user u ON j.issuer_id = u.id
                        WHERE 
                            j.position LIKE @searchText";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@searchText", "%" + searchText + "%");

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {

                        Job job = new Job
                        {
                            Id = reader.GetInt32("JId"),
                            Position = reader.GetString("position"),
                            Issuer = string.Concat(reader.GetString("name"), " ", reader.GetString("lastname")),
                            IssuerId = reader.GetInt32("issuer_id"),
                            Description = reader.GetString("description"),
                            Multimedia = reader.GetString("multimedia"),
                            ApplyCount = reader.GetInt32("apply_count"),
                            Topics = reader["topics"] != DBNull.Value
                                ? reader.GetString("topics").Split(',').Select(topic => topic.Trim()).ToList()
                                : new List<string>(),
                            Created_at = reader.GetString("created_at")
                        };
                        jobs.Add(job);
                    }
                }
            }
        }

        return jobs; // Return the list of articles
    }


}



