using Microsoft.Playwright; // Import Playwright interfaces
using System.Drawing;
using System.Threading.Tasks; // Enable async methods


namespace PlaywrightTests.Pages;

public class InventoryPage
{
    private readonly IPage _page;
    public InventoryPage(IPage page) => _page = page;

    //Locators

    public ILocator InventoryHeader => _page.GetByRole(AriaRole.Heading, new() { Name = "Gestión de Inventario" });
    public ILocator InventorySearchBar => _page.GetByRole(AriaRole.Textbox, new() { Name = "Buscar por nombre o SKU..." });
    public ILocator NewProductButton => _page.GetByRole(AriaRole.Button, new() { Name = "Agregar Producto" });
    public ILocator ProductName => _page.GetByRole(AriaRole.Textbox, new() { Name = "Nombre del Producto *" });
    public ILocator ProductSKU => _page.GetByRole(AriaRole.Textbox, new() { Name = "SKU *" });
    public ILocator ProductStock => _page.GetByRole(AriaRole.Spinbutton, new() { Name = "Stock Actual *" });
    public ILocator ProductStockMin => _page.GetByRole(AriaRole.Spinbutton, new() { Name = "Stock Mínimo *" });
    public ILocator ProductPrice => _page.GetByRole(AriaRole.Textbox, new() { Name = "Precio *" });
    public ILocator SaveProductButton => _page.Locator("#save-product");
    public ILocator InventoryTable => _page.GetByRole(AriaRole.Cell, new());
    public ILocator EditProductButton => _page.GetByRole(AriaRole.Button, new() { Name = "Editar" });
    public ILocator DeleteProductButton => _page.GetByRole(AriaRole.Button, new() { Name = "Eliminar Producto" });
    public ILocator NoProductsFoundMessage => _page.GetByRole(AriaRole.Cell, new() 
    { 
        Name = "No se encontraron productos",
        Exact = true
    });

    // Actions
    public async Task SearchForAProduct(string Name)
    {
        await InventorySearchBar.FillAsync(Name);
    }
    public async Task ClickNewProductButton() => await NewProductButton.ClickAsync();
    public async Task ClickEditProductButton() => await EditProductButton.ClickAsync();
    public async Task ClickSaveProductButton() => await SaveProductButton.ClickAsync();
    public async Task ClickDeleteProductButton() => await DeleteProductButton.ClickAsync();
    public async Task CreateNewProduct(string Name, string Sku, string ActualStock, string StockMin, string Price)
    {
        await ClickNewProductButton();
        await ProductName.FillAsync(Name);
        await ProductSKU.FillAsync(Sku);
        await ProductStock.FillAsync(ActualStock);
        await ProductStockMin.FillAsync(StockMin);
        await ProductPrice.FillAsync(Price);
        await ClickSaveProductButton();
    }

    public async Task DeleteProduct()
    {
        await ClickEditProductButton();

        // Attach BEFORE triggering dialog
        _page.Dialog += async (_, dialog) =>
        {
            Console.WriteLine($"Dialog message: {dialog.Message}");
            await dialog.AcceptAsync();
        };

        await ClickDeleteProductButton();
    }
    public async Task EditProduct(string ActualStock, string Price)
    {
        await ClickEditProductButton();
        await ProductStock.FillAsync(ActualStock);
        await ProductPrice.ClearAsync();
        await ProductPrice.FillAsync(Price);
        await ClickSaveProductButton();
    }
    // Validations
    public ILocator GetNameRow(string name)
    {
        return _page
            .GetByRole(AriaRole.Row)
            .Filter(new()
            {
                Has = _page.GetByRole(AriaRole.Cell, new()
                {
                    Name = name,
                    Exact = true
                })
            });
    }
    public ILocator GetSKURow(string productName) =>
        GetNameRow(productName).GetByRole(AriaRole.Cell).Nth(1); // SKU
    public ILocator GetActualStockRow(string productName) =>
        GetNameRow(productName).GetByRole(AriaRole.Cell).Nth(2); // Stock Actual
    public ILocator GetMinStockRow(string productName) =>
        GetNameRow(productName).GetByRole(AriaRole.Cell).Nth(3); // Stock Mínimo
    public ILocator GetPriceRow(string productName) =>
        GetNameRow(productName).GetByRole(AriaRole.Cell).Nth(4); // Precio
    public ILocator GetActionsRow(string productName) =>
        GetNameRow(productName).GetByRole(AriaRole.Cell).Nth(5); // Acciones
}