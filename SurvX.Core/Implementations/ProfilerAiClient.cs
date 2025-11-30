using Microsoft.Extensions.Configuration;
using SurvX.Core.Interfaces;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace SurvX.Core.Implementations
{
    public class ProfilerAiClient : IProfilerAiClient
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _config;

        public ProfilerAiClient(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _config = config;
        }

        public async Task<string> GenerateUserProfileJsonAsync(string prompt)
        {
            var apiKey = _config["AI:ApiKey"];
            var apiUrl = _config["AI:ApiUrl"];
            var model = _config["AI:Model"] ?? "gpt-4o-mini";

            if (string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(apiUrl))
            {
                throw new InvalidOperationException("AI configuration (AI:ApiKey / AI:ApiUrl) is missing.");
            }

            var payload = new
            {
                model = model,
                temperature = 0.2,
                response_format = new { type = "json_object" },
                messages = new[]
                {
                    new
                    {
                        role = "user",
                        content = prompt
                    }
                }
            };

            var jsonBody = JsonSerializer.Serialize(payload);

            using var request = new HttpRequestMessage(HttpMethod.Post, apiUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
            request.Content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            using var response = await _httpClient.SendAsync(request);

            var responseText = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                throw new InvalidOperationException(
                    $"Profiler AI call failed: {(int)response.StatusCode} {response.ReasonPhrase} - {responseText}");
            }

            using var doc = JsonDocument.Parse(responseText);
            var root = doc.RootElement;

            var content = root
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            if (string.IsNullOrWhiteSpace(content))
            {
                throw new InvalidOperationException("Profiler AI returned empty content.");
            }

            return content;
        }
    }
}
