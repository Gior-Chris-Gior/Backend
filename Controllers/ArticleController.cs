using Backend.Interfaces;
using Backend.Modules;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Reflection.PortableExecutable;
using Backend.Methods.Articles;
using Backend.Methods.Comments;
using Backend.Methods.Notifications;
using Backend.Methods;

[Route("api/articles")]
[ApiController]
public class ArticlesController : ControllerBase
{
    private readonly string _connectionString;
    private readonly GetArticle _articleService;
    private readonly CreateArticle _createArticleService;
    private readonly UpdateArticle _updateArticleService;
    private readonly DeleteArticle _deleteArticleService;
    private readonly Like _like;
    private readonly NotisLogService _notificationsLogger;
    private readonly View _view;
    private readonly RecommendationService _recommendationService;
    

    public ArticlesController(IApplicationConfiguration appConfig)
    {
        _connectionString = appConfig.connectionString;
        _articleService = new GetArticle(_connectionString);
        _createArticleService = new CreateArticle(_connectionString);
        _updateArticleService = new UpdateArticle(_connectionString);
        _deleteArticleService = new DeleteArticle(_connectionString);
        _like = new Like(_connectionString);
        _notificationsLogger = new NotisLogService(_connectionString);
        _view = new View(_connectionString);
        //_recommendationService = new RecommendationService(_connectionString, 10, 0.5, 1);
    }

    [HttpGet("fetch/reccomended/{user_id}")]
    public async Task<IActionResult> GetReccomendedArticled(int user_id)
    {
        RecommendationService _recommendationService = await RecommendationService.CreateAsync(_connectionString, 10, 0.5, 1, 0.001);
        return Ok(await _recommendationService.GetTopArticlesForUserAsync(user_id));
    }

    [HttpGet("update/reccomendations")]
    public async Task<IActionResult> UpdateRecco()
    {
        RecommendationService _recommendationService = await RecommendationService.CreateAsync(_connectionString, 10, 0.5, 1, 0.001);

        await _recommendationService.StoreHighestRatedTopicsForAllUsersAsync();
        return Ok();
    }

    [HttpGet("fetch/{id}")]
    public async Task<IActionResult> GetArticleById(int id)
    {
        var article = await _articleService.GetArticleByIdAsync(id);
        if (article == null)
        {
            return NotFound(new { error = $"no article that matches this id={id} was found" });
        }
        Console.WriteLine(article);

        return Ok(JsonConvert.SerializeObject(article));
    }

    [HttpGet("fetch/byAuthor/{id}/{page}")]
    public async Task<IActionResult> GetArticlesbyAuthor(int id, int page)
    {
        (int pages, List<object> articles) = await _articleService.GetArticlesByAuthor(id, page);

        return Ok(new { pages = pages, articles = articles });
    }

    [HttpGet("fetch/byAuthor/{id}")]
    public async Task<IActionResult> GetArticlesbyAuthor(int id)
    {
        var response = await _articleService.GetArticlesByAuthor(id);

        return Ok(response);
    }


    [HttpGet("fetch/random/{pageNumber}")]
    public async Task<IActionResult> GetArticlesRandom(int pageNumber)
    {
        var articles = await _articleService.GetRandomArticlesAsync(pageNumber);
        return Ok(articles);
    }



    [HttpGet("fetch/byFriends/{user_id}/{limit}")]
    public async Task<IActionResult> GetArticlesByFriends(int user_id, int limit)
    {
        var articles = await _articleService.GetArticlesByFriends(user_id, limit);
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

            return Ok(new { message = "Created successfully" });
        }

