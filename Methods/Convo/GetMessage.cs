using Backend.Modules;
using MySql.Data.MySqlClient;



namespace Backend.Methods.Convo

{
    public class GetMessage
    {
        private MySqlConnection _connection;
        private string _connectionString;
        private readonly int LIMIT = 10; //DONT CHANGE WITHOUT CONTACTING DEVELOPERS, THERE WILL BE PROBLEMS WITH QUERIES (SPECIFIC IN ARTICLE GET QUERIES)

        public GetMessage(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<Message> GetLastMessage(int senderId, int receiverId)
        {
            
           
            _connection = new MySqlConnection(_connectionString);
            await _connection.OpenAsync();
            string sqlQuery = @"
                    SELECT 
                        m.sender_id, 
                        m.receiver_id, 
                        m.content, 
                        m.date, 
                        m.id, 
                        sender_user.name AS sender_name, 
                        sender_user.lastname AS sender_lastname, 
                        receiver_user.name AS receiver_name, 
                        receiver_user.lastname AS receiver_lastname
                    FROM 
                        messages m
                    JOIN 
                        user sender_user ON m.sender_id = sender_user.id
                    JOIN 
                        user receiver_user ON m.receiver_id = receiver_user.id
                    WHERE 
                        (m.sender_id = @senderId AND m.receiver_id = @receiverId) 
                        OR 
                        (m.sender_id = @receiverId AND m.receiver_id = @senderId)
                    ORDER BY 
                        m.date DESC
                    LIMIT 1";


            using (MySqlCommand command = new MySqlCommand(sqlQuery, _connection))
            {
                command.Parameters.AddWithValue("@senderId", senderId);
                command.Parameters.AddWithValue("@receiverId", receiverId);
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    // Check if the reader has rows
                    if (reader.HasRows)
                    {

                        // Iterate through the rows
                        while (reader.Read())
                        {
                            Message message = new Message();
                            message.senderId = reader.GetInt32("sender_id");
                            message.receiverId = reader.GetInt32("receiver_id");
                            message.content = reader.GetString("content");
                            message.date = reader.GetString("date");
                            message.id = reader.GetInt32("id");
                            message.SenderName = reader.GetString("sender_name") + reader.GetString("sender_lastname");
                            message.ReceiverName = reader.GetString("receiver_name") + reader.GetString("receiver_lastname");
                            return message;

                        }

                    }
                    else
                    {
                        return null;
                    }
                }
            }
            return null;

        }

        //to fetch whole convo and not one died parts, giorgouls is a bombastic side eye
        public async Task<List<Message>> GetConversation(int member1, int member2, int pageNumber)
        {
            int offset = LIMIT * pageNumber;
            List<Message> messages = new List<Message>();
            _connection = new MySqlConnection(_connectionString);
            await _connection.OpenAsync();

            string sqlQuery = @"
                    SELECT 
                        m.sender_id, 
                        m.receiver_id, 
                        m.content, 
                        m.date, 
                        m.id, 
                        sender_user.name AS sender_name, 
                        sender_user.lastname AS sender_lastname, 
                        receiver_user.name AS receiver_name, 
                        receiver_user.lastname AS receiver_lastname
                    FROM 
                        messages m
                    JOIN 
                        user sender_user ON m.sender_id = sender_user.id
                    JOIN 
                        user receiver_user ON m.receiver_id = receiver_user.id
                    WHERE (sender_id = @member1 AND receiver_id = @member2) OR (sender_id = @member2 AND receiver_id = @member1)
                                ORDER BY date 
                                LIMIT @limit OFFSET @offset";

            using (MySqlCommand command = new MySqlCommand(sqlQuery, _connection))
            {
                // Add parameters to prevent SQL injection
                command.Parameters.AddWithValue("@member1", member1);
                command.Parameters.AddWithValue("@member2", member2);
                command.Parameters.AddWithValue("@limit", LIMIT);
                command.Parameters.AddWithValue("@offset", offset);

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    // Check if the reader has rows
                    if (reader.HasRows)
                    {
                        // Iterate through the rows
                        while (await reader.ReadAsync())
                        {
                            Message message = new Message();
                            message.senderId = reader.GetInt32("sender_id");  
                            message.receiverId = reader.GetInt32("receiver_id");
                            message.content = reader.GetString("content");
                            message.date = reader.GetString("date");  
                            message.id = reader.GetInt32("id");
                            message.SenderName = reader.GetString("sender_name") + reader.GetString("sender_lastname");
                            message.ReceiverName = reader.GetString("receiver_name") + reader.GetString("receiver_lastname");
                            messages.Add(message);
                        }
                    }
                }
            }
            return messages;
        }

        public async Task<List<ConvoInfo>> GetUsersWithLastMessages(int userId)
        {
            var lastMessages = new List<ConvoInfo>();
            _connection = new MySqlConnection(_connectionString);
            await _connection.OpenAsync();

            string sqlQuery = @"
                        

                                ";

            using (MySqlCommand command = new MySqlCommand(sqlQuery, _connection))
            {
                command.Parameters.AddWithValue("@userId", userId);
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var lastMessageInfo = new ConvoInfo
                        {
                            OtherUserId = reader.GetInt32("other_user_id"),
                            LastMessage = reader.GetString("last_message"),
                            SenderName = reader.GetString("sender_name") + " " + reader.GetString("sender_lastname"),
                            ReceiverName = reader.GetString("receiver_name") + " " + reader.GetString("receiver_lastname"),
                            LastSenderId = reader.GetInt32("last_sender_id")
                        };
                        lastMessages.Add(lastMessageInfo);
                    }
                }
            }

            return lastMessages;
        }

        
    }
}
