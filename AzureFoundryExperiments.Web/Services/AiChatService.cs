using System.ClientModel;
using System.Runtime.CompilerServices;
using Azure;
using Azure.AI.OpenAI;
using AzureFoundryExperiments.Web.Options;
using Microsoft.Extensions.Options;
using OpenAI.Chat;

namespace AzureFoundryExperiments.Web.Services;

public interface IAiChatService
{
    IAsyncEnumerable<string> StreamChatResponseAsync(string prompt, CancellationToken cancellationToken = default);
    Task<string> GetChatResponseAsync(string prompt, CancellationToken cancellationToken = default);
}

internal class AiChatService : IAiChatService
{
    private readonly AiOptions _aiOptions;

    public AiChatService(IOptions<AiOptions> aiOptions)
    {
        _aiOptions = aiOptions.Value;
    }

    public async IAsyncEnumerable<string> StreamChatResponseAsync(
        string prompt,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        ChatClient chatClient = BuildChatClient();
        List<ChatMessage> messages =
        [
            new SystemChatMessage("You are a helpful assistant."),
            new UserChatMessage(prompt)
        ];

        await foreach (StreamingChatCompletionUpdate update in
                       chatClient.CompleteChatStreamingAsync(messages, cancellationToken: cancellationToken))
        {
            foreach (ChatMessageContentPart contentPart in update.ContentUpdate)
            {
                if (!string.IsNullOrEmpty(contentPart.Text))
                {
                    yield return contentPart.Text;
                }
            }
        }
    }

    public async Task<string> GetChatResponseAsync(string prompt, CancellationToken cancellationToken = default)
    {
        ChatClient chatClient = BuildChatClient();
        List<ChatMessage> messages =
        [
            new SystemChatMessage("You are a helpful assistant."),
            new UserChatMessage(prompt)
        ];
        ClientResult<ChatCompletion>? response =
            await chatClient.CompleteChatAsync(messages, new ChatCompletionOptions(), cancellationToken);

        return response.Value.Content[0].Text;
    }

    private ChatClient BuildChatClient()
    {
        Uri endpoint = new(_aiOptions.Endpoint);
        string deploymentName = _aiOptions.DeploymentName;
        string apiKey = _aiOptions.ApiKey;

        AzureOpenAIClient azureClient = new(
            endpoint,
            new AzureKeyCredential(apiKey));
        ChatClient chatClient = azureClient.GetChatClient(deploymentName);
        return chatClient;
    }
}