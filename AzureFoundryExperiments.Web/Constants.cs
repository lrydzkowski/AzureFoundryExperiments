using Microsoft.Net.Http.Headers;

namespace AzureFoundryExperiments.Web;

internal static class Constants
{
    internal static class Headers
    {
        public static string CharsetUtf8 => "charset=utf-8";
        public static string NoCache => CacheControlHeaderValue.NoCacheString;
        public static string KeepAlive => "keep-alive";
    }
}