using Microsoft.Playwright;

namespace SauceDemoTests.Pages;

public class CheckoutCompletePage : BasePage {

    public CheckoutCompletePage(IPage page) : base(page) {
        
    }

    public ILocator ConfirmationMessage => Page.GetByTestId("complete-header");
}