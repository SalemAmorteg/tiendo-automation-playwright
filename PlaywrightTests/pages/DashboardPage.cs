using Microsoft.Playwright; // Import Playwright interfaces
using System.Threading.Tasks; // Enable async methods

namespace PlaywrightTests.Pages // Organize pages in a namespace
{
    public class DashboardPage
    {
        private readonly IPage _page;
        // Store Playwright page instance to interact with the browser

        // Constructor receives the Playwright page
        public DashboardPage(IPage page)
        {
            _page = page;
        }

        // ========================
        // Locators
        // ========================

        // Dashboard welcome message - Using GetByText for exact text matching
        public ILocator WelcomeMessage => _page.GetByRole(AriaRole.Heading, new() { Name = "Dashboard de Tendero" });

        public ILocator Logout => _page.GetByRole(AriaRole.Link, new() { Name = "Salir" });

        public ILocator PosButton => _page.GetByRole(AriaRole.Link, new() { Name = "Punto de Venta" });

        public ILocator CashierButton => _page.GetByRole(AriaRole.Link, new() { Name = "Cierre de Caja" });

        public ILocator InventoryButton => _page.GetByRole(AriaRole.Link, new() { Name = "Inventario" });

        // ========================
        // Actions
        // ========================

        public async Task NavigateToCashierPage() => await CashierButton.ClickAsync();
        public async Task NavigateToInventoryPage() => await InventoryButton.ClickAsync();
        public async Task NavigateToPosPage() => await PosButton.ClickAsync();
        public async Task ReloadDashboardPage() => await _page.ReloadAsync();
        public async Task GoToDashboardDirectly() => await _page.GotoAsync("https://stg.tiendo.com.co/dashboard-tendero/");
    }
}
