using System.Net.Mime;
using AzureFoundryExperiments.Web.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace AzureFoundryExperiments.Web.Controllers;

[ApiController]
[Route("api/content")]
public class ContentController : ControllerBase
{
    private readonly IAiChatService _aiChatService;

    public ContentController(IAiChatService aiChatService)
    {
        _aiChatService = aiChatService;
    }

    [HttpGet("")]
    public async Task StreamResponse(
        [FromQuery] string? prompt,
        CancellationToken cancellationToken)
    {
        Response.Headers.Append(HeaderNames.ContentType,
            $"{MediaTypeNames.Text.Plain}; {Constants.Headers.CharsetUtf8}");
        Response.Headers.Append(HeaderNames.CacheControl, Constants.Headers.NoCache);
        Response.Headers.Append(HeaderNames.Connection, Constants.Headers.KeepAlive);

        string userPrompt = prompt ?? "Tell me a short story about AI";

        await foreach (string chunk in _aiChatService.StreamChatResponseAsync(userPrompt, cancellationToken))
        {
            await Response.WriteAsync(chunk, cancellationToken);
            await Response.Body.FlushAsync(cancellationToken);
        }
    }

    [HttpGet("complete")]
    public async Task<IActionResult> GetCompleteResponse(
        [FromQuery] string? prompt,
        CancellationToken cancellationToken)
    {
        string userPrompt = prompt ?? "Tell me a short story about AI";
        string response = await _aiChatService.GetChatResponseAsync(userPrompt, cancellationToken);

        return Ok(new { response });
    }
}