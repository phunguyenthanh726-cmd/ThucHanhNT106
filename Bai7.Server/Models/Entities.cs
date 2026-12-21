namespace Bai7.Server.Models;

public sealed class UserEntity
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool EmailVerified { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public string PasswordSalt { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Avatar { get; set; }
    public int Sex { get; set; }
    public string Birthday { get; set; } = string.Empty;
    public string Language { get; set; } = "vi";
    public string Phone { get; set; } = string.Empty;
    public bool PhoneVerified { get; set; }
    public bool IsActive { get; set; } = true;
    public bool IsSuperuser { get; set; }

    public UserResponse ToResponse() => new()
    {
        Id = Id,
        Username = Username,
        Email = Email,
        EmailVerified = EmailVerified,
        FirstName = FirstName,
        LastName = LastName,
        Avatar = Avatar,
        Sex = Sex,
        Birthday = Birthday,
        Language = Language,
        Phone = Phone,
        PhoneVerified = PhoneVerified,
        IsActive = IsActive,
        IsSuperuser = IsSuperuser
    };
}

public sealed class DishEntity
{
    public int Id { get; set; }
    public string TenMonAn { get; set; } = string.Empty;
    public decimal Gia { get; set; }
    public string MoTa { get; set; } = string.Empty;
    public string HinhAnh { get; set; } = string.Empty;
    public string DiaChi { get; set; } = string.Empty;
    public string NguoiDongGop { get; set; } = string.Empty;

    public DishResponse ToResponse(Func<string, string>? resolveImageUrl = null) => new()
    {
        Id = Id,
        TenMonAn = TenMonAn,
        Gia = Gia,
        MoTa = MoTa,
        HinhAnh = resolveImageUrl is not null ? resolveImageUrl(HinhAnh) : HinhAnh,
        DiaChi = DiaChi,
        NguoiDongGop = NguoiDongGop
    };
}

public sealed class StoreSnapshot
{
    public int NextUserId { get; set; } = 1;
    public int NextDishId { get; set; } = 1;
    public List<UserEntity> Users { get; set; } = [];
    public List<DishEntity> Dishes { get; set; } = [];
}
