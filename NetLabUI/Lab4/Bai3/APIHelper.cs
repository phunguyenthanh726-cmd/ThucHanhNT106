using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NetLabUI.Lab4.Bai3
{
    public static class APIHelper
    {
        public static Uri? CheckURL(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Vui lòng nhập URL!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            string url = input.Trim();

            if (!url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) &&
                !url.StartsWith("http://", StringComparison.OrdinalIgnoreCase))
            {
                url = "https://" + url;
            }

            bool isValid = Uri.TryCreate(url, UriKind.Absolute, out Uri? result)
                           && (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps)
                           && !string.IsNullOrWhiteSpace(result.Host);

            if (!isValid)
            {
                MessageBox.Show("URL không hợp lệ! Vui lòng kiểm tra lại.", "Lỗi URL", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return null;
            }

            return result;
        }
         
    }
}
