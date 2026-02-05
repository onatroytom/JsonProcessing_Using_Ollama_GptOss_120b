using System.Text;
using System.Text.Json;
using System.Net.Http.Headers;

namespace JSONProcess.Services
{
    public class AiService
    {
        private readonly HttpClient _httpClient;
        private const string ApiKey = ""; // Replace with your actual key : https://ollama.com/settings/keys
        private const string BaseUrl = "https://ollama.com/v1/chat/completions";

        public AiService()
        {
            _httpClient = new HttpClient();
            // AI reasoning can take time; set a long timeout
            _httpClient.Timeout = TimeSpan.FromMinutes(5);

            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", ApiKey);
        }
        public async Task<string> GetAiAnswer_GptOss_120b(string jsonContent, string question)
        {
            string systemPrompt = "You are a data analyst. Use the following JSON to answer the user's question accurately. If the information isn't in the JSON, say you don't know.";
            string fullPrompt = $"JSON Data: {jsonContent}\n\nUser Question: {question}";

            // The payload structure for cloud-based OpenAI-compatible APIs
            var payload = new
            {
                model = "gpt-oss:120b-cloud",
                messages = new[] {
                    new { role = "system", content = systemPrompt },
                    new { role = "user", content = fullPrompt }
                },
                temperature = 0.1, // Lower temperature for data analysis accuracy
                stream = false
            };

            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync(BaseUrl, content);

                if (!response.IsSuccessStatusCode)
                {
                    var errorDetail = await response.Content.ReadAsStringAsync();
                    return $"Cloud API Error ({response.StatusCode}): {errorDetail}";
                }

                string responseBody = await response.Content.ReadAsStringAsync();

                // Parsing logic: Cloud APIs usually nest content under choices[0].message.content
                using var jsonDoc = JsonDocument.Parse(responseBody);
                var root = jsonDoc.RootElement;

                return root.GetProperty("choices")[0]
                           .GetProperty("message")
                           .GetProperty("content")
                           .GetString() ?? "No response content received.";
            }
            catch (Exception ex)
            {
                return $"Cloud Connection Error: {ex.Message}";
            }
        }

        public async Task<string> GetGeneralAiAnswer(string question)
        {
            // Simplified prompt for general knowledge
            var payload = new
            {
                model = "gpt-oss:120b-cloud",
                messages = new[] {
                    new { role = "system", content = "You are a helpful and knowledgeable AI assistant." },
                    new { role = "user", content = question }
                },
                temperature = 0.7, // Increased for more natural, creative conversation
                stream = false
            };

            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync(BaseUrl, content);
                if (!response.IsSuccessStatusCode) return $"Error: {response.StatusCode}";

                string responseBody = await response.Content.ReadAsStringAsync();
                using var jsonDoc = JsonDocument.Parse(responseBody);
                return jsonDoc.RootElement.GetProperty("choices")[0].GetProperty("message").GetProperty("content").GetString();
            }
            catch (Exception ex)
            {
                return $"Connection Error: {ex.Message}";
            }
        }
    }
}