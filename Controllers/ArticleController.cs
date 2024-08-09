using Backend.Interfaces;
using Backend.Methods; 
using Backend.Modules; 
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;

[Route("api/articles")]
[ApiController]
public class ArticlesController : ControllerBase
{
    private readonly GetArticle _articleService;

    public ArticlesController(IApplicationConfiguration appConfig, GetArticle articleService)
    {
        var connectionString = appConfig.ConnectionString;
        _articleService = articleService ?? new GetArticle(connectionString); 
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetArticle(int id)
    {
        var article = await _articleService.GetArticleByIdAsync(id);
        if (article == null)
        {
            return NotFound();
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
}
