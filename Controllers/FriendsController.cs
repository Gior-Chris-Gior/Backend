using Backend.Interfaces;
using Backend.Methods.Notifications;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;



[Route("api/friends")]
[ApiController]
public class FriendsController : ControllerBase
{
    private readonly string _connectionString;



    private readonly GetFriendRequests _getFRService;

    private readonly GetFriends _fetchFriend;
    private readonly CreateFriend _createFriend;
    private readonly DeleteFriend _deleteFriend;
    private readonly UpdateFriend _updateFriend;
    private readonly NotisLogService _notisLogService;

    public FriendsController(IApplicationConfiguration appConfig)
    {
        _connectionString = appConfig.connectionString;


        _getFRService = new GetFriendRequests(_connectionString);

        _fetchFriend = new GetFriends(_connectionString);
        _createFriend = new CreateFriend(_connectionString);
        _deleteFriend = new DeleteFriend(_connectionString);
        _updateFriend = new UpdateFriend(_connectionString);
        _notisLogService = new NotisLogService(_connectionString);
    }

    [HttpGet("requests/fetch/sent/{user_id}/{pageNumber}")]
    public async Task<IActionResult> FetchFRSent (int user_id, int pageNumber)
    {
        var response = await _getFRService.GetFriendRequestsSent(user_id, pageNumber);
        if (response is null)
        {
            return NotFound($"FriendRequests sent ascosiated with id:{user_id} don't exist...");
        }
        else
        {
            return Ok(response);
        }
    }


    [HttpGet("requests/fetch/sent/extended/{user_id}/{pageNumber}")]
    public async Task<IActionResult> FetchFRSentExtended(int user_id, int pageNumber)
    {
        var response = await _getFRService.GetFriendRequestsSentExtended(user_id, pageNumber);
        if (response is null)
        {
            return NotFound($"FriendRequests sent ascosiated with id:{user_id} don't exist...");
        }
        else
        {
            return Ok(response);
        }
    }


    [HttpGet("requests/fetch/received/{user_id}/{pageNumber}")]
    public async Task<IActionResult> FetchFRReceived(int user_id, int pageNumber)
    {
        var response = await _getFRService.GetFriendRequestsReceived(user_id, pageNumber);
        if (response is null)
        {
            return NotFound($"FriendRequests received ascosiated with id:{user_id} don't exist...");
        }
        else
        {
            return Ok(response);
        }
    }


    [HttpGet("requests/fetch/received/extended/{user_id}/{pageNumber}")]
    public async Task<IActionResult> FetchFRReceivedExtended(int user_id, int pageNumber)
    {
        var response = await _getFRService.GetFriendRequestsReceivedExtended(user_id, pageNumber);
        if (response is null)
        {
            return NotFound($"FriendRequests received ascosiated with id:{user_id} don't exist...");
        }
        else
        {
            return Ok(response);
        }
    }




    [HttpPost("requests/create/{sender_id}/{receiver_id}")]
    public async Task<IActionResult> CreateFriendRequest(int sender_id, int receiver_id)
    {
        (string status, string status1) = await _fetchFriend.Status(sender_id, receiver_id);
        if (status is null && status1 is null)
        {
            var response = await _createFriend.SEND_REQUEST(sender_id, receiver_id);
            if(response) {
                bool? result = await _notisLogService.FriendNotification(sender_id, receiver_id, "send");
                return Ok("Friend request sent!");
            }
            else
            {
                return BadRequest("Friend Request Faield to sent. But is ok to procceed.");
            }
        }
        return BadRequest($"Existing relation ({status},{status1}) between users {sender_id} and {receiver_id}. Can't create a Friend Request");
        
    }

    [HttpPost("requests/accept/{receiver_id}/{sender_id}")]
    public async Task<IActionResult> AcceptFriendRequest(int receiver_id, int sender_id)
    {
        (string status, string status1) = await _fetchFriend.Status(sender_id, receiver_id);
        if ( (status == "SENT" && status1 == "PENDING") )
        {
            var response = await _createFriend.ACCEPT(sender_id, receiver_id);
            if (response)
            {
                bool? result = await _notisLogService.FriendNotification(receiver_id, sender_id, "accept");
                return Ok("Friend request accepted!");
            }
            else
            {
                return BadRequest("Friend Request Failed to accept. But is ok to procceed.");
            }
        }
        return BadRequest($"Non Existing relation (null,null) or existent forbidding acceptance ({status},{status1}) between users {sender_id} and {receiver_id} . Can't accept the Friend Request");

    }


