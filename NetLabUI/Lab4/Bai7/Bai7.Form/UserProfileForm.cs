using System;
using System.Windows.Forms;
using System.Net.Http.Headers;
using System.Text.Json.Nodes;
using System.Text.Json;
namespace NetLabUI.Lab4.Bai7
{
    public partial class UserProfileForm : Form
    {
        string? accessToken;
        private readonly HttpClient httpClient_ = new HttpClient();
        public UserProfileForm()
        {
            InitializeComponent();
        }
        public UserProfileForm(string? token) : this()
        {
            accessToken = token;
        }

        private async void btnLoadProfile_Click(object? sender, EventArgs e)
        {
            // TODO: Dùng HttpClient gửi GET /api/v1/user/me kèm header Authorization: Bearer <token>, hiển thị các trường và JSON gốc vào rtbRawJson
            string url = "https://localhost:7140/api/v1/user/me";
            if (string.IsNullOrEmpty(accessToken))
            {
                AntdUI.Message.error(this, "Không có token\nVui lòng đăng nhập để tiếp tục");
                return;
            }
            httpClient_.DefaultRequestHeaders.Authorization
                 = new AuthenticationHeaderValue("Bearer", accessToken);
            HttpResponseMessage response = await httpClient_.GetAsync(url);
            string rawJson = await response.Content.ReadAsStringAsync();
            if(!response.IsSuccessStatusCode)
            {
                AntdUI.Message.error(this, $"Yêu cầu thất bại: {rawJson}");
                return;
            }
            JsonNode? json = JsonNode.Parse(rawJson);
            lblUsernameValue.Text = json?["username"]?.GetValue<string>() ?? "Không rõ";
            lblFullNameValue.Text = json?["first_name"]?.GetValue<string>()
                + json?[" last_name"]?.GetValue<string>() ?? "Không rõ";
            lblEmailValue.Text = json?["email"]?.GetValue<string>() ?? "Không rõ";
            lblPhoneValue.Text = json?["phone"]?.GetValue<string>() ?? "Không rõ";
            lblBirthdayValue.Text = json?["birthday"]?.GetValue<string>() ?? "Không rõ";
            int sex = json?["sex"]?.GetValue<int>() ?? -1;
            if(sex== 0) 
            {
                lblSexValue.Text = "Nam";
            }
            else if (sex == 1)
            {
                lblSexValue.Text = "Nữ";
            }
            else
            {
                lblSexValue.Text = "Không rõ";
            }
            lblLanguageValue.Text = json?["language"]?.GetValue<string>() ?? "Không rõ";
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            rtbRawJson.Text = JsonSerializer.Serialize(json, options);
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            // TODO: Đóng cửa sổ thông tin người dùng
            this.Close();

        }
    }
}
