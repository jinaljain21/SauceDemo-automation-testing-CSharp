# SauceDemo Automation Testing

A Playwright test automation project in C#, built to test the checkout flow on the SauceDemo e-commerce demo site. It uses the Page Object Model and runs in Google Chrome.

## Tech Stack

- C# / .NET 10
- Playwright for .NET
- NUnit
- Google Chrome

## Framework Features

- Page Object Model (BasePage, LoginPage, ProductsPage, CartPage, CheckoutInformationPage, CheckoutOverviewPage, CheckoutCompletePage)
- BasePage holds the parts shared by every page after login (title, cart badge, item names and prices)
- Playwright auto-waiting, with no manual waits or sleeps
- Web-first assertions with `Expect`, which retry until the condition is met
- Stable locators using the site's `data-test` attributes
- Checkout details passed as a `CheckoutInformation` record
- Browser settings kept in `test.runsettings`

## Test Coverage

End-to-end checkout test:

1. Log in with a valid user
2. Add two products and check that the cart shows 2
3. Remove one product and check that the cart shows 1
4. Open the cart and check that only the remaining product is there, at the correct price
5. Enter the checkout information and continue
6. Check the product and price on the Checkout: Overview page
7. Finish the order and check the Checkout: Complete! page and the "Thank you for your order!" message

## Project Structure

```
SauceDemoTests
├── Pages                    page classes (Page Object Model)
├── Models                   CheckoutInformation (checkout form data)
├── Tests                    CheckoutTests (end-to-end test)
├── SauceDemoTests.csproj    project file and NuGet packages
└── test.runsettings         browser settings (Chrome, headed)
```

## How to Run

Requirements: .NET 10 SDK and Google Chrome.

```
cd SauceDemoTests
dotnet test
```

The test opens a Chrome window and shows the result in the terminal.

To run without opening a window, set `Headless` to `true` in `test.runsettings`.

## Author

Jinal Jain
