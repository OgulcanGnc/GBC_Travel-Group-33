using Microsoft.AspNetCore.Mvc;

namespace GBC_Travel.Helpers;

public static class ControllerExtensions
{
    /// <summary>
    /// Returns the page the user came from (e.g. the search results) so the details page can link back to it.
    /// Only same-site referrers are used; otherwise the fallback URL is returned.
    /// </summary>
    public static string GetBackUrl(this Controller controller, string fallback)
    {
        var referer = controller.Request.Headers.Referer.ToString();
        if (Uri.TryCreate(referer, UriKind.Absolute, out var uri)
            && string.Equals(uri.Host, controller.Request.Host.Host, StringComparison.OrdinalIgnoreCase)
            && !uri.AbsolutePath.Contains("/Details", StringComparison.OrdinalIgnoreCase))
        {
            return uri.PathAndQuery;
        }
        return fallback;
    }
}
