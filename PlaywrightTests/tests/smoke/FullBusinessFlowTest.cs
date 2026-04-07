using NUnit.Framework;
using System.Threading.Tasks;
using PlaywrightTests.Base;
using PlaywrightTests.Pages;
using PlaywrightTests.Utils;
using static Microsoft.Playwright.Assertions;
using System.ComponentModel;
using System.Runtime.InteropServices.Marshalling;

namespace PlaywrightTests.tests
{

    public class FullBusinessFlowTest : BaseTest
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
        
        //Validación del flujo de negocio completo desde: 
        // login hasta cierre de caja, incluyendo: 
        // apertura de caja, creación de producto, venta y reducción de inventario.
        public async Task FullBusinessFlowWorksCorrectly()
        {
            await _dashboardPage.NavigateToCashierPage();
            var InitialAmount = "200000";
            await _cashierPage.OpenNewCashier(InitialAmount);
            await Expect(_cashierPage.CloseCashierButton).ToBeVisibleAsync();
            await _dashboardPage.NavigateToInventoryPage();
            var UniqueProductName = $@"Playwright {DateTime.Now.Ticks}";
            var UniqueProductSku = $@"Sku {DateTime.Now.Ticks}";
            await _inventoryPage.CreateNewProduct(
                UniqueProductName, 
                UniqueProductSku, 
                ActualStock: "10",
                StockMin: "5",
                Price: "12000"
            );
            Console.WriteLine(UniqueProductName);
            await _dashboardPage.NavigateToPosPage();
            await _posPage.AddProductToCart(UniqueProductName);
            var ReceivedAmount = "12000";
            await _posPage.SelectPaymentMethod("efectivo");
            await _posPage.CompleteSaleFromCart(ReceivedAmount);
            await Expect(_posPage.CompletedMessage).ToBeVisibleAsync();
            await _dashboardPage.NavigateToInventoryPage();
            await _inventoryPage.SearchForAProduct(Name: UniqueProductName);
            await Expect(_inventoryPage.GetNameRow(UniqueProductName)).ToBeVisibleAsync();
            var NewActualStock = "20";
            var NewPrice = "12000";
            await _inventoryPage.EditProduct(
                ActualStock: NewActualStock,
                Price: NewPrice
            );
            await _inventoryPage.SearchForAProduct(Name: UniqueProductName);
            await Expect(_inventoryPage.GetNameRow(UniqueProductName)).ToBeVisibleAsync();
            await Expect(_inventoryPage.GetActualStockRow(UniqueProductName)).ToHaveTextAsync(NewActualStock);
            await Expect(_inventoryPage.GetPriceRow(UniqueProductName)).ToHaveTextAsync("$12.000,00");
            await _inventoryPage.DeleteProduct();
            await _inventoryPage.SearchForAProduct(Name: UniqueProductName);
            await Expect(_inventoryPage.GetNameRow(UniqueProductName)).ToHaveCountAsync(0);
            await Expect(_inventoryPage.NoProductsFoundMessage).ToBeVisibleAsync();
            await _dashboardPage.NavigateToCashierPage();
            await _cashierPage.CloseCashier("212000");
            await Expect(_cashierPage.OpenNewCashierButton).ToBeVisibleAsync();
        }
    }
}