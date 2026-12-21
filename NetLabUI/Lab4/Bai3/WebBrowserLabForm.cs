using System;
using System.Windows.Forms;
using System.Net;
using System.Security.Policy;
using HtmlAgilityPack;
namespace NetLabUI.Lab4.Bai3
{
    public partial class WebBrowserLabForm : Form
    {
        private static readonly HttpClient client = new HttpClient();
        public WebBrowserLabForm()
        {
            InitializeComponent();
        }
        static WebBrowserLabForm()
        {
            client.Timeout = TimeSpan.FromSeconds(30);
            client.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0");
        }
        private void btnBack_Click(object? sender, EventArgs e)
        {
            // TODO: Gọi webView.CoreWebView2.GoBack() khi webView.CanGoBack == true
            if(webView.CanGoBack)
                webView.GoBack();
        }

        private void btnForward_Click(object? sender, EventArgs e)
        {
            // TODO: Gọi webView.CoreWebView2.GoForward() khi webView.CanGoForward == true
            if(webView.CanGoForward)
                webView.GoForward();
        }

        private void btnReload_Click(object? sender, EventArgs e)
        {
            // TODO: Gọi webView.CoreWebView2.Reload() để tải lại trang web hiện tại
            if(webView.CoreWebView2!= null)
                webView.Reload();
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            // TODO: Khởi tạo WebView2 (EnsureCoreWebView2Async), kiểm tra URL và điều hướng webView tới txtUrl
            Uri? url = APIHelper.CheckURL(txtUrl.Text.Trim());
            if (url == null) return;
            try
            {
                await webView.EnsureCoreWebView2Async();
                lblStatus.Text = "Đang tải , đợi xíu nha thằng ml";
                webView.CoreWebView2.Navigate(url.ToString());
            }
            catch(Exception ex)
            {
                MessageBox.Show("Chết mẹ lỗi rồi ní ơi\n" + ex.Message);
            }
            webView.SourceChanged += (s,arg) =>
                txtUrl.Text = webView.Source?.ToString() ?? "" ;
            webView.NavigationCompleted += (s, arg) =>
                lblStatus.Text = arg.IsSuccess ? "Xong rồi nha thằng ml" : "Chết mẹ rồi";
        }

        private async void btnViewSource_Click(object? sender, EventArgs e)
        {
            // TODO: Dùng HttpClient tải mã nguồn HTML của URL hiện tại và mở ViewSourceForm để hiển thị
            Uri? url = APIHelper.CheckURL(txtUrl.Text.Trim());
            ViewSourceForm viewSourceForm = new ViewSourceForm();
            if (url == null) return;
            try
            {
                string html = await DownloadHTML(url);
                viewSourceForm.rtbSource.Text = html;
                viewSourceForm.lblSourceUrl.Text = url?.ToString();
                viewSourceForm.ShowDialog();
            }
            catch(Exception ex)
            {
                MessageBox.Show("Chết mẹ , lỗi rồi ní\n" + ex.Message);
            }
        }

        private async  void btnDownloadHtml_Click(object? sender, EventArgs e)
        {
            // TODO: Dùng HttpClient tải nội dung HTML và lưu thành file .html
            Uri url = webView.Source;
            if(url==null || webView.CoreWebView2 == null) return;
            try
            {
                string content= await DownloadHTML(url);
                string savePath;
                string folderPath = txtSaveFolder.Text.Trim();
                if (string.IsNullOrEmpty(folderPath))
                {
                    SaveFileDialog sfd = new SaveFileDialog();
                    sfd.FileName = "index";
                    DialogResult result = sfd.ShowDialog();
                    if (result == DialogResult.OK)
                    {
                        savePath = sfd.FileName;
                    }
                    else
                        return;
                }
                else
                {
                    Directory.CreateDirectory(folderPath);
                    savePath =Path.Combine(folderPath, url.Host);
                }
                savePath += ".html";
                await File.WriteAllTextAsync(savePath, content);
                MessageBox.Show($"Save rồi đó thằng ml\nMở [{savePath}] lên mà coi");
            }
            catch(Exception ex)
            {
                MessageBox.Show("Chết mẹ rồi ní ơi\n" + ex.Message);
            }
        }

