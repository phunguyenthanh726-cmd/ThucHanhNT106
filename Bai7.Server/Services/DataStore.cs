using System.Text.Json;
using Bai7.Server.Models;

namespace Bai7.Server.Services;

public sealed class DataStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _dataFilePath;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private StoreSnapshot _snapshot;

    public DataStore(IWebHostEnvironment env)
    {
        string appDataDir = Path.Combine(env.ContentRootPath, "App_Data");
        Directory.CreateDirectory(appDataDir);
        _dataFilePath = Path.Combine(appDataDir, "bai7-data.json");
        _snapshot = LoadOrSeed();
    }

    public UserEntity? FindUserByUsername(string username)
    {
        _lock.Wait();
        try
        {
            return _snapshot.Users.FirstOrDefault(u =>
                string.Equals(u.Username, username.Trim(), StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            _lock.Release();
        }
    }

    public UserEntity? FindUserById(int id)
    {
        _lock.Wait();
        try
        {
            return _snapshot.Users.FirstOrDefault(u => u.Id == id);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<(UserEntity? User, string? Error)> CreateUserAsync(SignUpRequest request)
    {
        await _lock.WaitAsync();
        try
        {
            string username = request.Username.Trim();
            string email = request.Email.Trim();

            if (_snapshot.Users.Any(u => string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase)))
            {
                return (null, "Username already exists");
            }

            if (_snapshot.Users.Any(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase)))
            {
                return (null, "Email already exists");
            }

            (string hash, string salt) = PasswordHasher.HashPassword(request.Password);
            var user = new UserEntity
            {
                Id = _snapshot.NextUserId++,
                Username = username,
                Email = email,
                EmailVerified = false,
                PasswordHash = hash,
                PasswordSalt = salt,
                FirstName = request.FirstName.Trim(),
                LastName = request.LastName.Trim(),
                Avatar = null,
                Sex = request.Sex,
                Birthday = request.Birthday.Trim(),
                Language = string.IsNullOrWhiteSpace(request.Language) ? "vi" : request.Language.Trim(),
                Phone = request.Phone.Trim(),
                PhoneVerified = false,
                IsActive = true,
                IsSuperuser = false
            };

            _snapshot.Users.Add(user);
            await PersistAsync();
            return (user, null);
        }
        finally
        {
            _lock.Release();
        }
    }

    public (List<DishEntity> Items, int Total) GetAllDishesPaged(int current, int pageSize)
    {
        _lock.Wait();
        try
        {
            int total = _snapshot.Dishes.Count;
            List<DishEntity> items = _snapshot.Dishes
                .OrderByDescending(d => d.Id)
                .Skip((current - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            return (items, total);
        }
        finally
        {
            _lock.Release();
        }
    }

    public (List<DishEntity> Items, int Total) GetMyDishesPaged(string username, int current, int pageSize)
    {
        _lock.Wait();
        try
        {
            List<DishEntity> mine = _snapshot.Dishes
                .Where(d => string.Equals(d.NguoiDongGop, username, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(d => d.Id)
                .ToList();
            int total = mine.Count;
            List<DishEntity> items = mine
                .Skip((current - 1) * pageSize)
                .Take(pageSize)
                .ToList();
            return (items, total);
        }
        finally
        {
            _lock.Release();
        }
    }

    public DishEntity? GetDishById(int id)
    {
        _lock.Wait();
        try
        {
            return _snapshot.Dishes.FirstOrDefault(d => d.Id == id);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<DishEntity> AddDishAsync(AddDishRequest request, string contributorUsername)
    {
        await _lock.WaitAsync();
        try
        {
            var dish = new DishEntity
            {
                Id = _snapshot.NextDishId++,
                TenMonAn = request.TenMonAn.Trim(),
                Gia = request.Gia,
                MoTa = request.MoTa?.Trim() ?? string.Empty,
                HinhAnh = request.HinhAnh?.Trim() ?? string.Empty,
                DiaChi = request.DiaChi.Trim(),
                NguoiDongGop = contributorUsername
            };

            _snapshot.Dishes.Add(dish);
            await PersistAsync();
            return dish;
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<(DishEntity? Deleted, bool Forbidden)> DeleteDishAsync(int id, UserEntity requester)
    {
        await _lock.WaitAsync();
        try
        {
            DishEntity? dish = _snapshot.Dishes.FirstOrDefault(d => d.Id == id);
            if (dish is null)
            {
                return (null, false);
            }

            bool isOwner = string.Equals(dish.NguoiDongGop, requester.Username, StringComparison.OrdinalIgnoreCase);
            if (!isOwner && !requester.IsSuperuser)
            {
                return (null, true);
            }

            _snapshot.Dishes.Remove(dish);
            await PersistAsync();
            return (dish, false);
        }
        finally
        {
            _lock.Release();
        }
    }

    private StoreSnapshot LoadOrSeed()
    {
        if (File.Exists(_dataFilePath))
        {
            try
            {
                string json = File.ReadAllText(_dataFilePath);
                StoreSnapshot? loaded = JsonSerializer.Deserialize<StoreSnapshot>(json);
                if (loaded is not null)
                {
                    return loaded;
                }
            }
            catch
            {
                // Fall back to fresh seed if persisted file is corrupt
            }
        }

        StoreSnapshot seeded = CreateSeedSnapshot();
        PersistSync(seeded);
        return seeded;
    }

    private async Task PersistAsync()
    {
        string tempPath = _dataFilePath + ".tmp";
        string json = JsonSerializer.Serialize(_snapshot, JsonOptions);
        await File.WriteAllTextAsync(tempPath, json);
        File.Move(tempPath, _dataFilePath, overwrite: true);
    }

    private void PersistSync(StoreSnapshot snapshot)
    {
        string tempPath = _dataFilePath + ".tmp";
        string json = JsonSerializer.Serialize(snapshot, JsonOptions);
        File.WriteAllText(tempPath, json);
        File.Move(tempPath, _dataFilePath, overwrite: true);
    }

    private static StoreSnapshot CreateSeedSnapshot()
    {
        var snapshot = new StoreSnapshot();

        static UserEntity MakeUser(int id, string username, string email, string firstName, string lastName, int sex, string birthday, string phone, bool isSuperuser)
        {
            (string hash, string salt) = PasswordHasher.HashPassword("123456");
            return new UserEntity
            {
                Id = id,
                Username = username,
                Email = email,
                EmailVerified = true,
                PasswordHash = hash,
                PasswordSalt = salt,
                FirstName = firstName,
                LastName = lastName,
                Avatar = null,
                Sex = sex,
                Birthday = birthday,
                Language = "vi",
                Phone = phone,
                PhoneVerified = true,
                IsActive = true,
                IsSuperuser = isSuperuser
            };
        }

        snapshot.Users.AddRange([
            MakeUser(1, "admin", "admin@uit.edu.vn", "Admin", "NT106", 0, "1998-01-15", "0900000001", isSuperuser: true),
            MakeUser(2, "student", "student@gm.uit.edu.vn", "An", "Nguyễn Văn", 0, "2004-05-20", "0912345678", isSuperuser: false),
            MakeUser(3, "linhuit", "linh@gm.uit.edu.vn", "Linh", "Trần Thị", 1, "2004-09-12", "0987654321", isSuperuser: false)
        ]);
        snapshot.NextUserId = 4;

        snapshot.Dishes.AddRange([
            new DishEntity
            {
                Id = 1, TenMonAn = "Phở Bò Tái Nạm", Gia = 50000,
                MoTa = "Nước dùng ninh xương bò 12 giờ, ăn kèm thịt tái, nạm giòn và rau quế.",
                HinhAnh = "/images/pho-bo.png", DiaChi = "Cổng sau ĐH CNTT, Thủ Đức", NguoiDongGop = "admin"
            },
            new DishEntity
            {
                Id = 2, TenMonAn = "Bún Bò Huế", Gia = 45000,
                MoTa = "Đậm vị sả ớt và mắm ruốc Huế, đầy đủ chả cua, nạm bò và huyết.",
                HinhAnh = "/images/bun-bo-hue.png", DiaChi = "Khu phố 6, Linh Trung, Thủ Đức", NguoiDongGop = "student"
            },
            new DishEntity
            {
                Id = 3, TenMonAn = "Cơm Tấm Sườn Bì", Gia = 40000,
                MoTa = "Sườn nướng mật ong thơm lừng, bì thính, chả trứng và nước mắm kẹo.",
                HinhAnh = "/images/com-tam.png", DiaChi = "Đường Võ Văn Ngân, Thủ Đức", NguoiDongGop = "linhuit"
            },
            new DishEntity
            {
                Id = 4, TenMonAn = "Bánh Mì Thịt Nướng", Gia = 25000,
                MoTa = "Bánh mì giòn rụm, thịt nướng than hoa, đồ chua và sốt bơ trứng.",
                HinhAnh = "/images/banh-mi.png", DiaChi = "Ngã tư Thủ Đức", NguoiDongGop = "student"
            },
            new DishEntity
            {
                Id = 5, TenMonAn = "Hủ Tiếu Nam Vang", Gia = 45000,
                MoTa = "Tôm tươi, thịt bằm, gan, trứng cút cùng nước lèo ngọt thanh.",
                HinhAnh = "/images/hu-tieu.png", DiaChi = "Đường Hoàng Diệu 2, Thủ Đức", NguoiDongGop = "admin"
            },
            new DishEntity
            {
                Id = 6, TenMonAn = "Bún Thịt Nướng", Gia = 38000,
                MoTa = "Thịt heo nướng sả, chả giò giòn, đậu phộng rang và rau sống tươi.",
                HinhAnh = "/images/bun-thit-nuong.png", DiaChi = "KTX Khu B, ĐHQG-HCM", NguoiDongGop = "linhuit"
            },
            new DishEntity
            {
                Id = 7, TenMonAn = "Bánh Xèo Miền Tây", Gia = 55000,
                MoTa = "Vỏ bánh vàng giòn béo cốt dừa, nhân tôm thịt giá đỗ, cuốn cải bẹ xanh.",
                HinhAnh = "/images/banh-xeo.png", DiaChi = "Đường Tô Vĩnh Diện, Dĩ An", NguoiDongGop = "admin"
            },
            new DishEntity
            {
                Id = 8, TenMonAn = "Mì Quảng Gà", Gia = 42000,
                MoTa = "Sợi mì vàng đặc trưng, gà ta kho nghệ, bánh tráng mè và đậu phộng.",
                HinhAnh = "/images/mi-quang.png", DiaChi = "Làng Đại học, Thủ Đức", NguoiDongGop = "student"
            },
            new DishEntity
            {
                Id = 9, TenMonAn = "Gỏi Cuốn Tôm Thịt", Gia = 30000,
                MoTa = "Cuốn tươi thanh mát với tôm, thịt luộc, bún, hẹ chấm tương đen.",
                HinhAnh = "/images/goi-cuon.png", DiaChi = "Nhà văn hóa Sinh viên, ĐHQG", NguoiDongGop = "linhuit"
            },
            new DishEntity
            {
                Id = 10, TenMonAn = "Bún Chả Hà Nội", Gia = 48000,
                MoTa = "Chả viên và chả miếng nướng than, nước mắm chua ngọt đu đủ xanh.",
                HinhAnh = "/images/bun-cha.png", DiaChi = "Đường Kha Vạn Cân, Thủ Đức", NguoiDongGop = "admin"
            },
            new DishEntity
            {
                Id = 11, TenMonAn = "Cao Lầu Hội An", Gia = 45000,
                MoTa = "Sợi cao lầu dai giòn, thịt xá xíu đậm đà, tóp mỡ và rau đắng.",
                HinhAnh = "/images/cao-lau.png", DiaChi = "Đường Lê Văn Việt, TP. Thủ Đức", NguoiDongGop = "student"
            },
            new DishEntity
            {
                Id = 12, TenMonAn = "Chả Giò Rế", Gia = 35000,
                MoTa = "Vỏ bánh rế chiên giòn tan, nhân khoai môn thịt bằm nấm mèo.",
                HinhAnh = "/images/cha-gio.png", DiaChi = "Đường Đặng Văn Bi, Thủ Đức", NguoiDongGop = "linhuit"
            }
        ]);
        snapshot.NextDishId = 13;

        return snapshot;
    }
}
