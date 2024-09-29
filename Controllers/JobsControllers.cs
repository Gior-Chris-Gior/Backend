using Backend.Interfaces;
using Backend.Modules;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Reflection.PortableExecutable;
using Backend.Methods.Jobs;
using Backend.Methods.Comments;
using Backend.Methods.Notifications;
using Backend.Methods;

[Route("api/jobs")]
[ApiController]
public class JobsController : ControllerBase
{
    private readonly string _connectionString;
    private readonly GetJob _fetchJobService;
    private readonly CreateJob _createJobService;
    private readonly UpdateJob _updateJobService;
    private readonly DeleteJob _deleteJobService;
    private readonly Apply _applyService;
    private readonly NotisLogService _notisLogService;
    private readonly View _view;
    private readonly RecoServiceForJobs _recommendationService;

    public JobsController(IApplicationConfiguration appConfig)
    {
        _connectionString = appConfig.connectionString;
        _fetchJobService = new GetJob(_connectionString);
        _createJobService = new CreateJob(_connectionString);
        _updateJobService = new UpdateJob(_connectionString);
        _deleteJobService = new DeleteJob(_connectionString);
        _applyService = new Apply(_connectionString);
        _notisLogService = new NotisLogService(_connectionString);
        _view = new View(_connectionString);
        _recommendationService = new RecoServiceForJobs(_connectionString, 10, 0.5, 1, 0.001);

    }

    [HttpGet("fetch/recommended/{user_id}")]
    public async Task<IActionResult> GetReccomendedJob(int user_id)
    {

        return Ok(await _recommendationService.GetTopJobsForUserAsync(user_id));
    }


    [HttpGet("update/reccomendations")]
    public async Task<IActionResult> UpdateRecco()
    {
        await _recommendationService.StoreHighestRatedTopicsForAllUsersAsync();
        return Ok();
    }

    [HttpGet("fetch/byIssuer/{id}")]
    public async Task<IActionResult> GetJobsbyIssuer(int id)
    {
        var response = await _fetchJobService.GetJobsByIssuer(id);

        return Ok(response);
    }

    [HttpGet("fetch/{id}")]
    public async Task<IActionResult> GetJobById(int id)
    {
        var job = await _fetchJobService.GetJobAsync(id);
        if (job == null)
        {
            return NotFound($"no job that matches this id={id} was found");
        }
        return Ok(job);
    }


    [HttpGet("fetch/batch/{pageNumber}")]
    public async Task<IActionResult> GetJobBatch(int pageNumber)
    {
        var response = await _fetchJobService.GetJobsAsync(pageNumber);
        return Ok(response);
    }

