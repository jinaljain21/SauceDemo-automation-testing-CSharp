using Microsoft.Playwright;

namespace SauceDemoTests.Pages;

public class ProductsPage : BasePage {

    public ProductsPage(IPage page) : base(page) {

    }

    public async Task AddToCartAsync(string productName) {
        await ProductCard(productName).GetByRole(AriaRole.Button, new() { Name = "Add to cart"}).ClickAsync();
    }

    public async Task RemoveFromCartAsync(string productName) {
        await ProductCard(productName).GetByRole(AriaRole.Button, new() { Name = "Remove"}).ClickAsync();
    }

    public async Task<string> GetPriceAsync(string productName) {
        return await ProductCard(productName).GetByTestId("inventory-item-price").InnerTextAsync();
    }

    private ILocator ProductCard(string productName) {
        return Page.GetByTestId("inventory-item").Filter(new() { Has = Page.GetByText(productName, new() { Exact = true })});
    }
}