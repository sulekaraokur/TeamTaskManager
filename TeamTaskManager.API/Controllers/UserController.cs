using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeamTaskManager.API.DTOs;
using TeamTaskManager.API.Interfaces;

namespace TeamTaskManager.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly IUserRepository _userRepository;

    public UserController(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllUsers()
    {
        // Simple list of all users for invitation purposes
        // In a real app, this should be paginated/searched
        var users = await _userRepository.GetAllUsersAsync();
        
        var response = users.Select(u => new UserDto(
            u.Id,
            u.Username,
            u.Email,
            "Member" // Global role, unused in project RBAC for now
        ));

        return Ok(response);
    }
}

public record UserDto(int Id, string Username, string Email, string Role);
