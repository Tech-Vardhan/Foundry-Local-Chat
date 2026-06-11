using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FoundryLocalChat.Services;
using System.Threading.Tasks;
using System;

namespace FoundryLocalChat.ViewModels;

public partial class MainPageViewModel : ObservableObject
{
    private readonly AiService _aiService = new();

    [ObservableProperty]
    public partial string Prompt { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Response { get; set; } = string.Empty;

    [RelayCommand]
    private async Task AskAsync()
    {
        if (string.IsNullOrWhiteSpace(Prompt)) return;
        
        var currentPrompt = Prompt;
        Prompt = string.Empty;
        
        if (!string.IsNullOrEmpty(Response))
        {
            Response += "\n\n";
        }
        Response += $"You: {currentPrompt}\nAI: ";  

        try
        {
            await foreach (var chunk in _aiService.AskStreamAsync(currentPrompt))
            {
                Response += chunk;
            }
        }
        catch (Exception ex)
        {
            Response += $"\n[Error: {ex.Message}]\n";
        }
    }
}
