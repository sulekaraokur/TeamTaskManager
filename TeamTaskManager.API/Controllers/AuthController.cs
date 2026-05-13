using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TeamTaskManager.API.Interfaces;

namespace TeamTaskManager.API.Controllers;  

//[Route] kısmı API'nin adresini belirler
//"api/auth"adresinden ulaşacağız

[Route("api/[controller]")]
[ApiController] 
//Bu sınıfın bir API denetleyicisi olduğunu belirtir. 
//Bu, model bağlama, doğrulama ve 
//diğer API özelliklerini otomatik olarak sağlar.
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;
    private readonly IUserRepository _userRepository;

    public AuthController(IAuthService authService, IUserRepository userRepository)
    {
        _authService = authService;
        _userRepository = userRepository;
    }

    [HttpPost("register")] 
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        try
        {
            var result = await _authService.RegisterAsync(request.Username, request.Email, request.Password);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message); 
        }
    }

    [HttpPost("login")] 
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        try
        {
            var result = await _authService.LoginAsync(request.Email, request.Password);
            return Ok(new { Message = result }); 
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
    
    [Authorize]
    [HttpGet("vip-oda")]
    public IActionResult GetSecretVipRoom()
    {
        return Ok(new { Message = "VIP Odaya Hoş Geldiniz! Kimlik doğrulamasını başarıyla geçtiniz." });
    }

    [Authorize]
    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers()
    {
        var users = await _userRepository.GetAllUsersAsync();
        var response = users.Select(u => new { u.Id, u.Username, u.Email });
        return Ok(response);
    }

}

//DTO: Data Transfer Object
//Bu sınıflar, API'ye gelen veriyi temsil eder.
//kullanıcı adı şifre email , paket halinde almak için kullanılır
//record kelimesi c# ta sadece veri taşımak için kullanılan
//hafif ve modern sınıflardır. 

public record RegisterRequest(string Username, string Email, string Password);
public record LoginRequest(string Email, string Password);