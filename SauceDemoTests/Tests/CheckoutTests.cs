using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using SauceDemoTests.Pages;
using SauceDemoTests.Models;

namespace SauceDemoTests.Tests;

[TestFixture]
public class CheckoutTests : PageTest {

    private const string Username = "standard_user";
    private const string Password = "secret_sauce";
    private const string ProductToKeep = "Sauce Labs Backpack";
    private const string ProductToRemove = "Sauce Labs Bike Light";

    [SetUp]
    public void UseSauceDemoTestIds() {

        Playwright.Selectors.SetTestIdAttribute("data-test");

    }

    [Test]
    public async Task UserCanCompleteOrderAfterRemovingOneOfTwoProducts() {

        var loginPage = new LoginPage(Page);
        await loginPage.OpenAsync();
        await loginPage.LoginAsync(Username,Password);

        var productsPage = new ProductsPage(Page);
        var expectedPrice = await productsPage.GetPriceAsync(ProductToKeep);
        await Expect(productsPage.Title).ToHaveTextAsync("Products");
        await productsPage.AddToCartAsync(ProductToKeep);
        await productsPage.AddToCartAsync(ProductToRemove);
        await Expect(productsPage.CartBadge).ToHaveTextAsync("2");
        await productsPage.RemoveFromCartAsync(ProductToRemove);
        await Expect(productsPage.CartBadge).ToHaveTextAsync("1");
        await productsPage.OpenCartAsync();

        var cartPage = new CartPage(Page);
        await Expect(cartPage.Title).ToHaveTextAsync("Your Cart");
        await Expect(cartPage.ItemNames).ToHaveTextAsync(new[] { ProductToKeep });
        await Expect(cartPage.ItemPrices).ToHaveTextAsync(new[] { expectedPrice });
        await cartPage.CheckoutAsync();

        var informationPage = new CheckoutInformationPage(Page);
        await Expect(informationPage.Title).ToHaveTextAsync("Checkout: Your Information");
        await informationPage.EnterInformationAsync(new CheckoutInformation("Test", "User", "380001"));
        await informationPage.ContinueAsync();

        var overviewPage = new CheckoutOverviewPage(Page);
        await Expect(overviewPage.Title).ToHaveTextAsync("Checkout: Overview");
        await Expect(overviewPage.ItemNames).ToHaveTextAsync(new[] { ProductToKeep });
        await Expect(overviewPage.ItemPrices).ToHaveTextAsync(new[] { expectedPrice });
        await overviewPage.FinishAsync();

        var completePage = new CheckoutCompletePage(Page);
        await Expect(completePage.Title).ToHaveTextAsync("Checkout: Complete!");
        await Expect(completePage.ConfirmationMessage).ToHaveTextAsync("Thank you for your order!");
        
    }
}