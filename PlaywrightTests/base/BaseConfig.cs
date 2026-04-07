using Microsoft.Playwright;
using System.IO;

namespace PlaywrightTests.Base
{
    public static class BaseConfig
    {
        // Environment
        public static string BaseUrl => "https://stg.tiendo.com.co";

        // Headless by default is false, but allows override using env var "HEADLESS"
        public static bool Headless
        {
            get
            {
                var envValue = Environment.GetEnvironmentVariable("HEADLESS");
                if (string.IsNullOrWhiteSpace(envValue))
                    return false;

                if (bool.TryParse(envValue, out var result))
                    return result;

                if (envValue.Trim() == "1" || envValue.Trim().Equals("yes", StringComparison.OrdinalIgnoreCase))
                    return true;

                if (envValue.Trim() == "0" || envValue.Trim().Equals("no", StringComparison.OrdinalIgnoreCase))
                    return false;

                return false;
            }
        }

        // Timeouts
        public static float DefaultTimeout => 30000;
        public static float NavigationTimeout => 45000;

        // Browser
        public static string BrowserName => "chromium";

        // Viewport
        public static int ViewportWidth => 1440;
        public static int ViewportHeight => 900;

        // Artifacts
        public static bool RecordVideo => true;
        public static bool UseTracing => true;
        public static bool TakeScreenshotOnFailure => true;

        private static string ProjectRoot =>
            Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));

        public static string ScreenshotsPath =>
            Path.Combine(ProjectRoot, "artifacts", "screenshots");

        public static string VideosPath =>
            Path.Combine(ProjectRoot, "artifacts", "videos");

        public static string TracesPath =>
            Path.Combine(ProjectRoot, "artifacts", "traces");


        public static BrowserNewContextOptions GetContextOptions()
        {
            return new BrowserNewContextOptions
            {
                BaseURL = BaseUrl,

                ViewportSize = new ViewportSize
                {
                    Width = ViewportWidth,
                    Height = ViewportHeight
                },

                IgnoreHTTPSErrors = true,

                UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 Chrome/120 Safari/537.36",

                Locale = "es-CO",
                TimezoneId = "America/Bogota",

                Permissions = new[] { "geolocation" },

                RecordVideoDir = RecordVideo ? VideosPath : null
            };
        }
    }
}