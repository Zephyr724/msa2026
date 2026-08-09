namespace Kiwimpact.Api.Security;

internal static class FrontendAccountLinkBuilder
{
    public static bool HasValidProductionBaseUrl(string? value)
    {
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri) ||
            !string.Equals(uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase) ||
            string.IsNullOrWhiteSpace(uri.Host) ||
            !string.IsNullOrEmpty(uri.UserInfo) ||
            !string.IsNullOrEmpty(uri.Query) ||
            !string.IsNullOrEmpty(uri.Fragment) ||
            uri.AbsolutePath != "/")
        {
            return false;
        }

        if (uri.IsLoopback ||
            string.Equals(uri.Host, "localhost", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return !uri.Host.EndsWith(".local", StringComparison.OrdinalIgnoreCase) &&
               !uri.Host.EndsWith(".test", StringComparison.OrdinalIgnoreCase) &&
               !uri.Host.EndsWith(".invalid", StringComparison.OrdinalIgnoreCase) &&
               !uri.Host.EndsWith(".example", StringComparison.OrdinalIgnoreCase);
    }

    public static string Build(
        string root,
        string path,
        params (string Key, string Value)[] query)
    {
        var queryString = string.Join(
            "&",
            query.Select(item =>
                $"{Uri.EscapeDataString(item.Key)}={Uri.EscapeDataString(item.Value)}"));
        var baseUrl = $"{root.TrimEnd('/')}{path}";
        return queryString.Length == 0 ? baseUrl : $"{baseUrl}?{queryString}";
    }
}
