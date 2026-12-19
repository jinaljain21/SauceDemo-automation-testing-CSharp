using Microsoft.Playwright;

namespace SauceDemoTests.Pages;

public class CheckoutOverviewPage : BasePage {

    public CheckoutOverviewPage(IPage page) : base(page) {

    }

    private ILocator FinishButton => Page.GetByTestId("finish");

    public async Task FinishAsync() {
        await FinishButton.ClickAsync();
    }
}