    [HttpGet("search/content/{query}")]
    public async Task<IActionResult> SearchJobsByContent(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return BadRequest("Search query cannot be empty.");
        }
        var jobs = await _fetchJobService.SearchJobsByContentAsync(query);
        if (jobs.Count==0)
        {
            return Ok("No jobs for this querry were found");
        }
        return Ok(jobs);
    }

    [HttpGet("search/position/{query}")]
    public async Task<IActionResult> SearchJobsByPosition(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return BadRequest("Search query cannot be empty.");
        }
        var jobs = await _fetchJobService.SearchJobsByPositionAsync(query);
        if (jobs.Count == 0)
        {
            return Ok("No jobs for this querry were found");
        }
        return Ok(jobs);
    }

    [HttpPost("upload")]
    public async Task<IActionResult> CreateJob([FromBody] Job job)
    {

        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        bool result = await _createJobService.ExecuteAsync(job);

        if (result)
        {
            return Ok(new { message = "Created successfully" }) ;
        }

        return BadRequest(new { error = "Error creating article" });
    }

    [HttpDelete("delete/{job_id}")]
    public async Task<IActionResult> DeleteJobById(int job_id)
    {
        bool result = await _deleteJobService.ExecuteAsync(job_id);
        if (result)
        {
            return Ok("Deleted successfuly");
        }
        return NotFound($"Job with id:{job_id} wasn't found or deletion failed");
    }


    [HttpPut("update")]
    public async Task<IActionResult> UpdateJob([FromBody] Job job)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }
        bool result = await _updateJobService.ExecuteAsync(job);
        if (result)
        {
            return Ok("Job updated successfully!");
        }
        return BadRequest("Error updating article");
    }


    [HttpPost("apply/{user_id}/{job_id}/{resumeId}")]
    public async Task<IActionResult> ApplyOnJob(int user_id, int job_id, string resumeId)
    {

        var response = await _applyService.ApplyToJob(user_id, job_id, resumeId);
        if (response == 1)
        {
            bool? respone = await _notisLogService.JobNotification(user_id, job_id, "apply");
            return Ok(new { message = $"User {user_id} applied on job : {job_id} successfully!" });
        }
        else if (response == 0)
        {
            return Ok(new { message = $"User {user_id} already applied to job: {job_id}..." });
        }
        else
        {
            return BadRequest(new { error = $"Error when User:{user_id} tries to apply on job: {job_id}" });
        }

    }


    [HttpDelete("apply/remove/{user_id}/{job_id}")]
    public async Task<IActionResult> RemoveApplyJob(int user_id, int job_id)
    {

        var response = await _applyService.Remove(user_id, job_id);
        if (response == 1)
        {
            bool? result = await _notisLogService.JobNotification(user_id, job_id, "unapply");
            return Ok(new { message = $"User {user_id} removed apply from job: {job_id} successfully!" });
        }
        else if (response == 0)
        {
            return Ok(new { message = $"User {user_id} hasn't applied to job: {job_id} to begin with!" });
        }
        else
        {
            return BadRequest(new { error = $"Error when User:{user_id} tries to remove apply from job:{job_id}" });
        }

    }

    [HttpGet("apply/check/{user_id}/{job_id}")]
    public async Task<IActionResult> CheckApplyJob(int user_id, int job_id)
    {
        return Ok(await _applyService.Check(user_id, job_id));
    }


    [HttpPut("apply/update/{job_id}")]
    public async Task<IActionResult> UpdateJobApplyCount(int job_id)
    {
        bool? response = await _applyService.UpdateJob(job_id);
        if (response == true)
        {
            return Ok(new { message = $"Job:{job_id} apply count updated" });
        }
        else
        {
            return BadRequest(new { message = $"[INTERNAL ERROR] Can't update job:{job_id} apply count" });
        }

    }

    [HttpGet("view/who/applied/to/your/job/{user_id}/{job_id}")]
    public async Task<IActionResult> CheckApplyCount(int user_id, int job_id)
    {
        if (await _fetchJobService.CheckOwnership(user_id, job_id))
        {
            return Ok(await _fetchJobService.SeeWhoApplied(job_id));
        }
        else
        {
            return BadRequest(new { error = $"Job doesn't belong to issuer with id :{user_id} to freely view appliers" });

        }
    }

    [HttpPost("view/{user_id}/{job_id}")]
    public async Task<IActionResult> ViewJob(int user_id, int job_id)
    {

        var response = await _view.MarkonJob(user_id, job_id);
        if (response == 1)
        {
            return Ok(new { message = $"User {user_id} viewed job:{job_id} successfully!" });
        }
        else if (response == 0)
        {
            return Ok(new { message = $"User {user_id} viewed job: {job_id}..." });
        }
        else
        {
            return BadRequest(new { error = $"Error when User:{user_id} tries to view job: {job_id}" });
        }

    }
    //[HttpGet("search/content/{searchText}")]
    //public async Task<IActionResult> SearchJobsByContent(string searchText)
    //{
    //    if (string.IsNullOrWhiteSpace(searchText))
    //    {
    //        return BadRequest("Search query cannot be empty.");
    //    }

    //    var articles = await _articleService.SearchArticlesByContentAsync(searchText);
    //    if (articles is null)
    //    {
    //        return NotFound("No articles for this querry were found");
    //    }
    //    return Ok(JsonConvert.SerializeObject(articles));
    //}

    //[HttpGet("search/author/{author}")]
    //public async Task<IActionResult> SearchJobsByAuthor(string author)
    //{
    //    if (string.IsNullOrWhiteSpace(author))
    //    {
    //        return BadRequest("Search query cannot be empty.");
    //    }

    //    var articles = await _articleService.SearchArticlesByAuthorAsync(author);
    //    if (articles is null)
    //    {
    //        return NotFound("No articles for this querry were found");
    //    }
    //    return Ok(JsonConvert.SerializeObject(articles));
    //}

    //[HttpGet("search/title/{title}")]
    //public async Task<IActionResult> SearchJobsByTitle(string title)
    //{
    //    if (string.IsNullOrWhiteSpace(title))
    //    {
    //        return BadRequest("Search query cannot be empty.");
    //    }

    //    var articles = await _articleService.SearchArticlesByTitleAsync(title);
    //    if (articles is null)
    //    {
    //        return NotFound("No articles for this querry were found");
    //    }
    //    return Ok(JsonConvert.SerializeObject(articles));
    //}

}
