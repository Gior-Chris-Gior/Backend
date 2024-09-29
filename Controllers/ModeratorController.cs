using Backend.Interfaces;
using Backend.Modules;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Reflection.PortableExecutable;
using Backend.Methods.Articles;
using Backend.Methods.Comments;
using Backend.Methods;
using Backend.Methods.Users;

[Route("api/moderator")]
[ApiController]
public class ModeratorController : ControllerBase
{
    private readonly string _connectionString;
    private readonly ModeratorSpecial _service;
    private readonly getUser _userService;
    private readonly GetArticle _articleService;

    public ModeratorController(IApplicationConfiguration appConfig)
    {
        _connectionString = appConfig.connectionString;
        _service = new ModeratorSpecial(_connectionString);
        _userService = new getUser(_connectionString);
        _articleService = new GetArticle(_connectionString);
    }

    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers()
    {
        return Ok(await _service.GetAllUsersList());
    }

    [HttpGet("profiles/{user_id}")]
    public async Task<IActionResult> GetUserProfile(int user_id)
    {
        User response = await _userService.GetUser(user_id);
        var to_return = new
        {
            id = response.id,
            email = response.email,
            phone = response.phone,
            role = response.role,
            name = response.name,
            lastname = response.lastname,
            birthdate = response.birthdate,
            interests = response.interests,
            profile_description = response.profile_description,
            profile_picture = response.profile_picture,
        };
        return Ok(to_return);
    }

    [HttpGet("comments/{user_id}")]
    public async Task<IActionResult> GetAllCommentsByUser(int user_id)
    {
        return Ok(await _service.GetAllCommentsByUser(user_id));
    }

    [HttpGet("articles/{user_id}")]
    public async Task<IActionResult> GetAllArticlesByUser(int user_id)
    {
        return Ok(await _articleService.GetArticlesByAuthorModerated(user_id));
    }

    [HttpGet("users/count")]
    public async Task<IActionResult> GetUsersCount()
    {
        return Ok(_service.GetUsersCount());
    }
}