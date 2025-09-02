using System.Text.Json;
using OllamaBlazorClient.Models;

namespace OllamaBlazorClient.Services;

public class OllamaService
{
    private readonly HttpClient _httpClient;
    private readonly string _baseUrl;

    public OllamaService(HttpClient httpClient, IConfiguration configuration)
    {
        _httpClient = httpClient;
        _baseUrl = configuration.GetValue<string>("OllamaUrl") ?? "http://localhost:11434";
    }

    public async Task<List<ModelInfo>> GetModelsAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync($"{_baseUrl}/api/tags");
            response.EnsureSuccessStatusCode();
            
            var json = await response.Content.ReadAsStringAsync();
            var modelsResponse = JsonSerializer.Deserialize<ModelsResponse>(json, new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true 
            });
            
            return modelsResponse?.Models ?? new List<ModelInfo>();
        }
        catch
        {
            return new List<ModelInfo>();
        }
    }

    public async Task<string> ChatAsync(string model, List<ChatMessage> messages)
    {
        try
        {
            var request = new ChatRequest
            {
                Model = model,
                Messages = messages,
                Stream = false
            };

            var json = JsonSerializer.Serialize(request, new JsonSerializerOptions 
            { 
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase 
            });
            
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_baseUrl}/api/chat", content);
            response.EnsureSuccessStatusCode();
            
            var responseJson = await response.Content.ReadAsStringAsync();
            var chatResponse = JsonSerializer.Deserialize<ChatResponse>(responseJson, new JsonSerializerOptions 
            { 
                PropertyNameCaseInsensitive = true 
            });
            
            return chatResponse?.Message?.Content ?? "No response received";
        }
        catch (Exception ex)
        {
            return $"Error: {ex.Message}";
        }
    }

    public async Task<bool> PullModelAsync(string modelName, IProgress<PullResponse>? progress = null)
    {
        Action<PullResponse>? callback = progress == null ? null : response => progress.Report(response);
        return await PullModelAsync(modelName, callback);
    }

    public async Task<bool> PullModelAsync(string modelName, Action<PullResponse>? progressCallback = null)
    {
        try
        {
            var request = new PullRequest
            {
                Name = modelName,
                Stream = progressCallback != null
            };

            var json = JsonSerializer.Serialize(request, new JsonSerializerOptions 
            { 
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase 
            });
            
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            
            // Use CancellationToken for timeout instead of modifying HttpClient
            using var cts = new CancellationTokenSource(TimeSpan.FromMinutes(30));
            
            var response = await _httpClient.PostAsync($"{_baseUrl}/api/pull", content, cts.Token);
            
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Pull failed: {response.StatusCode} - {errorContent}");
                return false;
            }
            
            if (progressCallback != null)
            {
                using var stream = await response.Content.ReadAsStreamAsync();
                using var reader = new StreamReader(stream);
                
                string? line;
                while ((line = await reader.ReadLineAsync()) != null)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        try
                        {
                            var pullResponse = JsonSerializer.Deserialize<PullResponse>(line, new JsonSerializerOptions 
                            { 
                                PropertyNameCaseInsensitive = true 
                            });
                            
                            if (pullResponse != null)
                            {
                                progressCallback(pullResponse);
                                Console.WriteLine($"Progress: {pullResponse.Status} - {pullResponse.Completed}/{pullResponse.Total}");
                                
                                // Small delay to prevent overwhelming the UI
                                await Task.Delay(100);
                            }
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error parsing progress: {ex.Message}");
                        }
                    }
                }
            }
            else
            {
                // For non-streaming requests, just wait for completion
                var responseContent = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"Pull completed: {responseContent}");
            }
            
            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Pull error: {ex.Message}");
            return false;
        }
    }

    public async Task<bool> DeleteModelAsync(string modelName)
    {
        try
        {
            var request = new DeleteRequest
            {
                Name = modelName
            };

            var json = JsonSerializer.Serialize(request, new JsonSerializerOptions 
            { 
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase 
            });
            
            var content = new StringContent(json, System.Text.Encoding.UTF8, "application/json");
            var response = await _httpClient.SendAsync(new HttpRequestMessage(HttpMethod.Delete, $"{_baseUrl}/api/delete") 
            { 
                Content = content 
            });
            
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public List<PopularModel> GetPopularModels()
    {
        return new List<PopularModel>
        {
            new PopularModel { Name = "llama3.2", Description = "Meta's latest Llama model with improved performance", Tags = "3B, 1B parameters" },
            new PopularModel { Name = "llama3.1", Description = "Advanced conversational AI model from Meta", Tags = "8B, 70B, 405B parameters" },
            new PopularModel { Name = "gemma2", Description = "Google's open-source language model", Tags = "2B, 9B, 27B parameters" },
            new PopularModel { Name = "qwen2.5", Description = "Alibaba's multilingual language model", Tags = "0.5B, 1.5B, 3B, 7B parameters" },
            new PopularModel { Name = "phi3.5", Description = "Microsoft's compact and efficient model", Tags = "3.8B parameters" },
            new PopularModel { Name = "mistral", Description = "High-performance model from Mistral AI", Tags = "7B parameters" },
            new PopularModel { Name = "codellama", Description = "Code-specialized version of Llama", Tags = "7B, 13B, 34B parameters" },
            new PopularModel { Name = "deepseek-coder", Description = "Specialized coding assistant", Tags = "1.3B, 6.7B, 33B parameters" },
            new PopularModel { Name = "nomic-embed-text", Description = "Text embedding model", Tags = "137M parameters" },
            new PopularModel { Name = "llava", Description = "Large Language and Vision Assistant", Tags = "7B, 13B, 34B parameters" }
        };
    }
}