namespace AzureFoundryExperiments.Web.Options;

internal class AiOptions
{
    public const string Position = "AiOptions";

    public string Endpoint { get; init; } = "";
    public string DeploymentName { get; init; } = "";
    public string ApiKey { get; init; } = "";
}