    [HttpPost("requests/decline/{sender_id}/{receiver_id}")]
    public async Task<IActionResult> DeclineFriendRequest(int sender_id, int receiver_id)
    {
        var response = await _deleteFriend.REMOVE(sender_id, receiver_id);
        if (response)
        {
            bool? result = await _notisLogService.FriendNotification(sender_id, receiver_id, "decline");
            return Ok("Friend request declined!");
        }
        else
        {
            return BadRequest("Failed to decline");
        }
    }


    [HttpDelete("network/remove/{sender_id}/{receiver_id}")]
    public async Task<IActionResult> RemoveFriend(int sender_id, int receiver_id)
    {
        (string status, string status1) = await _fetchFriend.Status(sender_id, receiver_id);
        if (status == "FRIENDS" && status1 == "FRIENDS")
        {
            var response = await _deleteFriend.REMOVE(sender_id, receiver_id);
            if (response)
            {
                return Ok("Friend Removed");
            }
            else
            {
                return BadRequest($"Unable to remove [FRIENDS] status between users {sender_id} and {receiver_id}");
            }
        }else
        {
            return BadRequest($"Users {sender_id} and {receiver_id} share no [FRIENDS] relation to satisfy removal conditions");
        }
            
    }

    [HttpPost("network/block/{sender_id}/{receiver_id}")]
    public async Task<IActionResult> BlockUser(int sender_id, int receiver_id)
    {
        (string status, string status1) = await _fetchFriend.Status(sender_id, receiver_id);
        if (status != "BLOCKED" && status1 != "BLOCKED")
        {
            var response = await _updateFriend.BLOCK(sender_id, receiver_id);
            if (response)
            {
                bool? result = await _notisLogService.FriendNotification(sender_id, receiver_id, "block");
                return Ok($"User {sender_id} blocked {receiver_id}");
            }
            return BadRequest($"Can't set block status between {sender_id} and {receiver_id}");
        }
        else
        {
            return Ok("Already blocked");
        }
    }

    [HttpPost("network/unblock/{sender_id}/{receiver_id}")]
    public async Task<IActionResult> UnblockUser(int sender_id, int receiver_id)
    {
        (string status, string status1) = await _fetchFriend.Status(sender_id, receiver_id);
        if (status == "BLOCKER" && status1 == "BLOCKED")
        {
            var response = await _updateFriend.UNBLOCK(sender_id, receiver_id);
            if (response)
            {
                bool? result = await _notisLogService.FriendNotification(sender_id, receiver_id, "unblock");
                return Ok(new { message = $"Unblocked user with ID {receiver_id} successfully." });
            }
            return BadRequest(new { error = "Generic error." });
        }
        else if (status == "FRIENDS" && status1 == "FRIENDS")
        {
            return BadRequest(new { error = "Can't unblock a friend." });
        }
        return BadRequest(new { error = "The other user must unblock you." });
    }

    [HttpGet("network/friends/{user_id}/{pageNumber}")]
    public async Task<IActionResult> FetchFriends(int user_id, int pageNumber)
    {
        var response = await _fetchFriend.FriendIDsList(user_id, pageNumber);
        if (response is null)
        {
            return NotFound($" User with id:{user_id} seems to have no friends...");
        }
        else
        {
            return Ok(response);
        }
    }

    [HttpGet("network/friends/extended/{user_id}/{pageNumber}")]
    public async Task<IActionResult> FetchFriendsExtended(int user_id, int pageNumber)
    {
        List<object> response = await _fetchFriend.FriendsList(user_id, pageNumber);
        
        return Ok(response);
        
    }

    [HttpGet("network/friends/status/{user_id}/{user_id1}")]
    public async Task<IActionResult> GetFriendStatus(int user_id, int user_id1)
    {
        string response = await _fetchFriend.GetStatus(user_id, user_id1);
        return Ok(new { status = response });
    }

}
