namespace AlphaAnalyticsWinForms
{
    internal static class AppConfig
    {
        private const string DefaultConnectionString =
            "Server=WIN-5CGQDE67GH1;Database=AlphaAnalytics;Trusted_Connection=True;TrustServerCertificate=True;";

        public static string ConnectionString =>
            string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("ALPHA_ANALYTICS_CONNSTR"))
                ? DefaultConnectionString
                : Environment.GetEnvironmentVariable("ALPHA_ANALYTICS_CONNSTR")!;
    }
}
