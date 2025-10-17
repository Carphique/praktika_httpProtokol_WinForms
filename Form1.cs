using System.Text;

namespace praktika_httpProtokol_WinForms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
                
        }

        private async void btnSend_Click(object sender, EventArgs e)
        {
            string url = txtUrl.Text.Trim();

            try
            {
                using (HttpClient client = new HttpClient())
                {
                    HttpResponseMessage response = await client.GetAsync(url);

                    string responseBody = await response.Content.ReadAsStringAsync();

                    txtResult.Text = $"Статус: {(int)response.StatusCode} {response.ReasonPhrase}\r\n\r\n{responseBody}";
                }
            }
            catch (HttpRequestException ex)
            {
                MessageBox.Show($"Помилка HTTP: {ex.Message}");
            }
            
        }
   
    }
}
