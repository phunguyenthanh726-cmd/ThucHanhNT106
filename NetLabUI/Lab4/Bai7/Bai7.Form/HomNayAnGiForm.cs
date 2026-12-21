using System;
using System.Windows.Forms;
using System.Net.Http.Headers;
using System.Text.Json.Nodes;
using System.Text.Json;
using NetLabUI.Lab4.Bai7.Bai7.Share;
namespace NetLabUI.Lab4.Bai7
{
    public partial class HomNayAnGiForm : Form
    {
        string? username;
        string? password;
        string? accessToken = string.Empty;
        private readonly HttpClient httpClient_ = new HttpClient();
        public HomNayAnGiForm()
        {
            InitializeComponent();
            cboPageSize.SelectedIndex = 0;
            cboPage.SelectedIndex = 0;
        }

        private async void btnRandomDish_Click(object? sender, EventArgs e)
        {
            // TODO: Chọn ngẫu nhiên 1 món ăn từ tab hiện tại (All hoặc Tôi đóng góp) và hiển thị RandomDishDialog
        }

        private void btnAddDish_Click(object? sender, EventArgs e)
        {
            // TODO: Mở AddDishForm để thêm món ăn mới (cần đăng nhập có JWT token)

        }
        private async void btnRefresh_Click(object? sender, EventArgs e)
        {
            await LoadDishesAsync();
        }
        private async Task LoadDishesAsync()
        {
            // TODO: Gọi API tải lại danh sách món ăn theo trang và tab hiện tại
            if (accessToken == string.Empty)
            {
                AntdUI.Message.error(this, "Bạn chưa đăng nhập, vui lòng đăng nhập để mở khóa chức năng");
                return;
            }
            string url;
            FlowLayoutPanel targetPanel;
            if (tabDishes.SelectedTab == tpAllDishes)
            {
                url = "https://localhost:7140/api/v1/monan/all";
                targetPanel = flpAllDishes;
            }
            else
            {
                url = "https://localhost:7140/api/v1/monan/my-dishes";
                targetPanel = flpMyDishes;
            }
            httpClient_.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
            if (!int.TryParse(cboPage.Text, out int current))
            {
                AntdUI.Message.error(this, "Vui lòng chọn số trang!");
                return;
            }
            if (!int.TryParse(cboPageSize.Text, out int pageSize))
            {
                AntdUI.Message.error(this, "Vui lòng chọn số món mỗi trang!");
                return;
            }
            JsonObject? jsonObject = new JsonObject()
            {
                ["current"] = current,
                ["pageSize"] = pageSize
            };
            string jsonString = jsonObject.ToJsonString(new JsonSerializerOptions { WriteIndented = true });
            using StringContent content = new StringContent(jsonString, System.Text.Encoding.UTF8, "application/json");
            using HttpResponseMessage response = await httpClient_.PostAsync(url, content);
            string rawJson = await response.Content.ReadAsStringAsync();
            ListDishModelResponse? result = JsonSerializer.Deserialize<ListDishModelResponse>(rawJson);
            if (result == null)
            {
                AntdUI.Message.error(this, "Không đọc được dữ liệu!");
                return;
            }

            List<DishModel>? list = result.data;
            if (list == null)
            {
                AntdUI.Message.error(this, "Không đọc được dữ liệu!");
                return;
            }
            while (targetPanel.Controls.Count > 0)
            {
                targetPanel.Controls[0].Dispose();
            }
            foreach (DishModel dish in list)
            {
                DishCardControl dishCard = new DishCardControl();
                dishCard.lblDishName.Text = dish.name;
                dishCard.lblPrice.Text = dish.price.ToString("N0") + "VNĐ";
                dishCard.lblAddress.Text = dish.address;
                dishCard.lblContributor.Text = dish.contributor;
                if (!string.IsNullOrWhiteSpace(dish.imageUrl))
                {
                    dishCard.picDish.LoadAsync(dish.imageUrl);
                }
                targetPanel.Controls.Add(dishCard);
            }
            int? total = result?.pageInfo?.total;
            if (total == null)
            {
                return;
            }
            int totalPages = Math.Max(1, (int)Math.Ceiling((double)total / pageSize));
            cboPage.Items.Clear();
            for (int i = 1; i <= totalPages; i++)
            {
                cboPage.Items.Add(i.ToString());
            }
            cboPage.SelectedIndex = current - 1;
            if (cboPage.Items.Count > 0)
            {
                btnPrevPage.Enabled = true;
            }
            else
            {
                btnPrevPage.Enabled = false;
            }
            if (cboPage.SelectedIndex == totalPages - 1)
            {
                btnNextPage.Enabled = false;
            }
            else
            {
                btnNextPage.Enabled = true;
            }
        }
        private async void btnOpenLogin_Click(object? sender, EventArgs e)
        {
            // TODO: Mở LoginForm để đăng nhập lấy JWT token
            using (LoginForm logForm = new LoginForm())
            {
                if (logForm.ShowDialog() == DialogResult.OK)
                {
                    //Update UI 
                    UpdateAuthUI(true, logForm.username);
                    accessToken = logForm.AccessToken;
                    await LoadDishesAsync();
                }
            }
        }