        private async void btnDownloadResources_Click(object? sender, EventArgs e)
        {
            // TODO: Dùng HttpClient + HtmlAgilityPack trích xuất và tải toàn bộ hình ảnh/tài nguyên về txtSaveFolder, cập nhật pbProgress
            Uri? baseUrl = APIHelper.CheckURL(txtUrl.Text.Trim());
            if(baseUrl == null) return;
            string folderPath = txtSaveFolder.Text.Trim();
            if(string.IsNullOrEmpty(folderPath))
            {
                FolderBrowserDialog fbd= new FolderBrowserDialog();
                DialogResult result = fbd.ShowDialog();
                if (result == DialogResult.OK)
                {
                    folderPath = fbd.SelectedPath;
                }
                else
                {
                    return;
                }
            }
            else
            {
                Directory.CreateDirectory(folderPath);
            }
            try
            {
                btnDownloadResources.Enabled = false;
                string html = await DownloadHTML(baseUrl);
                var doc = new HtmlAgilityPack.HtmlDocument();
                doc.LoadHtml(html);
                var nodes = doc.DocumentNode.SelectNodes("//img[@src]");
                if(nodes==null)
                {
                    MessageBox.Show("Đéo thấy rồi huhu");
                    return;
                }
                var imagesUri = new HashSet<Uri>();
                foreach(var node in nodes)
                {
                    string src = node.GetAttributeValue("src", "").Trim();
                    if( Uri.TryCreate(baseUrl,src,out Uri? imgPath))
                    {
                        imagesUri.Add(imgPath);
                    }
                }
                if (imagesUri.Count == 0)
                {
                    MessageBox.Show("Đéo thấy rồi huhu");
                }
                else
                {
                    pbProgress.Minimum = 0;
                    pbProgress.Maximum = imagesUri.Count;
                    int success = 0, failed = 0;
                    foreach(var imgUri in imagesUri)
                    {
                        try
                        {
                            var bytes = await client.GetByteArrayAsync(imgUri);
                            string rawPath = Path.GetFileName(imgUri.AbsolutePath);
                            string safePath = string.Concat(rawPath.Split(Path.GetInvalidFileNameChars()));
                            string savePath = Path.Combine(folderPath.ToString(), safePath);
                            await File.WriteAllBytesAsync(savePath, bytes);
                            success++;
                        }
                        catch(Exception ex)
                        {
                            failed++;
                        }
                        finally
                        {
                            pbProgress.Value++;
                            lblResourceStats.Text=$"Tài nguyên:{success}/{imagesUri.Count}";
                        }
                    }
                    MessageBox.Show($"Tải thành công:{success}\nTải đéo thành công:{failed}");
                    btnDownloadResources.Enabled = true;
                }

            }
            catch(Exception ex)
            {
                MessageBox.Show("Chết mẹ lỗi rồi ní\n" + ex.Message);
            }
            finally
            {
                btnDownloadResources.Enabled = true;
            }
        }

        private void btnBrowseFolder_Click(object? sender, EventArgs e)
        {
            // TODO: Mở FolderBrowserDialog để chọn thư mục lưu file HTML / tài nguyên
            using FolderBrowserDialog fbd = new FolderBrowserDialog();
            DialogResult result = fbd.ShowDialog();
            if(result == DialogResult.OK)
            {
                string path = fbd.SelectedPath;
                txtSaveFolder.Text = path;
            }
        }
        private async Task<string> DownloadHTML(Uri? url)
        {
            using HttpResponseMessage? response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"{response.StatusCode}:{response.ReasonPhrase}");
            }
            return await response.Content.ReadAsStringAsync();
        }
    }
}
