using NUnit.Framework;
using System.Threading.Tasks;
using PlaywrightTests.Base;
using PlaywrightTests.Pages;
using PlaywrightTests.Utils;
using static Microsoft.Playwright.Assertions;

namespace PlaywrightTests.tests
{

    public class CashierTest : BaseTest
    {
        private LoginPage _loginPage;
        private DashboardPage _dashboardPage;
        private InventoryPage _inventoryPage;
        private CashierPage _cashierPage;

        [SetUp]
        public new async Task SetUp()
        {
            await base.SetUp();
            _loginPage = new LoginPage(Page);
            _dashboardPage = new DashboardPage(Page);
            _inventoryPage = new InventoryPage(Page);
            _cashierPage = new CashierPage(Page);

            var (username, password) = TestDataFactory.GetAdminCredentials();
            await _loginPage.NavigateAsync();
            await _loginPage.Login(username, password);
            await Expect(_dashboardPage.WelcomeMessage).ToBeVisibleAsync();
        }
    

        [Test]
        [Ignore("Temporaly")]
        public async Task AdminCanOpenCash()
        {
            await _dashboardPage.NavigateToCashierPage();
            await Expect(_cashierPage.CashierHeader).ToBeVisibleAsync();
            var InitialAmount = "200000";
            await _cashierPage.OpenNewCashier(InitialAmount);
            await Expect(_cashierPage.CloseCashierButton).ToBeVisibleAsync();
            await Expect(_cashierPage.InitialAmountHeading).ToContainTextAsync("$200.000,00");
        }

        [Test]
        [Ignore("Temporaly")]
        public async Task AdminCanCloseCash()
        {
            await _dashboardPage.NavigateToCashierPage();
            await Expect(_cashierPage.CashierHeader).ToBeVisibleAsync();
            var InitialAmount = "200000";
            await _cashierPage.OpenNewCashier(InitialAmount);
            await Expect(_cashierPage.InitialAmountHeading).ToContainTextAsync("$200.000,00");
            var CloseAmount = "200000";
            await _cashierPage.CloseCashier(CloseAmount);
            await Expect(_cashierPage.CashierHeader).ToBeVisibleAsync();
        }
    }
}