using Microsoft.Web.WebView2.Core;
using System;
using System.Text;
using System.Text.Json.Nodes;
using System.Windows.Forms;
using static System.Net.WebRequestMethods;
namespace NetLabUI.Lab4.Bai7
{
    public partial class SignUpForm : Form
    {
        private readonly HttpClient httpClient_ = new HttpClient();
        public string? userName;
        public string? password;
        public SignUpForm()
        {
            InitializeComponent();
        }

        private async void btnSubmit_Click(object? sender, EventArgs e)
        {
            // TODO: Thu thập thông tin đăng ký, đóng gói JSON và gửi POST /api/v1/user/signup bằng HttpClient
            //Collecting birthday field
            string url = "https://localhost:7140/api/v1/user/signup";
            DateTime dateTime = dtpBirthday.Value;
            string birthDay = dateTime.ToString("yyyy-MM-dd");

            //collecting sex field
            int sex; //1-> male and 0->female
            if (rbMale.Checked)
                sex = 0;
            else
                sex = 1;

            JsonObject data = new JsonObject
            {
              ["username"] =txtUsername.Text.Trim(),
              ["email"] = txtEmail.Text.Trim(),
              ["password"]= txtPassword.Text.Trim(),
              ["first_name"]= txtFirstName.Text.Trim(),
              ["last_name"]= txtLastName.Text.Trim(),
              ["sex"]= sex,
              ["birthday"]= birthDay,
              ["language"]= cboLanguage.Text.Trim(),
              ["phone"]= txtPhone.Text.Trim()
            };
            string jsonString = data.ToJsonString();
            StringContent content = new StringContent(jsonString, Encoding.UTF8,"application/json");
            HttpResponseMessage response = await httpClient_.PostAsync(url, content);
            string result = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                AntdUI.Message.error(this,"Đăng ký không thành công" + result);
                return;
            }
            AntdUI.Message.success(this, "Đăng ký thành công");
            await Task.Delay(TimeSpan.FromSeconds(0.5));
            userName =txtUsername.Text.Trim();
            password=txtPassword.Text.Trim();
            this.DialogResult= DialogResult.OK;
        }

        private void btnClear_Click(object? sender, EventArgs e)
        {
            // TODO: Xóa trắng các trường nhập liệu trên form đăng ký
        }
    }
}
