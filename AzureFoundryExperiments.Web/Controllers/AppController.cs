using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AzureFoundryExperiments.Web.Controllers;

[ApiController]
[Route("api")]
public class AppController : ControllerBase
{
    [HttpGet("")]
    [AllowAnonymous]
    public IActionResult GetAppInfo()
    {
        return Ok(new
        {
            App = "AzureFoundryExperiments",
            Version = "1.0.0"
        });
    }
}