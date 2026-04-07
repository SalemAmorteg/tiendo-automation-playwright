using NUnit.Framework;
using System.Threading.Tasks;
using PlaywrightTests.Base;
using PlaywrightTests.Pages;
using PlaywrightTests.Utils;
using static Microsoft.Playwright.Assertions;

namespace PlaywrightTests.tests
{

    public class PosTest : BaseTest
    {
        private LoginPage _loginPage;
        private DashboardPage _dashboardPage;
        private InventoryPage _inventoryPage;
        private CashierPage _cashierPage;
        private PosPage _posPage;

        [SetUp]
        public new async Task SetUp()
        {
            await base.SetUp();
            _loginPage = new LoginPage(Page);
            _dashboardPage = new DashboardPage(Page);
            _inventoryPage = new InventoryPage(Page);
            _cashierPage = new CashierPage(Page);
            _posPage = new PosPage(Page);

            var (username, password) = TestDataFactory.GetAdminCredentials();
            await _loginPage.NavigateAsync();
            await _loginPage.Login(username, password);
            await Expect(_dashboardPage.WelcomeMessage).ToBeVisibleAsync();
        }

        [Test]
        [Ignore("Temporaly")]
        public async Task SystemBlockSalesWithoutAnOpenedCashier()
        {
            await _dashboardPage.NavigateToPosPage();
            var TestProductForSale = "Playwright 639101384118287426";
            await _posPage.AddProductToCart(TestProductForSale);
            var ReceivedAmount = "20000";
            await _posPage.CompleteSaleFromCart(ReceivedAmount);
            await Expect(_posPage.BlockSaleMessage).ToBeVisibleAsync();
        }

        [Test]
        [Ignore("Temporaly")]
        public async Task SaleProduct()
        {
            await _dashboardPage.NavigateToCashierPage();
            var InitialAmount = "200000";
            await _cashierPage.OpenNewCashier(InitialAmount);
            await _dashboardPage.NavigateToPosPage();
            var TestProductForSale = "Playwright 639101384118287426";
            await _posPage.AddProductToCart(TestProductForSale);
            var ReceivedAmount = "20000";
            await _posPage.CompleteSaleFromCart(ReceivedAmount);
            await Expect(_posPage.CompletedMessage).ToBeVisibleAsync();
            await Expect(_posPage.CartEmpty).ToBeVisibleAsync();
        }

        [Test]
        [Ignore("Temporaly")]
        public async Task SaleMultipleProducts()
        {
            await _dashboardPage.NavigateToCashierPage();
            var InitialAmount = "200000";
            await _cashierPage.OpenNewCashier(InitialAmount);
            await _dashboardPage.NavigateToPosPage();
            var TestProductForSale = "Playwright 639101384118287426";
            await _posPage.AddProductToCart(TestProductForSale);
            await _posPage.AddProductToCart(TestProductForSale);
            var ReceivedAmount = "40000";
            await _posPage.CompleteSaleFromCart(ReceivedAmount);
            await Expect(_posPage.CompletedMessage).ToBeVisibleAsync();
            await Expect(_posPage.CartEmpty).ToBeVisibleAsync();
        }

        [Test]
        [Ignore("Temporaly")]
        public async Task UserCanSelectNequiPaymentMethod()
        {            
            await _dashboardPage.NavigateToPosPage();
            var TestProductForSale = "Playwright 639101384118287426";
            await _posPage.AddProductToCart(TestProductForSale);
            await _posPage.SelectPaymentMethod("nequi");
            var ReceivedAmount = "20000";
            await _posPage.CompleteSaleFromCart(ReceivedAmount);
            await Expect(_posPage.CompletedMessage).ToBeVisibleAsync();
            await Expect(_posPage.CartEmpty).ToBeVisibleAsync();
        }

        [Test]
        [Ignore("Temporaly")]
        public async Task UserCanSelectEfectivoPaymentMethod()
        {            
            await _dashboardPage.NavigateToPosPage();
            var TestProductForSale = "Playwright 639101384118287426";
            await _posPage.AddProductToCart(TestProductForSale);
            await _posPage.SelectPaymentMethod("efectivo");
            var ReceivedAmount = "20000";
            await _posPage.CompleteSaleFromCart(ReceivedAmount);
            await Expect(_posPage.CompletedMessage).ToBeVisibleAsync();
            await Expect(_posPage.CartEmpty).ToBeVisibleAsync();
        }

        [Test]
        [Ignore("Temporaly")]
        public async Task UserCanSelectDaviplataPaymentMethod()
        {            
            await _dashboardPage.NavigateToPosPage();
            var TestProductForSale = "Playwright 639101384118287426";
            await _posPage.AddProductToCart(TestProductForSale);
            await _posPage.SelectPaymentMethod("daviplata");
            var ReceivedAmount = "20000";
            await _posPage.CompleteSaleFromCart(ReceivedAmount);
            await Expect(_posPage.CompletedMessage).ToBeVisibleAsync();
            await Expect(_posPage.CartEmpty).ToBeVisibleAsync();
        }

        [Test]
        [Ignore("Temporaly")]
        public async Task UserCanSelectTarjetaPaymentMethod()
        {            
            await _dashboardPage.NavigateToPosPage();
            var TestProductForSale = "Playwright 639101384118287426";
            await _posPage.AddProductToCart(TestProductForSale);
            await _posPage.SelectPaymentMethod("tarjeta");
            var ReceivedAmount = "20000";
            await _posPage.CompleteSaleFromCart(ReceivedAmount);
            await Expect(_posPage.CompletedMessage).ToBeVisibleAsync();
            await Expect(_posPage.CartEmpty).ToBeVisibleAsync();
        }
        
    }
}