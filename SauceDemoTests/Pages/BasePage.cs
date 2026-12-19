using Microsoft.Playwright;

namespace SauceDemoTests.Pages;

public abstract class BasePage {
    protected readonly IPage Page;

    protected BasePage(IPage page) {
        Page = page;
    }

    public ILocator Title => Page.GetByTestId("title");
    public ILocator CartBadge => Page.GetByTestId("shopping-cart-badge");
    public ILocator ItemNames => Page.GetByTestId("inventory-item-name");
    public ILocator ItemPrices => Page.GetByTestId("inventory-item-price");
    private ILocator CartLink => Page.GetByTestId("shopping-cart-link");

    public async Task OpenCartAsync() {
        await CartLink.ClickAsync();
    }
}