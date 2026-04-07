using NUnit.Framework;
using System.Threading.Tasks;
using PlaywrightTests.Base;
using PlaywrightTests.Pages;
using PlaywrightTests.Utils;
using static Microsoft.Playwright.Assertions;
using System.Reflection.Metadata;

namespace PlaywrightTests.tests
{
    /// <summary>
    /// Login Test Suite - Tests authentication workflows
    /// Following Page Object Model pattern for maintainability
    /// </summary>
    public class LoginTests : BaseTest
    {
        // Page objects - initialized in SetUp via base class
        private LoginPage _loginPage;
        private DashboardPage _dashboardPage;

        [SetUp]
        public new async Task SetUp()
        {
            // Call base SetUp to initialize browser
            await base.SetUp();
            // Initialize page objects with the browser page
            _loginPage = new LoginPage(Page);
            _dashboardPage = new DashboardPage(Page);

            var (username, password) = TestDataFactory.GetAdminCredentials();
            await _loginPage.NavigateAsync();
            await _loginPage.Login(username, password);
        }

        [Test]
        [Ignore("Temporaly")]
        public async Task AdminCanLoginSuccessfully()
        {
            await Expect(_dashboardPage.WelcomeMessage).ToBeVisibleAsync();
        }

        [Test]
        [Ignore("Temporaly")]
        public async Task RefreshingPageAfterLogin()
        {
            await Expect(_dashboardPage.WelcomeMessage).ToBeVisibleAsync();
            await _dashboardPage.ReloadDashboardPage();
            await Expect(_dashboardPage.WelcomeMessage).ToBeVisibleAsync();              
        }

        [Test]
        [Ignore("Temporaly")]
        public async Task UserCanLogoutSuccessfully()
        {
            await Expect(_dashboardPage.WelcomeMessage).ToBeVisibleAsync();
            await _dashboardPage.Logout.ClickAsync();
            await Expect(_loginPage.LoginHeader).ToBeVisibleAsync();
        }

        [Test]
        [Ignore("Temporaly")]
        public async Task BackButtonDoesNotRestoreSession()
        {
            await Expect(_dashboardPage.WelcomeMessage).ToBeVisibleAsync();
            await _dashboardPage.Logout.ClickAsync();
            await Expect(_loginPage.LoginHeader).ToBeVisibleAsync();
            await _loginPage.GoBackButton();
            await Expect(_loginPage.LoginHeader).ToBeVisibleAsync();
        }

        [Test]
        [Ignore("Temporaly")]
        public async Task ErrorMessageDisplayedForInvalidLogin()
        {
            var (username, password) = TestDataFactory.GetInvalidCredentials();
            await _loginPage.NavigateAsync();
            await _loginPage.Login(username, password);
            await Expect(_loginPage.ErrorMessage).ToBeVisibleAsync();
            await Expect(_loginPage.LoginHeader).ToBeVisibleAsync();

        }

        [Test]
        [Ignore("Temporaly")]
        public async Task GoTodashboardWithoutLogin()
        {
            await _loginPage.NavigateAsync();
            await _dashboardPage.GoToDashboardDirectly();
            await Expect(_loginPage.LoginHeader).ToBeVisibleAsync();
        }
    };
}