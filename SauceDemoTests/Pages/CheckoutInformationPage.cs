using Microsoft.Playwright;
using SauceDemoTests.Models;

namespace SauceDemoTests.Pages;

public class CheckoutInformationPage : BasePage {

    public CheckoutInformationPage(IPage page) : base(page) {

    }

    private ILocator FirstNameInput => Page.GetByTestId("firstName");
    private ILocator LastNameInput => Page.GetByTestId("lastName");
    private ILocator PostalCodeInput => Page.GetByTestId("postalCode");
    private ILocator ContinueButton => Page.GetByTestId("continue");

    public async Task EnterInformationAsync(CheckoutInformation information) {
        await FirstNameInput.FillAsync(information.FirstName);
        await LastNameInput.FillAsync(information.LastName);
        await PostalCodeInput.FillAsync(information.PostalCode);
    }

    public async Task ContinueAsync() {
        await ContinueButton.ClickAsync();
    }
    }
