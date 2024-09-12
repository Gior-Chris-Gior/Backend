using Backend.Interfaces;
using Backend.Modules;
using Backend.Methods;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;

[Route("api/articles")]
[ApiController]
public class ArticlesController : ControllerBase
{
    private readonly string _connectionString;
    private readonly GetArticle _articleService;
    private readonly CreateArticle _createArticleService;
    private readonly UpdateArticle _updateArticleService;
    private readonly DeleteArticle _deleteArticleService;

    public ArticlesController(IApplicationConfiguration appConfig)
    {
        _connectionString = appConfig.ConnectionString;
        _articleService = new GetArticle(_connectionString);
        _createArticleService = new CreateArticle(_connectionString);
        _updateArticleService = new UpdateArticle(_connectionString);
        _deleteArticleService = new DeleteArticle(_connectionString);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetArticle(int id)
    {
        var article = await _articleService.GetArticleByIdAsync(id);
        if (article == null)
        {
            return NotFound($"no article that matches this id={id} was found");
        }

        return Ok(JsonConvert.SerializeObject(article));
    }

    [HttpGet]
    public async Task<IActionResult> GetArticles()
    {
        var articles = await _articleService.GetArticlesAsync();
        return Ok(JsonConvert.SerializeObject(articles));
    }

    [HttpGet("search")]
    public async Task<IActionResult> SearchArticles([FromQuery] string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return BadRequest("Search query cannot be empty.");
        }

        var articles = await _articleService.SearchArticlesAsync(query);
        return Ok(JsonConvert.SerializeObject(articles));
    }

    [HttpPost]
    public async Task<IActionResult> CreateArticle([FromBody] Article article)
    {
        bool result = await _createArticleService.ExecuteAsync(article);
        if (result)
        {
            return CreatedAtAction(nameof(GetArticle), new { id = article.Id }, article);
        }
        return BadRequest("Error creating article");
    }

    [HttpPut]
    public async Task<IActionResult> UpdateArticle([FromBody] Article article)
    {
        bool result = await _updateArticleService.ExecuteAsync(article);
        if (result)
        {
            return Ok(article);
        }
        return BadRequest("Error updating article");
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteArticle(int id)
    {
        bool result = await _deleteArticleService.ExecuteAsync(id);
        if (result)
        {
            return NoContent();
        }
        return NotFound();
    }
}
