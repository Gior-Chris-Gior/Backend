namespace Backend.Methods.Jobs
{
    using MySql.Data.MySqlClient;
    using System.Threading.Tasks;

    public class DeleteJob
    {
        private readonly string _connectionString;

        public DeleteJob(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<bool> ExecuteAsync(int id)
        {
            bool apply_delete = false;
            bool job_delete = false;
            using (var connection = new MySqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                string query = "DELETE FROM job_post WHERE id = @Id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    int affectedRows = await command.ExecuteNonQueryAsync();
                    apply_delete = affectedRows > 0;
                }

                query = "DELETE FROM job_post WHERE id = @Id";

                using (var command = new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Id", id);
                    int affectedRows = await command.ExecuteNonQueryAsync();
                    job_delete =  affectedRows > 0;
                }
            }
            return job_delete;
        }
    }

}
