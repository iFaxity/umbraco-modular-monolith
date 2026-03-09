using Microsoft.AspNetCore.Http;

namespace Guttew.Umbraco.Extensions;

/// <summary>
/// HttpRequest extensions.
/// </summary>
public static class HttpRequestExtensions
{
    /// <summary>
    /// Returns user IP address.
    /// </summary>
    /// <param name="requestBase"></param>
    /// <returns></returns>
    public static string? GetUserIp(this HttpRequest request)
    {
        if (request == null)
            return string.Empty;

        // First get HTTP_X_FORWARDED_FOR ip if client is behind a proxy
        var userIp = request.HttpContext.GetServerVariable("HTTP_X_FORWARDED_FOR");
        if (!string.IsNullOrEmpty(userIp))
            return userIp.Split(',', 2)[0];

        return request.HttpContext.GetServerVariable("REMOTE_ADDR");
    }
}
