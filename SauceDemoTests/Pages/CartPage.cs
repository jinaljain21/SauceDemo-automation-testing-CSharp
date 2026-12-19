using Microsoft.Playwright;

namespace SauceDemoTests.Pages;

public class CartPage : BasePage {

    public CartPage(IPage page) : base(page) {

    }

    private ILocator CheckoutButton => Page.GetByTestId("checkout");

    public async Task CheckoutAsync() {
        await CheckoutButton.ClickAsync();
    }
}