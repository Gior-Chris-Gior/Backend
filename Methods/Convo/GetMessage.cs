using Backend.Modules;
using MySql.Data.MySqlClient;



namespace Backend.Methods.Convo

{
    public class GetMessage
    {
        private MySqlConnection _connection;
        private string _connectionString;
        private readonly int LIMIT = 20; //DONT CHANGE WITHOUT CONTACTING DEVELOPERS, THERE WILL BE PROBLEMS WITH QUERIES (SPECIFIC IN ARTICLE GET QUERIES)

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
        public async Task<(List<Message>, int)> GetConversation(int member1, int member2, int pageNumber)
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
                                ORDER BY m.id DESC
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

            // Find page count (i.e. message count // limit) to avoid unnecessary calls to DB
            int message_num = 0;
            sqlQuery = @"
                    SELECT 
                        COUNT(*) AS message_num
                    FROM
                        Messages m
                    WHERE
                        (sender_id = @member1 AND receiver_id = @member2) 
                        OR
                        (sender_id = @member2 AND receiver_id = @member1)
                        ";

            using (MySqlCommand command = new MySqlCommand(sqlQuery, _connection))
            {
                command.Parameters.AddWithValue("@member1", member1);
                command.Parameters.AddWithValue("@member2", member2);

                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    // Check if the reader has rows
                    if (reader.HasRows)
                    {
                        // Iterate through the rows
                        while (await reader.ReadAsync())
                        {
                            message_num = reader.GetInt32("message_num");
                        }
                    }
                }
            }
            return (messages, (message_num / LIMIT));
        }

        public async Task<List<ConvoInfo>> GetUsersWithLastMessages(int userId)
        {
            var lastMessages = new List<ConvoInfo>();
            _connection = new MySqlConnection(_connectionString);
            await _connection.OpenAsync();

            string sqlQuery = @"
                                WITH LastMessages AS (
                                    SELECT 
                                        m.id AS message_id,
                                        m.content,
                                        m.date,
                                        m.sender_id,
                                        m.receiver_id,
                                        u1.name AS sender_name,
                                        u1.lastname AS sender_lastname,
                                        u2.name AS receiver_name,
                                        u2.lastname AS receiver_lastname,
                                        u1.profile_picture AS sender_profile_picture,
                                        u2.profile_picture AS receiver_profile_picture,
                                        ROW_NUMBER() OVER (
                                            PARTITION BY 
                                                CASE 
                                                    WHEN m.sender_id < m.receiver_id THEN m.sender_id 
                                                    ELSE m.receiver_id 
                                                END,
                                                CASE 
                                                    WHEN m.sender_id > m.receiver_id THEN m.sender_id 
                                                    ELSE m.receiver_id 
                                                END
                                            ORDER BY m.id DESC
                                        ) AS row_num
                                    FROM 
                                        Messages m
                                    JOIN 
                                        User u1 ON m.sender_id = u1.id
                                    JOIN 
                                        User u2 ON m.receiver_id = u2.id
                                    WHERE 
                                        m.sender_id = @userId OR m.receiver_id = @userId
                                )
                                SELECT 
                                    message_id,
                                    content,
                                    date,
                                    sender_id,
                                    sender_name,
                                    sender_lastname,
                                    sender_profile_picture,
                                    receiver_id,
                                    receiver_name,
                                    receiver_lastname,
                                    receiver_profile_picture
                                FROM 
                                    LastMessages
                                WHERE 
                                    row_num = 1;
            ";

            using (MySqlCommand command = new MySqlCommand(sqlQuery, _connection))
            {
                command.Parameters.AddWithValue("@userId", userId);
                using (MySqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int receiver_id = reader.GetInt32("receiver_id");
                        int sender_id = reader.GetInt32("sender_id");
                        int other_user_id = receiver_id == userId ? sender_id : receiver_id;
                        string other_user_fullname = receiver_id == userId ? reader.GetString("sender_name") + " " + reader.GetString("sender_lastname") : reader.GetString("receiver_name") + " " + reader.GetString("receiver_lastname");
                        string other_user_profile_picture = receiver_id == userId ? reader.GetString("sender_profile_picture") : reader.GetString("receiver_profile_picture");
                        bool sent_by_caller = receiver_id == userId ? false : true;
                        var lastMessageInfo = new ConvoInfo
                        {
                            Id = reader.GetInt32("message_id"),
                            Date = reader.GetString("date"),
                            OtherUserId = other_user_id,
                            LastMessage = reader.GetString("content"),
                            OtherUserFullName = other_user_fullname,
                            OtherUserProfilePicture = other_user_profile_picture,
                            SentByCaller = sent_by_caller
                        };
                        lastMessages.Add(lastMessageInfo);
                    }
                }
            }
            return lastMessages;
        }
    }
}