        private async void btnOpenSignUp_Click(object? sender, EventArgs e)
        {
            // TODO: Mở SignUpForm để tạo tài khoản mới
            using (SignUpForm? sUF = new SignUpForm())
            {
                if (sUF.ShowDialog() == DialogResult.OK)
                {
                    using (LoginForm? lgF = new LoginForm(sUF?.userName, sUF?.password))
                    {
                        if (lgF.ShowDialog() == DialogResult.OK)
                        {
                            //Update Login Status
                            UpdateAuthUI(true, lgF.username);
                            accessToken = lgF.AccessToken;
                            await LoadDishesAsync();
                        }
                    }
                }
            }


        }

        private void btnViewProfile_Click(object? sender, EventArgs e)
        {
            // TODO: Mở UserProfileForm (Bài 6) hiển thị thông tin từ GET /api/v1/user/me
            using (UserProfileForm userProfileForm = new UserProfileForm(accessToken))
            {
                if (userProfileForm.ShowDialog() == DialogResult.OK)
                {

                }
            }
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            // TODO: Xóa JWT token hiện tại và cập nhật giao diện về trạng thái chưa đăng nhập
        }

        private async void tabDishes_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // TODO: Tải dữ liệu tương ứng khi chuyển giữa tab Tất cả cộng đồng và Tôi đóng góp
            if (string.IsNullOrWhiteSpace(accessToken))
            {
                return;
            }
            cboPage.SelectedIndex = 0;
            cboPageSize.SelectedIndex = 0;
            await LoadDishesAsync();
        }

        private async void btnPrevPage_Click(object? sender, EventArgs e)
        {
            // TODO: Giảm trang hiện tại trong cboPage và gọi lại API danh sách món ăn
            cboPage.SelectedIndex--;
            await LoadDishesAsync();
        }

        private async void btnNextPage_Click(object? sender, EventArgs e)
        {
            // TODO: Tăng trang hiện tại trong cboPage và gọi lại API danh sách món ăn
            cboPage.SelectedIndex++;
            await LoadDishesAsync();
        }

        private void cboPage_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // TODO: Tải lại danh sách món ăn theo trang được chọn
        }

        private void cboPageSize_SelectedIndexChanged(object? sender, EventArgs e)
        {
            // TODO: Tải lại danh sách món ăn theo số lượng mỗi trang (Page Size)
        }
        private void UpdateAuthUI(bool isLoggedIn, string username = "")
        {
            if (isLoggedIn)
            {
                // 1. Đổi badge sang tông xanh lá pastel (Success)
                lblAuthStatus.Text = string.IsNullOrWhiteSpace(username)
                    ? "● Đã đăng nhập"
                    : $"● Đã đăng nhập: {username}";
                lblAuthStatus.BackColor = Color.FromArgb(237, 249, 233);
                lblAuthStatus.ForeColor = Color.FromArgb(43, 138, 62);
                btnOpenSignUp.Visible = false;
                //btnAddMonAn.Enabled = true;
            }
            else
            {
                // 1. Trả badge về tông hồng/đỏ ban đầu
                lblAuthStatus.Text = "● Chưa đăng nhập";
                lblAuthStatus.BackColor = Color.FromArgb(255, 241, 240);
                lblAuthStatus.ForeColor = Color.FromArgb(207, 19, 34);

                // 2. Khôi phục nút Đăng nhập màu xanh dương
                btnOpenLogin.Text = "Đăng nhập";
                btnOpenLogin.BackColor = Color.FromArgb(59, 91, 253);
                btnOpenLogin.ForeColor = Color.White;

                // 3. Hiện lại nút Đăng ký và khóa các chức năng cần token
                btnOpenSignUp.Visible = true;
                //btnAddMonAn.Enabled = false;
            }
        }

        private async void cboPage_SelectionChangeCommitted(object sender, EventArgs e)
        {
            await LoadDishesAsync();
        }
    }
}
