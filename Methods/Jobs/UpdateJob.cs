namespace Backend.Methods.Jobs
{
    using Backend.Modules;
    using MySql.Data.MySqlClient;
    using System.Threading.Tasks;

    public class UpdateJob
    {
        private readonly string _connectionString;

        public UpdateJob(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<bool> ExecuteAsync(Job job)
        {
            string topicsString = string.Join(",", job.Topics);

            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = @"
                    UPDATE job_post
                    SET position = @Position, description = @Description,
                        multimedia = @Multimedia, topics = @Topics
                    WHERE id = @Id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", job.Id);
                    command.Parameters.AddWithValue("@Position", job.Position);
                    //command.Parameters.AddWithValue("@IssuerId", job.IssuerId);
                    command.Parameters.AddWithValue("@Description", job.Description);
                    command.Parameters.AddWithValue("@Multimedia", job.Multimedia);
                    //command.Parameters.AddWithValue("@Likes", job.ApplyCount);
                    command.Parameters.AddWithValue("@Topics", topicsString);

                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }




        }
    }


}
