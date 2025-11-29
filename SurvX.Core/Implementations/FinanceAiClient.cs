using Microsoft.Extensions.Configuration;
using SurvX.Core.Interfaces;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text;

namespace SurvX.Core.Implementations;

public class FinanceAiClient : IFinanceAiClient
{
    private readonly HttpClient http;
    private readonly string apiKey;
    private readonly string apiUrl;
    private readonly string model;

    public FinanceAiClient(HttpClient http, IConfiguration config)
    {
        this.http = http;

        apiKey = config["AI:ApiKey"]
            ?? throw new Exception("Missing AI:ApiKey in configuration.");

        apiUrl = config["AI:ApiUrl"]
            ?? "https://api.openai.com/v1/chat/completions";

        model = config["AI:Model"]
            ?? "gpt-4o-mini";
    }

    public async Task<string> GenerateSavingsPlanJsonAsync(string prompt)
    {
        var requestBody = new
        {
            model = model,
            messages = new[]
             {
                new {
                    role = "system",
                    content = "You are SurvX, an AI assistant for extremely low-income users. Always respond in valid JSON only."
                },
                new {
                    role = "user",
                    content = prompt
                }
            },
            temperature = 0.4
        };

        var json = JsonSerializer.Serialize(requestBody);

        using var request = new HttpRequestMessage(HttpMethod.Post, apiUrl);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        request.Content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await http.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception($"AI API error: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}");
        }

        var responseJson = await response.Content.ReadAsStringAsync();

        using var doc = JsonDocument.Parse(responseJson);

        var content = doc.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString();

        if (string.IsNullOrWhiteSpace(content))
        {
            throw new Exception("AI returned empty content.");
        }

        return content;
    }
} 

