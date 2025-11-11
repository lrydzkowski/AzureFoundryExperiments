using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;

namespace AzureFoundryExperiments.Web.Controllers;

[ApiController]
[Route("api/content")]
internal class ContentController : ControllerBase
{
    [HttpGet("")]
    public async Task StreamResponse(CancellationToken cancellationToken)
    {
        Response.Headers.Append("Content-Type", "text/plain; charset=utf-8");
        Response.Headers.Append("Cache-Control", "no-cache");
        Response.Headers.Append("Connection", "keep-alive");

        await foreach (string chunk in GenerateResponseChunksAsync(cancellationToken))
        {
            await Response.WriteAsync(chunk, cancellationToken);
            await Response.Body.FlushAsync(cancellationToken);
        }
    }

    private async IAsyncEnumerable<string> GenerateResponseChunksAsync(
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        string article = """
                         Lorem ipsum dolor sit amet, consectetur adipiscing elit. 
                         Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. 
                         Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. 
                         Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur. 
                         Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.
                         """;
        string[] tokens = Regex.Split(
                article,
                @"(\s)"
            )
            .Where(t => t.Length > 0)
            .ToArray();

        for (int i = 0; i < tokens.Length; i += 3)
        {
            List<string> batch = tokens.Skip(i).Take(3).ToList();
            yield return string.Join("", batch);
            await Task.Delay(100, cancellationToken);
        }
    }
}