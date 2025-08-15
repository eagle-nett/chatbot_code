using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Options;
using QuanLy.Models;

namespace QuanLy.Services
{
    public class OpenAIService : IOpenAIService
    {
        private readonly OpenAIOptions _options;
        private readonly HttpClient _httpClient;

        public OpenAIService(IOptions<OpenAIOptions> options, IHttpClientFactory httpClientFactory)
        {
            _options = options.Value;
            _httpClient = httpClientFactory.CreateClient("OpenAI");
        }

        public async Task<string> AskAsync(string question, string context)
        {
            try
            {
                var requestBody = new
                {
                    model = _options.Model,
                    messages = new[]
                    {
                        new { role = "system", content = "Bạn là một trợ lý tìm tài liệu nội bộ." },
                        new { role = "user", content = $"Dựa trên dữ liệu sau:\n{context}\n\nHãy trả lời câu hỏi: {question}" }
                    }
                };

                var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync("/v1/chat/completions", content);
                var jsonResponse = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"❌ OpenAI API lỗi: {response.StatusCode}, {jsonResponse}");
                    return $"❌ OpenAI API lỗi: {response.StatusCode}";
                }

                using var doc = JsonDocument.Parse(jsonResponse);
                var answer = doc.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString();

                return answer ?? "🤖 Không tìm thấy câu trả lời.";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"⚠️ Lỗi gọi OpenAI: {ex.Message}");
                return $"❌ Đã xảy ra lỗi: {ex.Message}";
            }
        }
    }
}
