using System.Net.Mail;
using System.Security.Claims;
using Bai7.Server.Models;
using Bai7.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bai7.Server.Controllers;

[ApiController]
[Route("api/v1/user")]
[Tags("User")]
public sealed class UserController : ControllerBase
{
    private readonly DataStore _dataStore;

    public UserController(DataStore dataStore)
    {
        _dataStore = dataStore;
    }

    /// <summary>
    /// Đăng ký tài khoản người dùng mới.
    /// </summary>
    [HttpPost("signup")]
    [AllowAnonymous]
    [Consumes("application/json")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> SignUp([FromBody] SignUpRequest request)
    {
        string username = request.Username?.Trim() ?? string.Empty;
        if (username.Length is < 3 or > 50)
        {
            return UnprocessableEntity(new ErrorResponse("username phải có độ dài từ 3 đến 50 ký tự."));
        }

        string email = request.Email?.Trim() ?? string.Empty;
        if (string.IsNullOrEmpty(email) || !IsValidEmail(email))
        {
            return UnprocessableEntity(new ErrorResponse("email không đúng định dạng."));
        }

        if (string.IsNullOrEmpty(request.Password) || request.Password.Length < 4)
        {
            return UnprocessableEntity(new ErrorResponse("password phải có ít nhất 4 ký tự."));
        }

        if (request.Sex is not (0 or 1))
        {
            return UnprocessableEntity(new ErrorResponse("sex phải là 0 (Male/Nam) hoặc 1 (Female/Nữ)."));
        }

        if (!string.IsNullOrWhiteSpace(request.Birthday))
        {
            if (!DateTime.TryParse(request.Birthday, out DateTime parsedBirthday))
            {
                return UnprocessableEntity(new ErrorResponse("birthday không đúng định dạng ngày (yyyy-MM-dd)."));
            }
            request.Birthday = parsedBirthday.ToString("yyyy-MM-dd");
        }
        else
        {
            request.Birthday = "2000-01-01";
        }

        (UserEntity? user, string? error) = await _dataStore.CreateUserAsync(request);
        if (user is null)
        {
            return BadRequest(new ErrorResponse(error ?? "Không thể tạo tài khoản."));
        }

        return Ok(user.ToResponse());
    }

    /// <summary>
    /// Lấy thông tin tài khoản hiện tại từ JWT Bearer token (Bài 6).
    /// </summary>
    [HttpGet("me")]
    [Authorize]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status401Unauthorized)]
    public IActionResult GetMe()
    {
        string? sub = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(sub, out int userId))
        {
            return Unauthorized(new ErrorResponse("Could not validate credentials"));
        }

        UserEntity? user = _dataStore.FindUserById(userId);
        if (user is null || !user.IsActive)
        {
            return Unauthorized(new ErrorResponse("Could not validate credentials"));
        }

        return Ok(user.ToResponse());
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            var addr = new MailAddress(email);
            return string.Equals(addr.Address, email, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }
}
