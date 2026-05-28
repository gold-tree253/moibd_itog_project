using Newtonsoft.Json.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp
{
    static class HttpApi
    {
        private static readonly HttpClient _httpClient = new HttpClient();
        public static async Task<dynamic> GetDataAsync(string url, string lang = "")
        {
            try
            {
                if (lang != "")
                {
                    url += "?lang=" + lang;
                }
                HttpResponseMessage response = await _httpClient.GetAsync(url);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();
                dynamic responseData = JObject.Parse(responseBody);
                return responseData;

            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message);
                return "not found";
            }
        }
        public static async Task<dynamic> PostDataAsync(string url, string text)
        {
            try
            {
                var body = new
                {
                    text = text
                };
                string json = JsonSerializer.Serialize(body);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                HttpResponseMessage response = await _httpClient.PostAsync(url, content);
                response.EnsureSuccessStatusCode();
                string responseBody = await response.Content.ReadAsStringAsync();
                dynamic responseData = JObject.Parse(responseBody);
                return responseData;

            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message);
                return "not found";
            }
        }
    }


    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        async private void btnLookupLang_Click(object sender, RoutedEventArgs e)
        {
            dynamic responseData = await GetLanguage(inputText.Text);
            try
            {
                textAnswerLang.Text = responseData.language;
            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message);
            }
        }

        async private Task<dynamic> GetLanguage(string text)
        {
            return await HttpApi.PostDataAsync("http://localhost:5004/predict", text);
        }
        async private Task<dynamic> GetStats(string lang = "")
        {
            return await HttpApi.GetDataAsync("http://localhost:5004/text", lang);
        }

        async private void btnLookupStats_Click(object sender, RoutedEventArgs e)
        {
            dynamic responseData = await GetStats(inputLanguage.Text);
            try
            {
                textStats.Text = "";
                textStats.Text += "Количество текстов- " + responseData.total_texts + "\n";
                textStats.Text += "Средняя длина текста- " + responseData.average_length + "\n";
                textStats.Text += "Статистика по языкам:\n";
                foreach (dynamic item in responseData.language_counts)
                {
                    textStats.Text += item + "\n";
                }
            }
            catch (Exception exc)
            {
                MessageBox.Show(exc.Message);
            }
        }
    }
}