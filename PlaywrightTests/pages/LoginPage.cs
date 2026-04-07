using Microsoft.Playwright; // Import Playwright interfaces
using System.Threading.Tasks; // Enable async methods

namespace PlaywrightTests.Pages // Organize pages in a namespace
{
    public class LoginPage
    {
        private readonly IPage _page; 
        // Store Playwright page instance to interact with the browser

        // Constructor receives the Playwright page
        public LoginPage(IPage page)
        {
            _page = page;
        }

        // ========================
        // Locators
        // ========================

        //LoginPage Header "Tiendo POS" To verify Login page is loaded
        public ILocator LoginHeader => _page.GetByRole(AriaRole.Heading, new() { Name = "Tiendo POS" });

        // Username input field locator - Using AriaRole for better accessibility
        private ILocator UsernameInput => _page.GetByRole(AriaRole.Textbox, new() { Name = "Usuario" });

        // Password input field locator - Using AriaRole for better accessibility
        private ILocator PasswordInput => _page.GetByRole(AriaRole.Textbox, new() { Name = "Contraseña" });

        // Login button locator - Using AriaRole for better accessibility
        private ILocator LoginButton => _page.GetByRole(AriaRole.Button, new() { Name = "Iniciar Sesión" });

        // Optional: error message locator
        public ILocator ErrorMessage => _page.Locator("#login-error");

        // ========================
        // Actions
        // ========================

        // Navigate to login page
        public async Task NavigateAsync()
        {
            // Navigate to Tiendo login page
            await _page.GotoAsync("https://stg.tiendo.com.co/", new()
            {
                WaitUntil = WaitUntilState.NetworkIdle // Wait for network to be idle before proceeding
            });
        }

        public async Task GoBackButton()
        {
            await _page.GoBackAsync();
        }

        // Fill username field
        public async Task EnterUsername(string username)
        {
            await UsernameInput.FillAsync(username);
        }

        // Fill password field
        public async Task EnterPassword(string password)
        {
            await PasswordInput.FillAsync(password);
        }

        // Click login button
        public async Task ClickLogin()
        {
            await LoginButton.ClickAsync();
        }

        // Perform complete login action
        public async Task Login(string username, string password)
        {
            // Fill credentials
            await EnterUsername(username);

            await EnterPassword(password);

            // Click login button
            await ClickLogin();
        }

        // ========================
        // Validations
        // ========================

        // Check if login failed
        public async Task<bool> IsErrorVisible()
        {
            return await ErrorMessage.IsVisibleAsync();
        }
    }
}