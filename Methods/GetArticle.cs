using Backend.Modules;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

public class GetArticle
{
    private readonly string _connectionString;

    public GetArticle(string connectionString)
    {
        _connectionString = connectionString;
    }

    public async Task<Article> GetArticleByIdAsync(int id)
    {
        Article article = null;

        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = @"
                SELECT a.Id, a.Title, a.Author, a.Description, a.Multimedia, a.Likes, a.Topics,
                       c.CommentId, c.CommentorId, c.Date, c.CommentText
                FROM articles a
                LEFT JOIN professional_comments_on_article c
                ON a.Id = c.ArticleId
                WHERE a.Id = @Id";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        article = new Article
                        {
                            Id = reader.GetInt32("Id"),
                            Title = reader.GetString("Title"),
                            Author = reader.GetString("Author"),
                            Description = reader.GetString("Description"),
                            Multimedia = reader.GetString("Multimedia"),
                            Likes = reader.GetInt32("Likes"),
                            Topics = reader.GetValues("Topics"),
                            Comments = reader.GetValues("")

                        };

                        // Add comments to the article
                        do
                        {
                            if (!reader.IsDBNull(reader.GetOrdinal("CommentId")))
                            {
                                var comment = new Comment
                                {
                                    ArticleId = reader.GetInt32("ArticleId"),
                                    CommentId = reader.GetInt32("CommentId"),
                                    CommentorId = reader.GetInt32("CommentorId"),
                                    Date = reader.GetDateTime("Date"),
                                    CommentText = reader.GetString("CommentText")
                                };
                                article.Comments.Add(comment);
                            }
                        } while (await reader.ReadAsync());
                    }
                }
            }
        }

        return article;
    }

    public async Task<List<Article>> GetArticlesAsync()
    {
        var articles = new List<Article>();

        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            string query = @"
                SELECT a.Id, a.Title, a.Author, a.Description, a.Multimedia, a.Likes
                FROM articles a";

            using (var command = new MySqlCommand(query, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var article = new Article
                        {
                            Id = reader.GetInt32("Id"),
                            Title = reader.GetString("Title"),
                            Author = reader.GetString("Author"),
                            Description = reader.GetString("Description"),
                            Multimedia = reader.GetString("Multimedia"),
                            Likes = reader.GetInt32("Likes")
                        };

                        articles.Add(article);
                    }
                }
            }
        }

        // Fetch and add comments for each article
        foreach (var article in articles)
        {
            article.Comments = await GetCommentsByArticleIdAsync(article.Id);
        }

        return articles;
    }

    public async Task<List<Article>> SearchArticlesAsync(string searchText)
    {
        var articles = new List<Article>();

        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            string query = @"
                SELECT a.Id, a.Title, a.Author, a.Description, a.Multimedia, a.Likes
                FROM articles a
                WHERE a.Description LIKE @SearchText";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@SearchText", $"%{searchText}%");

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var article = new Article
                        {
                            Id = reader.GetInt32("Id"),
                            Title = reader.GetString("Title"),
                            Author = reader.GetString("Author"),
                            Description = reader.GetString("Description"),
                            Multimedia = reader.GetString("Multimedia"),
                            Likes = reader.GetInt32("Likes")
                        };

                        articles.Add(article);
                    }
                }
            }
        }

        // Fetch and add comments for each article
        foreach (var article in articles)
        {
            article.Comments = await GetCommentsByArticleIdAsync(article.Id);
        }

        return articles;
    }

    private async Task<List<Comment>> GetCommentsByArticleIdAsync(int articleId)
    {
        var comments = new List<Comment>();

        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();
            string query = @"
                SELECT CommentId, CommentorId, Date, CommentText
                FROM professional_comments_on_article
                WHERE ArticleId = @ArticleId";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ArticleId", articleId);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var comment = new Comment
                        {
                            ArticleId = articleId,
                            CommentId = reader.GetInt32("CommentId"),
                            CommentorId = reader.GetInt32("CommentorId"),
                            Date = reader.GetDateTime("Date"),
                            CommentText = reader.GetString("CommentText")
                        };
                        comments.Add(comment);
                    }
                }
            }
        }

        return comments;
    }
}
