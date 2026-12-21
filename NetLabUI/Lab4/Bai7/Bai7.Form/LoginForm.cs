using System;
using System.Windows.Forms;
using System.Net;
using System.Text.Json.Nodes;
using System.Net.Http.Headers;
namespace NetLabUI.Lab4.Bai7
{
    public partial class LoginForm : Form
    {
        private readonly HttpClient httpClient_ = new HttpClient();
        public string? AccessToken { get; private set; } = "";
        public string? username;
        public string? password;
        public LoginForm()
        {
            InitializeComponent();
        }
        public LoginForm(string username="",string pass = ""):this()
        {
           txtUsername.Text = username.Trim();
            txtPassword.Text = pass.Trim();
        }

        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            // TODO: Dùng HttpClient gửi POST MultipartFormDataContent (username, password) tới txtApiUrl và hiển thị token_type + access_token (hoặc detail khi lỗi) vào rtbTokenResult
            string user_me_Api = "https://localhost:7140/api/v1/user/me";
            string ApiUrl = txtApiUrl.Text.Trim();
            Dictionary<string,string> data = new Dictionary<string, string>()
            {
                { "username",txtUsername.Text.Trim() },
                { "password", txtPassword.Text.Trim() }
            };
            using FormUrlEncodedContent content = new FormUrlEncodedContent(data);
            using HttpResponseMessage response =await httpClient_.PostAsync(ApiUrl, content);
            if (!response.IsSuccessStatusCode)
            {
                AntdUI.Message.error(this, "Đăng nhập thất bại");
                return;
            }
            AntdUI.Message.success(this, "Đăng nhập thành công");
            string resultRawJson = await response.Content.ReadAsStringAsync();
            JsonNode? json = JsonNode.Parse(resultRawJson);
            AccessToken = json?["access_token"]?.GetValue<string>();
            if (AccessToken == null)
            {
                AntdUI.Message.error(this, "Không nhận được token");
                return;
            }
            rtbTokenResult.Text= AccessToken;
            httpClient_.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer",AccessToken);
            HttpResponseMessage userResponse = await httpClient_.GetAsync(user_me_Api);
            if(!userResponse.IsSuccessStatusCode)
            {
                AntdUI.Message.error(this, "Yêu cầu thông tin thất bại");
            }
            string userInfo = await userResponse.Content.ReadAsStringAsync();
            JsonNode? userJson = JsonNode.Parse(userInfo);
            string? userName = userJson?["username"]?.GetValue<string>();
            AntdUI.Notification.success(this, "Thông báo", $"Xin chào {userName}", AntdUI.TAlignFrom.BR);
            username = userJson?["username"]?.GetValue<string>();
            password = userJson?["password"]?.GetValue<string>();
            await Task.Delay(TimeSpan.FromSeconds(0.5));
            this.DialogResult = DialogResult.OK;
        }

        private void lnkSignUp_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
        {
            // TODO: Mở SignUpForm để đăng ký tài khoản mới
            using(SignUpForm sUF = new SignUpForm())
            {
                if(sUF.ShowDialog() == DialogResult.OK)
                {
                    txtUsername.Text = sUF.userName;
                    txtPassword.Text = sUF.password;
                }
            }
        }
    }
}
