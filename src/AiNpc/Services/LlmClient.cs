using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AiNpc.Models;

namespace AiNpc.Services;

public class LlmClient
{
    private const string FallbackMessage = "(麻衣暂时没听清，请稍后再试)";
    
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _apiUrl;

    public LlmClient(string apiKey, string apiUrl = "https://api.deepseek.com/chat/completions")
    {
        _apiKey = apiKey;
        _apiUrl = apiUrl;
        _httpClient = new HttpClient
        {
             Timeout = TimeSpan.FromSeconds(30)
        };
    }

    public async Task<string> ChatAsync(IReadOnlyList<ChatMessage> messages)
    {
        var requestBody = new
        {
           model="deepseek-chat",
           messages,
           temperature = 0.7,
           max_tokens = 200
        };
        
        var json=JsonSerializer.Serialize(requestBody);
        using var content = new StringContent(json, Encoding.UTF8, "application/json");
        using var request = new HttpRequestMessage(HttpMethod.Post, _apiUrl);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        request.Content = content;
        
        var sw=Stopwatch.StartNew();

        try
        {
            using var response = await _httpClient.SendAsync(request);
            var responseBody = await response.Content.ReadAsStringAsync();

            if (!response.IsSuccessStatusCode)
            {
                Console.Error.WriteLine(
                    $"[LlmClient] HTTP {(int)response.StatusCode}，耗时 {sw.ElapsedMilliseconds} ms：{responseBody}");
                return FallbackMessage;
            }

            using var doc = JsonDocument.Parse(responseBody);
            var reply = doc.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString();

            Console.WriteLine($"[LlmClient] 成功，耗时 {sw.ElapsedMilliseconds} ms");
            return string.IsNullOrWhiteSpace(reply) ? FallbackMessage : reply.Trim();
        }
        catch (TaskCanceledException)
        {
            Console.Error.WriteLine($"[LlmClient] 超时，耗时 {sw.ElapsedMilliseconds} ms");
            return FallbackMessage;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[LlmClient] 调用失败，耗时 {sw.ElapsedMilliseconds} ms：{ex.Message}");
            return FallbackMessage;
        }
    }
}