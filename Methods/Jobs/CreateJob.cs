namespace Backend.Methods.Jobs
{
    using Backend.Modules;
    using MySql.Data.MySqlClient;
    using System.Text.Json.Serialization;
    using System.Threading.Tasks;

    public class CreateJob
    {
        private readonly string _connectionString;

        public CreateJob(string connectionString)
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
                INSERT INTO job_post (position, description, multimedia, apply_count, topics, issuer_id, created_at)
                VALUES (@Position, @Description, @Multimedia, @ApplyCount, @Topics, @IssuerId, @Created_at)";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Position", job.Position);
                    command.Parameters.AddWithValue("@Description", job.Description);
                    command.Parameters.AddWithValue("@Multimedia", job.Multimedia);
                    command.Parameters.AddWithValue("@ApplyCount", job.ApplyCount);
                    command.Parameters.AddWithValue("@Topics", topicsString);
                    command.Parameters.AddWithValue("@IssuerId", job.IssuerId);
                    var createdAt = job.Created_at is null ? DateTime.Now.ToString() : job.Created_at;
                    command.Parameters.AddWithValue("@Created_at", createdAt);
                    int rowsAffected = await command.ExecuteNonQueryAsync();
                    return rowsAffected > 0;
                }
            }
        }
    }

}
