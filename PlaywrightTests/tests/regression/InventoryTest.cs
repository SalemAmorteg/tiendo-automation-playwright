using NUnit.Framework;
using System.Threading.Tasks;
using PlaywrightTests.Base;
using PlaywrightTests.Pages;
using PlaywrightTests.Utils;
using static Microsoft.Playwright.Assertions;

namespace PlaywrightTests.tests
{

    public class InventoryTest : BaseTest
    {
        private LoginPage _loginPage;
        private DashboardPage _dashboardPage;
        private InventoryPage _inventoryPage;

        [SetUp]
        public new async Task SetUp()
        {
            await base.SetUp();
            _loginPage = new LoginPage(Page);
            _dashboardPage = new DashboardPage(Page);
            _inventoryPage = new InventoryPage(Page);

            var (username, password) = TestDataFactory.GetAdminCredentials();
            await _loginPage.NavigateAsync();
            await _loginPage.Login(username, password);
            await Expect(_dashboardPage.WelcomeMessage).ToBeVisibleAsync();
        }

        [Test]
        [Ignore("Temporaly")]
        public async Task AdminCanCreateNewProduct()
        {
            await _dashboardPage.NavigateToInventoryPage();
            await Expect(_inventoryPage.InventoryHeader).ToBeVisibleAsync();
            var UniqueProductName = $@"Playwright {DateTime.Now.Ticks}";
            var UniqueProductSku = $@"Sku {DateTime.Now.Ticks}";
            await _inventoryPage.CreateNewProduct(
                Name: UniqueProductName,
                Sku: UniqueProductSku,
                ActualStock: "10",
                StockMin: "5",
                Price: "12000"
            );
            await _inventoryPage.SearchForAProduct(Name: UniqueProductName);
            await Expect(_inventoryPage.GetNameRow(UniqueProductName)).ToBeVisibleAsync();
        }

        [Test]
        [Ignore("Temporaly")]
        public async Task AdminCanDeleteProduct()
        {
            await _dashboardPage.NavigateToInventoryPage();
            await Expect(_inventoryPage.InventoryHeader).ToBeVisibleAsync();
            var UniqueProductName = $@"Playwright {DateTime.Now.Ticks}";
            var UniqueProductSku = $@"Sku {DateTime.Now.Ticks}";
            await _inventoryPage.CreateNewProduct(
                Name: UniqueProductName,
                Sku: UniqueProductSku,
                ActualStock: "10",
                StockMin: "5",
                Price: "12000"
            );
            Console.Write(UniqueProductName);
            await _inventoryPage.SearchForAProduct(Name: UniqueProductName);
            await Expect(_inventoryPage.GetNameRow(UniqueProductName)).ToBeVisibleAsync();
            await _inventoryPage.DeleteProduct();
            await _inventoryPage.SearchForAProduct(Name: UniqueProductName);
            await Expect(_inventoryPage.GetNameRow(UniqueProductName)).ToHaveCountAsync(0);
            await Expect(_inventoryPage.NoProductsFoundMessage).ToBeVisibleAsync();

            
        }
        [Test]
        [Ignore("Temporaly")]
        public async Task AdminCanEditProduct()
        {
            await _dashboardPage.NavigateToInventoryPage();
            await Expect(_inventoryPage.InventoryHeader).ToBeVisibleAsync();
            var UniqueProductName = $@"Playwright {DateTime.Now.Ticks}";
            var UniqueProductSku = $@"Sku {DateTime.Now.Ticks}";
            await _inventoryPage.CreateNewProduct(
                Name: UniqueProductName,
                Sku: UniqueProductSku,
                ActualStock: "10",
                StockMin: "5",
                Price: "12000"
            );
            await _inventoryPage.SearchForAProduct(Name: UniqueProductName);
            await Expect(_inventoryPage.GetNameRow(UniqueProductName)).ToBeVisibleAsync();
            var NewActualStock = "20";
            var NewPrice = "20000";
            await _inventoryPage.EditProduct(
                ActualStock: NewActualStock,
                Price: NewPrice
            );
            await _inventoryPage.SearchForAProduct(Name: UniqueProductName);
            await Expect(_inventoryPage.GetNameRow(UniqueProductName)).ToBeVisibleAsync();
            await Expect(_inventoryPage.GetActualStockRow(UniqueProductName)).ToHaveTextAsync(NewActualStock);
            await Expect(_inventoryPage.GetPriceRow(UniqueProductName)).ToHaveTextAsync("$20.000,00");
        }
    }
}