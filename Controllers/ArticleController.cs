using Backend.Interfaces;
using Backend.Modules;
using Backend.Methods;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Reflection.PortableExecutable;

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

    [HttpGet("fetch/{id}")]
    public async Task<IActionResult> GetArticleById(int id)
    {
        var article = await _articleService.GetArticleByIdAsync(id);
        if (article == null)
        {
            return NotFound($"no article that matches this id={id} was found");
        }
        Console.WriteLine(article);

        return Ok(JsonConvert.SerializeObject(article));
    }


    [HttpGet("fetch/random/{limit}")]
    public async Task<IActionResult> GetArticlesRandom(int limit)
    {
        var articles = await _articleService.GetRandomArticlesAsync(limit);
        return Ok(JsonConvert.SerializeObject(articles));
    }


    [HttpPost("upload")]
    public async Task<IActionResult> CreateArticle([FromBody] Article article)
    {

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        bool result = await _createArticleService.ExecuteAsync(article);

        if (result)
        {

            return Ok("Created successfully");
        }

        return BadRequest("Error creating article");
    }

    [HttpDelete("delete/{article_id}")]
    public async Task<IActionResult> DeleteArticleById(int article_id)
    {
        bool result = await _deleteArticleService.ExecuteAsync(article_id);
        if (result)
        {
            return Ok("Deleted successfuly");
        }
        return NotFound("Article wasn't found or deletion failed");
    }

    //[HttpDelete("delete/{author_id}/{title}")]
    //public async Task<IActionResult> DeleteArticle(int author_id, string title)
    //{
    //    bool result = await _deleteArticleService.ExecuteAsync(author_id, title);
    //    if (result)
    //    {
    //        return Ok("Deleted successfully");
    //    }
    //    return NotFound("Article wasn't found (error in author id or title) or deletion failed");
    //}

    [HttpPut("update")]
    public async Task<IActionResult> UpdateArticle([FromBody] Article article)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        bool result = await _updateArticleService.ExecuteAsync(article);
        if (result)
        {
            return Ok("article updated successfully!");
        }
        return BadRequest("Error updating article");
    }



    [HttpGet("search/content/{searchText}")]
    public async Task<IActionResult> SearchArticlesByContent(string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return BadRequest("Search query cannot be empty.");
        }

        var articles = await _articleService.SearchArticlesByContentAsync(searchText);
        if (articles is null)
        {
            return NotFound("No articles for this querry were found");
        }
        return Ok(JsonConvert.SerializeObject(articles));
    }

    [HttpGet("search/author/{author}")]
    public async Task<IActionResult> SearchArticlesByAuthor(string author)
    {
        if (string.IsNullOrWhiteSpace(author))
        {
            return BadRequest("Search query cannot be empty.");
        }

        var articles = await _articleService.SearchArticlesByAuthorAsync(author);
        if (articles is null)
        {
            return NotFound("No articles for this querry were found");
        }
        return Ok(JsonConvert.SerializeObject(articles));
    }

    [HttpGet("search/title/{title}")]
    public async Task<IActionResult> SearchArticlesByTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return BadRequest("Search query cannot be empty.");
        }

        var articles = await _articleService.SearchArticlesByTitleAsync(title);
        if (articles is null)
        {
            return NotFound("No articles for this querry were found");
        }
        return Ok(JsonConvert.SerializeObject(articles));
    }


    //[HttpGet("/access/getId/{authorId}/{title}")]
    //public async Task<IActionResult> RequestArticleId(int authorId, string title)
    //{
    //    if (string.IsNullOrWhiteSpace(title))
    //    {
    //        return BadRequest("Search query cannot be empty.");
    //    }
        
    //    var response = await _articleService.GetArticleIdAsync(authorId, title);
    //    if (response is null)
    //    {
    //        return BadRequest("Multiple articles share this title and author, please search with created at");
    //    }else if(response == 0){

    //        return BadRequest("No article has this title and author");
    //    }
    //    else
    //    {
    //        return Ok(response);
    //    }
    //}


    //[HttpGet("/access/getId/{authorId}/{title}/{created_at}")]
    //public async Task<IActionResult> RequestArticleIdextra(int authorId, string title, string created_at)
    //{
    //    if (string.IsNullOrWhiteSpace(title) || string.IsNullOrEmpty(created_at))
    //    {
    //        return BadRequest("Search query cannot be empty.");
    //    }

    //    var response = await _articleService.GetArticleIdExtraAsync(authorId, title, created_at);
    //    if (response is null)
    //    {
    //        return BadRequest("Multiple articles share this title and author and created at. Internal Error or Glitch. Please contact Developers...");
    //    }
    //    else if (response == 0)
    //    {
    //        return BadRequest("No article has this title and author");
    //    }
    //    else
    //    {
    //        return Ok(response);
    //    }
    //}



    //[HttpPost("upload_manuel")]
    //public async Task<IActionResult> CreateArticleTest(string title, int user_id, string desc, string multimedia, int likes, List<string> Topics)
    //{




    //    Article article = new Article
    //    {
    //        Title = title,
    //        AuthorId = user_id,
    //        Description = desc,
    //        Multimedia = multimedia,
    //        Likes = likes,
    //        Topics = Topics,
    //        Comments = new List<Comment>() 
    //    };

    //    bool result = await _createArticleService.ExecuteAsync(article);
    //    if (result)
    //    {
    //        return Ok("article created successfully");
    //    }
    //    return BadRequest("Error creating article");
    //}

    //[HttpPut]
    //public async Task<IActionResult> UpdateArticle([FromBody] Article article)
    //{
    //    bool result = await _updateArticleService.ExecuteAsync(article);
    //    if (result)
    //    {
    //        return Ok(article);
    //    }
    //    return BadRequest("Error updating article");
    //}


}
