#:property OutputType=Library

public static class BannerHelper
{
    public static string GetHeader(string appName) => $"=== {appName.ToUpperInvariant()} ===";
}
