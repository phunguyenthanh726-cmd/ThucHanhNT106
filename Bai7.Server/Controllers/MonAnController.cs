using System.Security.Claims;
using Bai7.Server.Models;
using Bai7.Server.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bai7.Server.Controllers;

[ApiController]
[Route("api/v1/monan")]
[Authorize]
[Tags("Món Ăn")]
public sealed class MonAnController : ControllerBase
{
    private readonly DataStore _dataStore;

    public MonAnController(DataStore dataStore)
    {
        _dataStore = dataStore;
    }

    /// <summary>
    /// Lấy danh sách tất cả món ăn cộng đồng có phân trang.
    /// </summary>
    [HttpPost("all")]
    [Consumes("application/json")]
    [ProducesResponseType<PaginatedDishesResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status422UnprocessableEntity)]
    public IActionResult GetAll([FromBody] PaginationRequest request)
    {
        if (request.Current < 1)
        {
            return UnprocessableEntity(new ErrorResponse("current phải lớn hơn hoặc bằng 1."));
        }

        if (request.PageSize is < 1 or > 100)
        {
            return UnprocessableEntity(new ErrorResponse("pageSize phải nằm trong khoảng từ 1 đến 100."));
        }

        (List<DishEntity> items, int total) = _dataStore.GetAllDishesPaged(request.Current, request.PageSize);
        return Ok(new PaginatedDishesResponse
        {
            Data = items.Select(d => d.ToResponse(ResolveImageUrl)).ToList(),
            Pagination = new PaginationMeta
            {
                Current = request.Current,
                PageSize = request.PageSize,
                Total = total
            }
        });
    }

    /// <summary>
    /// Lấy danh sách các món ăn do người dùng hiện tại đóng góp (có phân trang).
    /// </summary>
    [HttpPost("my-dishes")]
    [Consumes("application/json")]
    [ProducesResponseType<PaginatedDishesResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status422UnprocessableEntity)]
    public IActionResult GetMyDishes([FromBody] PaginationRequest request)
    {
        UserEntity? currentUser = GetCurrentUser();
        if (currentUser is null)
        {
            return Unauthorized(new ErrorResponse("Could not validate credentials"));
        }

        if (request.Current < 1)
        {
            return UnprocessableEntity(new ErrorResponse("current phải lớn hơn hoặc bằng 1."));
        }

        if (request.PageSize is < 1 or > 100)
        {
            return UnprocessableEntity(new ErrorResponse("pageSize phải nằm trong khoảng từ 1 đến 100."));
        }

        (List<DishEntity> items, int total) = _dataStore.GetMyDishesPaged(currentUser.Username, request.Current, request.PageSize);
        return Ok(new PaginatedDishesResponse
        {
            Data = items.Select(d => d.ToResponse(ResolveImageUrl)).ToList(),
            Pagination = new PaginationMeta
            {
                Current = request.Current,
                PageSize = request.PageSize,
                Total = total
            }
        });
    }

    /// <summary>
    /// Lấy thông tin chi tiết một món ăn theo ID.
    /// </summary>
    [HttpGet("{id:int}")]
    [ProducesResponseType<DishResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status404NotFound)]
    public IActionResult GetById(int id)
    {
        DishEntity? dish = _dataStore.GetDishById(id);
        if (dish is null)
        {
            return NotFound(new ErrorResponse("Dish not found"));
        }

        return Ok(dish.ToResponse(ResolveImageUrl));
    }

    /// <summary>
    /// Thêm món ăn mới (nguoi_dong_gop tự động lấy từ JWT token).
    /// </summary>
    [HttpPost("add")]
    [Consumes("application/json")]
    [ProducesResponseType<DishResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<IActionResult> AddDish([FromBody] AddDishRequest request)
    {
        UserEntity? currentUser = GetCurrentUser();
        if (currentUser is null)
        {
            return Unauthorized(new ErrorResponse("Could not validate credentials"));
        }

        if (string.IsNullOrWhiteSpace(request.TenMonAn))
        {
            return UnprocessableEntity(new ErrorResponse("ten_mon_an không được để trống."));
        }

        if (request.Gia < 0)
        {
            return UnprocessableEntity(new ErrorResponse("gia phải lớn hơn hoặc bằng 0."));
        }

        if (string.IsNullOrWhiteSpace(request.DiaChi))
        {
            return UnprocessableEntity(new ErrorResponse("dia_chi không được để trống."));
        }

        DishEntity created = await _dataStore.AddDishAsync(request, currentUser.Username);
        return Ok(created.ToResponse(ResolveImageUrl));
    }

    /// <summary>
    /// Xóa một món ăn theo ID (chỉ người đóng góp hoặc admin được phép xóa).
    /// </summary>
    [HttpDelete("{id:int}")]
    [ProducesResponseType<DishResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status403Forbidden)]
    [ProducesResponseType<ErrorResponse>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteDish(int id)
    {
        UserEntity? currentUser = GetCurrentUser();
        if (currentUser is null)
        {
            return Unauthorized(new ErrorResponse("Could not validate credentials"));
        }

        (DishEntity? deleted, bool forbidden) = await _dataStore.DeleteDishAsync(id, currentUser);
        if (forbidden)
        {
            return StatusCode(StatusCodes.Status403Forbidden,
                new ErrorResponse("You do not have permission to delete this dish"));
        }

        if (deleted is null)
        {
            return NotFound(new ErrorResponse("Dish not found"));
        }

        return Ok(deleted.ToResponse(ResolveImageUrl));
    }

    private UserEntity? GetCurrentUser()
    {
        string? sub = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(sub, out int userId) ? _dataStore.FindUserById(userId) : null;
    }

    private string ResolveImageUrl(string imagePath)
    {
        if (string.IsNullOrWhiteSpace(imagePath))
        {
            return string.Empty;
        }

        if (imagePath.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            imagePath.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            return imagePath;
        }

        string relative = imagePath.StartsWith('/') ? imagePath : "/" + imagePath;
        return $"{Request.Scheme}://{Request.Host}{relative}";
    }
}
