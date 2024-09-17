using Backend.Modules;
using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

/// <summary>
/// NEEDS REFINEMENT. ALL THESE DO THE SAME THINGS WITH DIFFERENT QUERIES
/// WE SHOULD HAVE ONE FUNCTION THAT FETCHES ARTICLES BY A PARAMETER QUERY AND ALL THE OTHERS TO JUST CREATE THE QUERY
/// NOT THAT IT MATTERS NOW, THAT WE ARE SO LATE -13.09.2024
/// </summary>
public class GetArticle
{
    private readonly string _connectionString;

    public GetArticle(string connectionString)
    {
        _connectionString = connectionString;
    }

    /// <summary>
    /// Fetches one article based on the id provided.
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Article> GetArticleByIdAsync(int id)
    {
        Article article = null;

        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            // First query to fetch the article data
            string articleQuery = @"
            SELECT a.id, a.title, user.name, user.lastname, a.description, a.multimedia, a.likes, a.topics, a.user_id, a.created_at
            FROM article a
            JOIN user on a.user_id = user.id
            WHERE a.id = @Id";

            using (var articleCommand = new MySqlCommand(articleQuery, connection))
            {
                articleCommand.Parameters.AddWithValue("@Id", id);

                using (var reader = await articleCommand.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        
                        article = new Article
                        {
                            

                            Id = reader.GetInt32("id"),
                            Title = reader.GetString("title"),
                            Author = string.Concat(reader.GetString("name"), reader.GetString("lastname")),
                            AuthorId = reader.GetInt32("user_id"),
                            Description = reader.GetString("description"),
                            Multimedia = reader.GetString("multimedia"),
                            Likes = reader.GetInt32("likes"),
                            Created_at = reader.GetString("created_at"),
                            Topics = reader["topics"] != DBNull.Value
                                ? reader.GetString("topics").Split(',').Select(topic => topic.Trim()).ToList()
                                : new List<string>(),
                            Comments = new List<Comment>() // We'll populate this in the next query
                        };
                    }
                }
            }
            if (article != null)
            {
                // Second query to fetch the comments for the article
                string commentsQuery = @"
                SELECT id, comment, user_id, created_at
                FROM user_comments_on_article
                WHERE article_id = @ArticleId
                ORDER BY created_at DESC
                LIMIT 10";
                
                using (var commentCommand = new MySqlCommand(commentsQuery, connection))
                {
                    commentCommand.Parameters.AddWithValue("@ArticleId", id);

                    using (var reader = await commentCommand.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            var comment = new Comment
                            {
                                ArticleId = id, // Same as the article ID we're fetching 
                                CommentorId = reader.GetInt32("user_id"),
                                CommentText = reader.GetString("comment"),
                                Id = reader.GetInt32("id"),
                                created_at = reader.GetString("created_at")
                            };

                            article.Comments.Add(comment);
                        }
                    }
                }
            }
            else
            {
                return null;
            }
        }

        return article;
    }

    /// <summary>
    /// Gets random (no ordering in db) based on a limit parameter
    /// </summary>
    /// <param name="limit"></param>
    /// <returns></returns>
    public async Task<List<Article>> GetRandomArticlesAsync(int limit)
    {
        var articles = new Dictionary<int, Article>();

        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            // Query to fetch articles with author info and their comments
            string query = @"
            SELECT a.id AS ArticleId, a.title, a.description, a.multimedia, a.likes, a.topics, a.user_id, 
                   u.name, u.lastname, 
                   c.comment AS CommentText, c.user_id AS CommentorId
            FROM article a
            JOIN user u ON a.user_id = u.id
            LEFT JOIN user_comments_on_article c ON a.id = c.article_id
            LIMIT @Limit";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Limit", limit);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        int articleId = reader.GetInt32("ArticleId");

                        // If the article doesn't exist in the dictionary, create and add it
                        if (!articles.ContainsKey(articleId))
                        {
                            var article = new Article
                            {
                                Id = articleId,
                                Title = reader.GetString("title"),
                                Author = string.Concat(reader.GetString("name"), " ", reader.GetString("lastname")),
                                AuthorId = reader.GetInt32("user_id"),
                                Description = reader.GetString("description"),
                                Multimedia = reader.GetString("multimedia"),
                                Likes = reader.GetInt32("likes"),
                                Topics = reader["topics"] != DBNull.Value
                                    ? reader.GetString("topics").Split(',').Select(topic => topic.Trim()).ToList()
                                    : new List<string>(),
                                Comments = new List<Comment>()
                            };

                            articles.Add(articleId, article);
                        }

                        // Handle comments if they exist
                        if (!reader.IsDBNull(reader.GetOrdinal("CommentText")))
                        {
                            var comment = new Comment
                            {
                                ArticleId = articleId,
                                CommentorId = reader.GetInt32("CommentorId"),
                                CommentText = reader.GetString("CommentText")
                            };

                            // Add the comment to the article's Comments list
                            articles[articleId].Comments.Add(comment);
                        }
                    }
                }
            }
        }

        return articles.Values.ToList(); // Return the list of articles
    }


    /// <summary>
    /// Returns articles that match the query [TITLE,DESCRIPTION]
    /// </summary>
    /// <param name="searchText"></param>
    /// <returns></returns>
    public async Task<List<Article>> SearchArticlesByContentAsync(string searchText)
    {
        var articles = new Dictionary<int, Article>();

        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            // Query to fetch articles with author info and their comments
            string query = @"
                        SELECT 
                            a.id AS ArticleId, 
                            a.title, 
                            a.description, 
                            a.multimedia, 
                            a.likes, 
                            a.topics, 
                            a.user_id, 
                            u.name, 
                            u.lastname, 
                            c.comment AS CommentText, 
                            c.user_id AS CommentorId
                        FROM 
                            article a
                        JOIN 
                            user u ON a.user_id = u.id
                        LEFT JOIN 
                            user_comments_on_article c ON a.id = c.article_id
                        WHERE 
                            a.title LIKE @searchText OR a.description LIKE @searchText";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@searchText", "%" + searchText + "%");

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        int articleId = reader.GetInt32("ArticleId");

                        // If the article doesn't exist in the dictionary, create and add it
                        if (!articles.ContainsKey(articleId))
                        {
                            var article = new Article
                            {
                                Id = articleId,
                                Title = reader.GetString("title"),
                                Author = string.Concat(reader.GetString("name"), " ", reader.GetString("lastname")),
                                AuthorId = reader.GetInt32("user_id"),
                                Description = reader.GetString("description"),
                                Multimedia = reader.GetString("multimedia"),
                                Likes = reader.GetInt32("likes"),
                                Topics = reader["topics"] != DBNull.Value
                                    ? reader.GetString("topics").Split(',').Select(topic => topic.Trim()).ToList()
                                    : new List<string>(),
                                Comments = new List<Comment>()
                            };

                            articles.Add(articleId, article);
                        }

                        // Handle comments if they exist
                        if (!reader.IsDBNull(reader.GetOrdinal("CommentText")))
                        {
                            var comment = new Comment
                            {
                                ArticleId = articleId,
                                CommentorId = reader.GetInt32("CommentorId"),
                                CommentText = reader.GetString("CommentText")
                            };

                            // Add the comment to the article's Comments list
                            articles[articleId].Comments.Add(comment);
                        }
                    }
                }
            }
        }

        return articles.Values.ToList(); // Return the list of articles
    }


    /// <summary>
    /// Returns articles that match the author 
    /// </summary>
    /// <param name="searchText"></param>
    /// <returns></returns>
    public async Task<List<Article>> SearchArticlesByAuthorAsync(string searchText)
    {
        var articles = new Dictionary<int, Article>();

        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            // Query to fetch articles with author info and their comments
            string query = @"
                            SELECT 
                                a.id AS ArticleId, 
                                a.title, 
                                a.description, 
                                a.multimedia, 
                                a.likes, 
                                a.topics, 
                                a.user_id, 
                                u.name, 
                                u.lastname, 
                                c.comment AS CommentText, 
                                c.user_id AS CommentorId
                            FROM 
                                article a
                            JOIN 
                                user u ON a.user_id = u.id
                            LEFT JOIN 
                                user_comments_on_article c ON a.id = c.article_id
                            WHERE 
                                CONCAT(u.name, ' ', u.lastname) LIKE @authorSearchText
                            ";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@authorSearchText", "%" + searchText + "%");

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        int articleId = reader.GetInt32("ArticleId");

                        // If the article doesn't exist in the dictionary, create and add it
                        if (!articles.ContainsKey(articleId))
                        {
                            var article = new Article
                            {
                                Id = articleId,
                                Title = reader.GetString("title"),
                                Author = string.Concat(reader.GetString("name"), " ", reader.GetString("lastname")),
                                AuthorId = reader.GetInt32("user_id"),
                                Description = reader.GetString("description"),
                                Multimedia = reader.GetString("multimedia"),
                                Likes = reader.GetInt32("likes"),
                                Topics = reader["topics"] != DBNull.Value
                                    ? reader.GetString("topics").Split(',').Select(topic => topic.Trim()).ToList()
                                    : new List<string>(),
                                Comments = new List<Comment>()
                            };

                            articles.Add(articleId, article);
                        }

                        // Handle comments if they exist
                        if (!reader.IsDBNull(reader.GetOrdinal("CommentText")))
                        {
                            var comment = new Comment
                            {
                                ArticleId = articleId,
                                CommentorId = reader.GetInt32("CommentorId"),
                                CommentText = reader.GetString("CommentText")
                            };

                            // Add the comment to the article's Comments list
                            articles[articleId].Comments.Add(comment);
                        }
                    }
                }
            }
        }

        return articles.Values.ToList(); // Return the list of articles
    }

   

    /// <summary>
    /// Returns articles that match the query [TITLE]
    /// </summary>
    /// <param name="searchText"></param>
    /// <returns></returns>
    public async Task<List<Article>> SearchArticlesByTitleAsync(string searchText)
    {
        var articles = new Dictionary<int, Article>();

        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            // Query to fetch articles with author info and their comments
            string query = @"
                        SELECT 
                            a.id AS ArticleId, 
                            a.title, 
                            a.description, 
                            a.multimedia, 
                            a.likes, 
                            a.topics, 
                            a.user_id, 
                            u.name, 
                            u.lastname, 
                            c.comment AS CommentText, 
                            c.user_id AS CommentorId
                        FROM 
                            article a
                        JOIN 
                            user u ON a.user_id = u.id
                        LEFT JOIN 
                            user_comments_on_article c ON a.id = c.article_id
                        WHERE 
                            a.title LIKE @searchText";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@searchText", "%" + searchText + "%");

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        int articleId = reader.GetInt32("ArticleId");

                        // If the article doesn't exist in the dictionary, create and add it
                        if (!articles.ContainsKey(articleId))
                        {
                            var article = new Article
                            {
                                Id = articleId,
                                Title = reader.GetString("title"),
                                Author = string.Concat(reader.GetString("name"), " ", reader.GetString("lastname")),
                                AuthorId = reader.GetInt32("user_id"),
                                Description = reader.GetString("description"),
                                Multimedia = reader.GetString("multimedia"),
                                Likes = reader.GetInt32("likes"),
                                Topics = reader["topics"] != DBNull.Value
                                    ? reader.GetString("topics").Split(',').Select(topic => topic.Trim()).ToList()
                                    : new List<string>(),
                                Comments = new List<Comment>()
                            };

                            articles.Add(articleId, article);
                        }

                        // Handle comments if they exist
                        if (!reader.IsDBNull(reader.GetOrdinal("CommentText")))
                        {
                            var comment = new Comment
                            {
                                ArticleId = articleId,
                                CommentorId = reader.GetInt32("CommentorId"),
                                CommentText = reader.GetString("CommentText")
                            };

                            // Add the comment to the article's Comments list
                            articles[articleId].Comments.Add(comment);
                        }
                    }
                }
            }
        }

        return articles.Values.ToList(); // Return the list of articles
    }

    /// <summary>
    /// Designed to return Article Id based on author id and title.
    /// If multiple records are returned then specification from manual is required.
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="title"></param>
    /// <returns></returns>

    public async Task<int?> GetArticleIdAsync(int userId, string title)
    {
        var articleIds = new List<int>();

        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
        SELECT id 
        FROM article 
        WHERE user_id = @userId AND title = @title";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@userId", userId);
                command.Parameters.AddWithValue("@title", title);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        // Add each matching article id to the list
                        articleIds.Add(reader.GetInt32("id"));
                    }
                }
            }
        }
        // No articles found
        if (articleIds.Count == 0)
        {
            return 0;
        }
        // More than one article found
        else if (articleIds.Count > 1)
        {
            return null;
        }
        // Exactly one article found
        else
        {
            return articleIds.First();
        }
    }

    /// <summary>
    /// Final most exact IdSearch for articles
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="title"></param>
    /// <param name="created_at"></param>
    /// <returns></returns>
    public async Task<int?> GetArticleIdExtraAsync(int userId, string title, string created_at)
    {
        var articleIds = new List<int>();

        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
        SELECT id 
        FROM article 
        WHERE user_id = @userId AND title = @title AND created_at = @created_at";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@userId", userId);
                command.Parameters.AddWithValue("@title", title);
                command.Parameters.AddWithValue("@created_at", created_at);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        // Add each matching article id to the list
                        articleIds.Add(reader.GetInt32("id"));
                    }
                }
            }
        }
        // No articles found
        if (articleIds.Count == 0)
        {
            return 0;
        }
        // More than one article found
        else if (articleIds.Count > 1)
        {
            return null;
        }
        // Exactly one article found
        else
        {
            return articleIds.First();
        }
    }
}