        return BadRequest(new { error = "Error creating article" });
    }

    [HttpDelete("delete/{article_id}")]
    public async Task<IActionResult> DeleteArticleById(int article_id)
    {
        bool result = await _deleteArticleService.ExecuteAsync(article_id);
        if (result)
        {
            return Ok(new { message = "Deleted successfuly" });
        }
        return NotFound(new { error = "Article wasn't found or deletion failed" });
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
            return Ok(new { message = "article updated successfully!" });
        }
        return BadRequest(new { error = "Error updating article" });
    }



    [HttpGet("search/content/{searchText}")]
    public async Task<IActionResult> SearchArticlesByContent(string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return BadRequest(new { error = "Search query cannot be empty." });
        }

        var articles = await _articleService.SearchArticlesByContentAsync(searchText);
        if (articles is null)
        {
            return NotFound(new { error = "No articles for this querry were found" });
        }
        return Ok(articles);
    }

    [HttpGet("search/author/{author}")]
    public async Task<IActionResult> SearchArticlesByAuthor(string author)
    {
        if (string.IsNullOrWhiteSpace(author))
        {
            return BadRequest(new { error = "Search query cannot be empty." });
        }

        var articles = await _articleService.SearchArticlesByAuthorAsync(author);
        if (articles is null)
        {
            return NotFound(new { error = "No articles for this querry were found" });
        }
        return Ok(JsonConvert.SerializeObject(articles));
    }

    [HttpGet("search/title/{title}")]
    public async Task<IActionResult> SearchArticlesByTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            return BadRequest(new { error = "Search query cannot be empty." });
        }

        var articles = await _articleService.SearchArticlesByTitleAsync(title);
        if (articles is null)
        {
            return NotFound(new { error = "No articles for this querry were found" });
        }
        return Ok(JsonConvert.SerializeObject(articles));
    }



    [HttpPost("like/{user_id}/{article_id}")]
    public async Task<IActionResult> LikeArticle(int user_id, int article_id)
    {       

        var response = await _like.Add(user_id,article_id);
        if (response == 1)
        {
            bool? notResponse = await _notificationsLogger.ArticleNotification(user_id, article_id, "like");
            return Ok(new { message = $"User {user_id} liked article:{article_id} successfully!" });
        }
        else if (response == 0)
        {
            return Ok(new { message = $"User {user_id} already liked article:{article_id}..." });
        }
        else
        {
            return BadRequest(new { error = $"Error when User:{user_id} tries to like article:{article_id}" });
        }
    
    }


    [HttpDelete("like/remove/{user_id}/{article_id}")]
    public async Task<IActionResult> RemoveLikeArticle(int user_id, int article_id)
    {

        var response = await _like.Remove(user_id, article_id);
        if (response == 1)
        {
            bool? notResponse = await _notificationsLogger.ArticleNotification(user_id, article_id, "dislike");
            return Ok(new { message = $"User {user_id} removed like from article:{article_id} successfully!" });
        }
        else if (response == 0)
        {
            return Ok(new { message = $"User {user_id} hasn't liked article:{article_id} to begin with!" });
        }
        else
        {
            return BadRequest(new { error = $"Error when User:{user_id} tries to remove like from article:{article_id}" });
        }

    }

    [HttpGet("like/check/{user_id}/{article_id}")]
    public async Task<IActionResult> CheckLikeArticle(int user_id, int article_id)
    {
        return Ok(await _like.Check(user_id, article_id));
    }


    [HttpPut("like/update/{article_id}")]
    public async Task<IActionResult> UpdateArticleLikeCount(int article_id)
    {
        bool? response = await _like.UpdateArticle(article_id);
        if (response == true)
        {
            return Ok(new { message = $"Article:{article_id} like count updated" });
        }
        else
        {
            return BadRequest(new { message = $"[INTERNAL ERROR] Can't update article:{article_id} like count" });
        }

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

    [HttpPost("view/{user_id}/{article_id}")]
    public async Task<IActionResult> ViewArticle(int user_id, int article_id)
    {

        var response = await _view.MarkonArticle(user_id, article_id);
        if (response == 1)
        {
            return Ok(new { message = $"User {user_id} viewed article:{article_id} successfully!" });
        }
        else if (response == 0)
        {
            return Ok(new { message = $"User {user_id} already viewed article:{article_id}..." });
        }
        else
        {
            return BadRequest(new { error = $"Error when User:{user_id} tries to view article:{article_id}" });
        }

    }

}
