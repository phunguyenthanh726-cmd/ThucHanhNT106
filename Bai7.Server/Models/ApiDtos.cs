using System.Text.Json.Serialization;

namespace Bai7.Server.Models;

public sealed record ErrorResponse(
    [property: JsonPropertyName("detail")] string Detail);

public sealed record TokenResponse(
    [property: JsonPropertyName("token_type")] string TokenType,
    [property: JsonPropertyName("access_token")] string AccessToken);

public sealed class LoginFormRequest
{
    public string? username { get; set; }
    public string? password { get; set; }
}

public sealed class SignUpRequest
{
    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("password")]
    public string Password { get; set; } = string.Empty;

    [JsonPropertyName("first_name")]
    public string FirstName { get; set; } = string.Empty;

    [JsonPropertyName("last_name")]
    public string LastName { get; set; } = string.Empty;

    /// <summary>0 = Male (Nam), 1 = Female (Nữ)</summary>
    [JsonPropertyName("sex")]
    public int Sex { get; set; }

    /// <summary>Định dạng yyyy-MM-dd (chấp nhận cả ISO-8601)</summary>
    [JsonPropertyName("birthday")]
    public string Birthday { get; set; } = string.Empty;

    [JsonPropertyName("language")]
    public string Language { get; set; } = "vi";

    [JsonPropertyName("phone")]
    public string Phone { get; set; } = string.Empty;
}

public sealed class UserResponse
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("email_verified")]
    public bool EmailVerified { get; set; }

    [JsonPropertyName("first_name")]
    public string FirstName { get; set; } = string.Empty;

    [JsonPropertyName("last_name")]
    public string LastName { get; set; } = string.Empty;

    [JsonPropertyName("avatar")]
    public string? Avatar { get; set; }

    [JsonPropertyName("sex")]
    public int Sex { get; set; }

    [JsonPropertyName("birthday")]
    public string Birthday { get; set; } = string.Empty;

    [JsonPropertyName("language")]
    public string Language { get; set; } = "vi";

    [JsonPropertyName("phone")]
    public string Phone { get; set; } = string.Empty;

    [JsonPropertyName("phone_verified")]
    public bool PhoneVerified { get; set; }

    [JsonPropertyName("is_active")]
    public bool IsActive { get; set; } = true;

    [JsonPropertyName("is_superuser")]
    public bool IsSuperuser { get; set; }
}

public sealed class PaginationRequest
{
    [JsonPropertyName("current")]
    public int Current { get; set; } = 1;

    [JsonPropertyName("pageSize")]
    public int PageSize { get; set; } = 5;
}

public sealed class PaginationMeta
{
    [JsonPropertyName("current")]
    public int Current { get; set; }

    [JsonPropertyName("pageSize")]
    public int PageSize { get; set; }

    [JsonPropertyName("total")]
    public int Total { get; set; }
}

public sealed class AddDishRequest
{
    [JsonPropertyName("ten_mon_an")]
    public string TenMonAn { get; set; } = string.Empty;

    [JsonPropertyName("gia")]
    public decimal Gia { get; set; }

    [JsonPropertyName("mo_ta")]
    public string MoTa { get; set; } = string.Empty;

    [JsonPropertyName("hinh_anh")]
    public string HinhAnh { get; set; } = string.Empty;

    [JsonPropertyName("dia_chi")]
    public string DiaChi { get; set; } = string.Empty;
}

public sealed class DishResponse
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("ten_mon_an")]
    public string TenMonAn { get; set; } = string.Empty;

    [JsonPropertyName("gia")]
    public decimal Gia { get; set; }

    [JsonPropertyName("mo_ta")]
    public string MoTa { get; set; } = string.Empty;

    [JsonPropertyName("hinh_anh")]
    public string HinhAnh { get; set; } = string.Empty;

    [JsonPropertyName("dia_chi")]
    public string DiaChi { get; set; } = string.Empty;

    [JsonPropertyName("nguoi_dong_gop")]
    public string NguoiDongGop { get; set; } = string.Empty;
}

public sealed class PaginatedDishesResponse
{
    [JsonPropertyName("data")]
    public List<DishResponse> Data { get; set; } = [];

    [JsonPropertyName("pagination")]
    public PaginationMeta Pagination { get; set; } = new();
}
