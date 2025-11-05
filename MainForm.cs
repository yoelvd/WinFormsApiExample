using System;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace WinFormsApiExample
{
    public partial class MainForm : Form
    {
        private readonly HttpClient _httpClient = new HttpClient();

        public MainForm()
        {
            this.Text = "Ejemplo API REST en WinForms";
            this.Width = 600;
            this.Height = 400;

            var btnLoad = new Button { Text = "Cargar Posts", Left = 10, Top = 10, Width = 120 };
            var listBox = new ListBox { Left = 10, Top = 50, Width = 550, Height = 300 };

            btnLoad.Click += async (s, e) =>
            {
                btnLoad.Enabled = false;
                listBox.Items.Clear();

                try
                {
                    string url = "https://jsonplaceholder.typicode.com/posts";
                    var response = await _httpClient.GetStringAsync(url);

                    var posts = JsonConvert.DeserializeObject<Post[]>(response);

                    if (posts != null)
                    {
                        foreach (var post in posts)
                        {
                            listBox.Items.Add($"[{post.Id}] {post.Title}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
                finally
                {
                    btnLoad.Enabled = true;
                }
            };

            this.Controls.Add(btnLoad);
            this.Controls.Add(listBox);
        }
    }

    public class Post
    {
        public int UserId { get; set; }
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Body { get; set; }
    }
}