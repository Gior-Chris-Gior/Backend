using Backend.Interfaces;
using Backend.Modules;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Backend.Methods.Comments;
using Backend.Methods.Notifications;

[Route("api/articles/comments")]
[ApiController]
public class CommentsController : ControllerBase
{
    private readonly string _connectionString;
    private readonly CreateComment _createCommentService;
    private readonly UpdateComment _updateCommentService;
    private readonly DeleteComment _deleteCommentService;
    private readonly GetComments _getCommentService;
    private readonly NotisLogService _notisLogService;

    public CommentsController(IApplicationConfiguration appConfig)
    {
        _connectionString = appConfig.connectionString;
        _getCommentService = new GetComments(_connectionString);
        _createCommentService = new CreateComment(_connectionString);
        _updateCommentService = new UpdateComment(_connectionString);
        _deleteCommentService = new DeleteComment(_connectionString);
        _notisLogService = new NotisLogService(_connectionString);
    }

    [HttpGet("fetch/{commentId}")]
    public async Task<IActionResult> FetchComment(int commentId)
    {
        var response = await _getCommentService.GetCommentAsync(commentId);
        if (response is null)
        {
            return NotFound(new { error = $"Comment with id:{commentId} doesn't exist..." });
        }
        else
        {
            return Ok(response);
        }
    }

    [HttpGet("fetch/byArticle/{articleId}/{pageNumber}")]
    public async Task<IActionResult> FetchComments(int articleId, int pageNumber)
    {
        var response = await _getCommentService.GetCommentsAsync(articleId, pageNumber);
        return Ok(response);
    }


    [HttpPost("create")]
    public async Task<IActionResult> CreateComment([FromBody] Comment comment)
    {
        bool result = await _createCommentService.ExecuteAsync(comment);
        if (result)
        {
            bool? response = await _notisLogService.ArticleNotification(comment.CommentorId, comment.ArticleId, "comment");
            return Ok(new { message = "Comment created successfully!" });
        }
        return BadRequest(new { error = "Error creating comment" });
    }

    [HttpPut("update")]
    public async Task<IActionResult> UpdateComment([FromBody] Comment comment)
    {
        bool result = await _updateCommentService.ExecuteAsync(comment);
        if (result)
        {
            return Ok(new { message = "Comment updated successfully!" });
        }
        return NotFound(new { error = "Comment not found" });
    }

    [HttpDelete("delete/{id}")]
    public async Task<IActionResult> DeleteComment(int id)
    {
        bool result = await _deleteCommentService.ExecuteAsync(id);
        if (result)
        {
            return Ok(new { message = "Comment deleted successfully!" });
        }
        return NotFound(new { error = "No comment with such Id found..." });
    }
}
