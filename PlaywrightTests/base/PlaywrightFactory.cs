using Microsoft.Playwright;
using System.Threading.Tasks;

namespace PlaywrightTests.Base
{
    public class PlaywrightFactory
    {
        private IPlaywright? _playwright;
        private IBrowser? _browser;
        private IBrowserContext? _context;
        private IPage? _page;

        public IPage Page => _page ?? throw new InvalidOperationException("Page is not initialized. Call InitializeAsync() first.");
        public IBrowserContext Context => _context ?? throw new InvalidOperationException("Browser context is not initialized. Call InitializeAsync() first.");
        public IBrowser Browser => _browser ?? throw new InvalidOperationException("Browser is not initialized. Call InitializeAsync() first.");

        public async Task InitializeAsync()
        {
            _playwright = await Playwright.CreateAsync();

            _browser = BaseConfig.BrowserName.ToLower() switch
            {
                "chromium" => await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
                {
                    Headless = BaseConfig.Headless,
                    Args = new[]
                    {
                        "--disable-blink-features=AutomationControlled"
                    }
                }),
                "firefox" => await _playwright.Firefox.LaunchAsync(new BrowserTypeLaunchOptions
                {
                    Headless = BaseConfig.Headless,
                    Args = new[]
                    {
                        "--disable-blink-features=AutomationControlled"
                    }
                }),
                "webkit" => await _playwright.Webkit.LaunchAsync(new BrowserTypeLaunchOptions
                {
                    Headless = BaseConfig.Headless,
                    Args = new[]
                    {
                        "--disable-blink-features=AutomationControlled"
                    }
                }),
                _ => throw new ArgumentException($"Unsupported browser: {BaseConfig.BrowserName}")
            };

            _context = await _browser.NewContextAsync(BaseConfig.GetContextOptions());
            _page = await _context.NewPageAsync();

            _page.SetDefaultTimeout(BaseConfig.DefaultTimeout);
            _page.SetDefaultNavigationTimeout(BaseConfig.NavigationTimeout);
        }

        public async Task DisposeAsync()
        {
            if (_context != null)
                await _context.CloseAsync();

            if (_browser != null)
                await _browser.CloseAsync();

            _playwright?.Dispose();
        }
    }
}