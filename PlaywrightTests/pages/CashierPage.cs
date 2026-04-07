using Microsoft.Playwright; // Import Playwright interfaces
using System.Threading.Tasks; // Enable async methods


namespace PlaywrightTests.Pages;

public class CashierPage
{
    private readonly IPage _page;
    
    public CashierPage(IPage page) =>_page = page;


    //Locators

    public ILocator CashierHeader => _page.GetByRole(AriaRole.Heading, new() { Name = "Cierre de Caja" });
    public ILocator OpenNewCashierButton => _page.GetByRole(AriaRole.Button, new() { Name = "Abrir Nueva Caja"});
    public ILocator InitialAmountInput => _page.GetByRole(AriaRole.Textbox, new() { Name = "Fondo Inicial (Efectivo)"});
    public ILocator StartShiftButton => _page.GetByRole(AriaRole.Button, new() { Name = "Abrir Caja e Iniciar Turno"});
    public ILocator CloseAmountInput => _page.GetByRole(AriaRole.Textbox, new() { Name = "Efectivo Total Contado"});
    public ILocator CloseCashierButton => _page.GetByRole(AriaRole.Button, new() { Name = "Cerrar Caja y Reportar Diferencia"});
    public ILocator InitialAmountHeading => _page.GetByText("Fondo Inicial $");
    public ILocator CashierClosedModalMessage => _page.GetByRole(AriaRole.Heading, new() { Name = "Cierre de Caja Exitoso" });
    public ILocator CashierClosedModalAcceptButton => _page.GetByRole(AriaRole.Button, new() { Name = "Aceptar y Continuar" });
    
    //Actions

    public async Task OpenNewCashier(string initialAmount)
    {
        await OpenNewCashierButton.ClickAsync();
        await InitialAmountInput.FillAsync(initialAmount);
        await StartShiftButton.ClickAsync();
    }

    public async Task CloseCashier(string closeAmount)
    {
        await CloseAmountInput.FillAsync(closeAmount);
        await CloseCashierButton.ClickAsync();
        await CashierClosedModalAcceptButton.ClickAsync();
    }
}