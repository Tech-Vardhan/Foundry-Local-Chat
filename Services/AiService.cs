using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Runtime.CompilerServices;

namespace FoundryLocalChat.Services;

public class AiService
{
    // A single HttpClient instance used for all requests
    private static readonly HttpClient _httpClient = new();
    
    // Maintain conversation history
    private readonly List<object> _messages = new();

    public AiService()
    {
    }

    public async IAsyncEnumerable<string> AskStreamAsync(string prompt, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        // 1. Add the user's new message to the history
        _messages.Add(new { role = "user", content = prompt });

        // 2. Build the exact JSON payload from your curl command
        var requestBody = new
        {
            model = "qwen2.5-0.5b",
            messages = _messages,
            stream = false
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        // 3. Send the HTTP POST request to the local server
        var response = await _httpClient.PostAsync("http://127.0.0.1:64101/v1/chat/completions", content, cancellationToken);
        response.EnsureSuccessStatusCode();

        // 4. Read and parse the JSON response
        var responseString = await response.Content.ReadAsStringAsync(cancellationToken);
        
        using var doc = JsonDocument.Parse(responseString);
        var answer = doc.RootElement
                        .GetProperty("choices")[0]
                        .GetProperty("message")
                        .GetProperty("content")
                        .GetString();

        // 5. Add the assistant's reply to the history and return it to the UI
        if (answer != null)
        {
            _messages.Add(new { role = "assistant", content = answer });
            yield return answer;
        }
    }
}
