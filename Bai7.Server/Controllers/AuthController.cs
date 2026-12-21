using Bai7.Server.Models;
using Bai7.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bai7.Server.Controllers;

[ApiController]
[Route("auth")]
[Tags("Auth")]
public sealed class AuthController : ControllerBase
{
    private readonly DataStore _dataStore;
    private readonly JwtTokenService _jwtTokenService;

    public AuthController(DataStore dataStore, JwtTokenService jwtTokenService)
    {
        _dataStore = dataStore;
        _jwtTokenService = jwtTokenService;
    }

    /// <summary>
    /// Đăng nhập lấy JWT token (OAuth2 password flow). Yêu cầu gửi dạng multipart/form-data hoặc application/x-www-form-urlencoded.
    /// </summary>
    [HttpPost("token")]
    [AllowAnonymous]
    [Consumes("multipart/form-data", "application/x-www-form-urlencoded")]
    [ProducesResponseType<TokenResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status401Unauthorized)]
    public IActionResult Login([FromForm] LoginFormRequest form)
    {
        if (!Request.HasFormContentType)
        {
            return BadRequest(new ErrorResponse(
                "Endpoint /auth/token yêu cầu dữ liệu dạng form-data (MultipartFormDataContent hoặc application/x-www-form-urlencoded) gồm username và password."));
        }

        string? username = form.username?.Trim();
        string? password = form.password;

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
        {
            return BadRequest(new ErrorResponse("Vui lòng cung cấp đầy đủ username và password."));
        }

        UserEntity? user = _dataStore.FindUserByUsername(username);
        if (user is null || !user.IsActive ||
            !PasswordHasher.VerifyPassword(password, user.PasswordHash, user.PasswordSalt))
        {
            return Unauthorized(new ErrorResponse("Incorrect username or password"));
        }

        string accessToken = _jwtTokenService.GenerateToken(user);
        return Ok(new TokenResponse("Bearer", accessToken));
    }
}
