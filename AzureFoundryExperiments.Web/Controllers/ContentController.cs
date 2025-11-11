using System.Net.Mime;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace AzureFoundryExperiments.Web.Controllers;

[ApiController]
[Route("api/content")]
public class ContentController : ControllerBase
{
    [HttpGet("")]
    public async Task StreamResponse(CancellationToken cancellationToken)
    {
        Response.Headers.Append(HeaderNames.ContentType,
            $"{MediaTypeNames.Text.Plain}; {Constants.Headers.CharsetUtf8}");
        Response.Headers.Append(HeaderNames.CacheControl, Constants.Headers.NoCache);
        Response.Headers.Append(HeaderNames.Connection, Constants.Headers.KeepAlive);

        const string article = """
                               Lorem ipsum dolor sit amet, consectetur adipiscing elit.
                               Sed do eiusmod tempor incididunt ut labore et dolore magna aliqua.
                               Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat.
                               Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur.
                               Excepteur sint occaecat cupidatat non proident, sunt in culpa qui officia deserunt mollit anim id est laborum.
                               """;
        string[] words = article.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        foreach (string[] batch in words.Chunk(3))
        {
            await Response.WriteAsync(string.Join(" ", batch) + " ", cancellationToken);
            await Response.Body.FlushAsync(cancellationToken);
            await Task.Delay(100, cancellationToken);
        }
    }
}