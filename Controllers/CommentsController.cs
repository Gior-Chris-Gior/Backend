using Backend.Interfaces;
using Backend.Modules;
using Backend.Methods;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

[Route("api/comments")]
[ApiController]
public class CommentsController : ControllerBase
{
    private readonly string _connectionString;
    private readonly CreateComment _createCommentService;
    private readonly UpdateComment _updateCommentService;
    private readonly DeleteComment _deleteCommentService;

    public CommentsController(IApplicationConfiguration appConfig)
    {
        _connectionString = appConfig.connectionString;
        _createCommentService = new CreateComment(_connectionString);
        _updateCommentService = new UpdateComment(_connectionString);
        _deleteCommentService = new DeleteComment(_connectionString);
    }

    [HttpPost("create")]
    public async Task<IActionResult> CreateComment([FromBody] Comment comment)
    {
        bool result = await _createCommentService.ExecuteAsync(comment);
        if (result)
        {
            return Created("", comment);  // Simplified response indicating creation
        }
        return BadRequest("Error creating comment");
    }


    [HttpPost("create/manuel")]
    public async Task<IActionResult> CreateComment_Test(int user_id, int article_id, string content)
    {
        Comment comment = new Comment
        {
            ArticleId = article_id,
            CommentorId = user_id,
            CommentText = content,
            created_at = DateTime.Now.ToString()
        };
        bool result = await _createCommentService.ExecuteAsync(comment);
        if (result)
        {
            return Ok($"created comment: {comment}");  // Simplified response indicating creation
        }
        return BadRequest("Error creating comment");
    }

    [HttpPut]
    public async Task<IActionResult> UpdateComment([FromBody] Comment comment)
    {
        bool result = await _updateCommentService.ExecuteAsync(comment);
        if (result)
        {
            return Ok(comment);
        }
        return BadRequest("Error updating comment");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteComment(int id)
    {
        bool result = await _deleteCommentService.ExecuteAsync(id);
        if (result)
        {
            return NoContent();
        }
        return NotFound();
    }
}
