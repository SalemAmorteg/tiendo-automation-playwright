using Microsoft.Playwright; // Import Playwright interfaces
using System.Threading.Tasks; // Enable async methods
using static Microsoft.Playwright.Assertions;


namespace PlaywrightTests.Pages;

public class PosPage
{
    private readonly IPage _page;

    public PosPage(IPage page) => _page = page;


    public ILocator PosHeader => _page.GetByRole(AriaRole.Heading, new() { Name = "Punto de Venta" });
    public ILocator PosSearchBar => _page.GetByRole(AriaRole.Textbox, new() { Name = "Buscar producto por nombre o" });
    public ILocator AddProductToCartButton => _page.GetByRole(AriaRole.Button, new() { Name = "Agregar" });
    public ILocator ProductsGrid => _page.Locator("#products-grid");
    public ILocator SalesCart => _page.Locator("#cart-items");
    public ILocator ReceivedAmountTextBox => _page.GetByRole(AriaRole.Textbox, new() { Name = "Dinero Recibido" });
    public ILocator ConfirmSaleButton => _page.GetByRole(AriaRole.Button, new() { Name = "Confirmar Venta" });
    public ILocator ProccesSaleButton => _page.GetByRole(AriaRole.Button, new() { Name = "Procesar y Finalizar Venta" });
    public ILocator CompletedMessage => _page.GetByText("¡Venta procesada exitosamente");
    public ILocator BlockSaleMessage => _page.GetByText("Venta bloqueada: Debe abrir");
    public ILocator CartEmpty => _page.GetByText("No hay productos en el carrito");



    public async Task ClickPosSearchBar() => await PosSearchBar.ClickAsync();
    public async Task ClickAddProductToCarButton() => await AddProductToCartButton.ClickAsync();
    public async Task SelectPaymentMethod(string Method)
    {
        await _page.GetByLabel("Método de Pago").SelectOptionAsync(Method);
    }
    public async Task AddProductToCart(string ProductName)
    {
        await ClickPosSearchBar();
        await PosSearchBar.FillAsync(ProductName);
        await ClickAddProductToCarButton();
    }
    public async Task CompleteSaleFromCart(string ReceivedAmount)
    {
        await ReceivedAmountTextBox.FillAsync(ReceivedAmount);
        await ConfirmSaleButton.ClickAsync();
        await ProccesSaleButton.ClickAsync();
    }

}