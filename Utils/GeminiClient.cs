using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Net.Http.Json;

namespace Carrex_dotNet_Project.Utils
{
    public sealed record StudentProfile(
        string Name,
        string[] Skills,
        string Interests
    );

    public sealed class GeminiAssessment
    {
        [JsonPropertyName("recommendedCareer")]
        public string RecommendedCareer { get; set; } = string.Empty;

        [JsonPropertyName("confidenceScore")]
        public double? ConfidenceScore { get; set; }

        [JsonPropertyName("suggestedRoadmap")]
        public List<string> SuggestedRoadmap { get; set; } = new();

        public string RawResponse { get; set; } = string.Empty;
    }

    public interface IGeminiAssessmentService
    {
        Task<GeminiAssessment> GenerateAsync(StudentProfile profile, CancellationToken ct = default);
    }

    public sealed class GeminiAssessmentService : IGeminiAssessmentService
    {
private const string Model = "gemini-2.5-flash";
        private readonly GeminiClient _client;

        public GeminiAssessmentService(IConfiguration configuration)
        {
            var apiKey = configuration["Gemini:ApiKey"] ?? Environment.GetEnvironmentVariable("GEMINI_API_KEY");
            if (string.IsNullOrWhiteSpace(apiKey))
                throw new InvalidOperationException("Gemini API key missing. Set 'Gemini:ApiKey' in appsettings.json.");
            
            _client = new GeminiClient(apiKey);
        }

        public async Task<GeminiAssessment> GenerateAsync(StudentProfile profile, CancellationToken ct = default)
        {
            var prompt = $@"
                The following is a student profile: {JsonSerializer.Serialize(profile)}.
                Provide a career assessment strictly in valid JSON format. 
                Use these keys: 'recommendedCareer', 'confidenceScore', 'suggestedRoadmap'.
                Do not include markdown backticks like ```json.";

            var result = await _client.GenerateContentAsync(Model, prompt, ct);
            var rawText = result.Text ?? "{}";

            // Clean AI formatting (removes ```json ... ```)
            if (rawText.Contains("```"))
            {
                rawText = rawText.Replace("```json", "").Replace("```", "").Trim();
            }

            try
            {
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var parsed = JsonSerializer.Deserialize<GeminiAssessment>(rawText, options);
                if (parsed is not null)
                {
                    parsed.RawResponse = rawText;
                    return parsed;
                }
            }
            catch (JsonException) { /* Fallback to empty object with raw text */ }

            return new GeminiAssessment { RawResponse = rawText };
        }
    }

    internal sealed class GeminiResponse
    {
        public string? Text { get; set; }
    }

    internal class GeminiClient
    {
        private readonly string _apiKey;
        private readonly HttpClient _httpClient;

        public GeminiClient(string apiKey)
        {
            _apiKey = apiKey;
            _httpClient = new HttpClient();
        }

        internal async Task<GeminiResponse> GenerateContentAsync(string model, string prompt, CancellationToken ct)
        {
var url = $"https://generativelanguage.googleapis.com/v1/models/{model}:generateContent?key={_apiKey}";
            var requestBody = new
            {
                contents = new[] { new { parts = new[] { new { text = prompt } } } }
            };

            var response = await _httpClient.PostAsJsonAsync(url, requestBody, ct);
            
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync(ct);
                throw new Exception($"API Error: {error}");
            }

            var jsonResponse = await response.Content.ReadFromJsonAsync<JsonElement>(cancellationToken: ct);
            
            // Extracting the text from the nested Google AI response structure
            var text = jsonResponse.GetProperty("candidates")[0]
                                   .GetProperty("content")
                                   .GetProperty("parts")[0]
                                   .GetProperty("text")
                                   .GetString();

            return new GeminiResponse { Text = text };
        }
    }

    [ApiController]
    [Route("api/[controller]")]
    public sealed class CareerAssessmentController : ControllerBase
    {
        private readonly IGeminiAssessmentService _service;
        public CareerAssessmentController(IGeminiAssessmentService service) => _service = service;

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] StudentProfile profile, CancellationToken ct)
        {
            var assessment = await _service.GenerateAsync(profile, ct);
            return Ok(assessment);
        }
    }
}