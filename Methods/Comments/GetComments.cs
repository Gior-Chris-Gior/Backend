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
public class GetComments
{
    private readonly string _connectionString;
    private readonly int LIMIT = 10; //DON'T CHANGE

    public GetComments(string connectionString)
    {
        _connectionString = connectionString;
    }

    /// <summary>
    /// Gets comments on article based on a limit parameter and offset
    /// LIMIT IS BY DEFAULT 10. HERE NO PARAMETER IS ALLOWED TO PREVENT TRICKY OFFSET SITUATIONS AND RETURNING ALREADY LOADED COMMENTS
    /// NOTE: EACH ARTICLE ON ITS OWN RETURNS THE FIRST 10 COMMENTS SO pageNUMBER 0 IS NOT ALLOWED
    /// </summary>
    /// <param name="pageNumber"></param>
    /// <param name="articleId"></param>
    /// <returns></returns>
    public async Task<List<Comment>> GetCommentsAsync(int articleId, int pageNumber)
    {
        if (pageNumber < 0)
        {
            return new List<Comment>();
        }
        int offset = pageNumber * LIMIT;
        var comments = new List<Comment>();

        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            // Query to fetch articles with author info and their comments
            string query = @"
            SELECT c.id as Id, c.user_id AS CommentorId, c.comment AS Comment, c.created_at AS Created_At, u.name, u.lastname
            FROM user_comments_on_article c
            JOIN user u ON u.id = c.user_id
            WHERE article_id = @ArticleId
            ORDER BY id DESC
            LIMIT @Limit
            OFFSET @Offset";

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Limit", LIMIT);
                command.Parameters.AddWithValue("@Offset", offset);
                command.Parameters.AddWithValue("@ArticleId", articleId);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {

                        var comment = new Comment
                        {
                            ArticleId = articleId,
                            Id = reader.GetInt32("Id"),
                            CommentorId = reader.GetInt32("CommentorId"),
                            CommentText = reader.GetString("Comment"),
                            created_at = reader.GetString("Created_At"),
                            CommentorName = reader.GetString("name") +  " " + reader.GetString("lastname")
                        };
                        comments.Add(comment);

                    }
                }
            }
        }
        return comments;
    }


   /// <summary>
   /// Fetches a comment by its ID, pnly for viewing in edit pages
   /// </summary>
   /// <param name="id"></param>
   /// <returns></returns>
    public async Task<Comment> GetCommentAsync(int id)
    {
        using (var connection = new MySqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            // Query to fetch articles with author info and their comments
            string query = @"
            SELECT c.article_id as ArticleId, c.id as Id, c.user_id AS CommentorId, c.comment AS Comment, c.created_at AS Created_At
            FROM user_comments_on_article c
            WHERE c.id=@Id";

            Comment comment = new Comment();

            using (var command = new MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);
                
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        comment.ArticleId = reader.GetInt32("ArticleId");
                        comment.Id = reader.GetInt32("Id");
                        comment.CommentorId = reader.GetInt32("CommentorId");
                        comment.CommentText = reader.GetString("Comment");
                        comment.created_at = reader.GetString("Created_At");                       

                    }
                }
            }
            if (comment.ArticleId == 0 && comment.CommentText is null)
            {
                return null;
            }
            return comment;
        }
    }


}
