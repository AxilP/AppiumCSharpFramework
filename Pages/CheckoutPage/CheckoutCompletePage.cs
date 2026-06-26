using AppiumCSharpFramework.Base;
using AppiumCSharpFramework.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;

namespace AppiumCSharpFramework.Pages.CheckoutPage
{
    public class CheckoutCompletePage : BasePage
    {
        // ===== Locators =====

        private readonly By checkoutCompleteScreen = MobileBy.AccessibilityId("checkout complete screen");
        private readonly By continueShoppingButton = MobileBy.AccessibilityId("Continue Shopping button");
        private readonly By checkoutCompleteTitle = By.XPath("//android.widget.TextView[@text='Checkout Complete']");
        private readonly By thankYouMessage = By.XPath("//android.widget.TextView[@text='Thank you for your order']");
        private readonly By swagMessage = By.XPath("//android.widget.TextView[@text='Your new swag is on its way']");
        private readonly By orderDispatchedMessage = By.XPath("//android.widget.TextView[contains(@text,'Your order has been dispatched')]");

        // ===== Constructor =====

        public CheckoutCompletePage(AndroidDriver driver) : base(driver)
        {
        }

        // ===== Actions =====

        public void TapContinueShopping()
        {
            Logger.Info("Continuing shopping.");
            driver.FindElement(continueShoppingButton).Click();
        }

        // ===== Validations =====

        public bool IsCheckoutCompletePageDisplayed() => driver.FindElements(checkoutCompleteScreen).Count > 0;

        public bool IsCheckoutCompleteTitleDisplayed() => driver.FindElements(checkoutCompleteTitle).Count > 0;

        public bool IsThankYouMessageDisplayed() => driver.FindElements(thankYouMessage).Count > 0;

        public bool IsSwagMessageDisplayed() => driver.FindElements(swagMessage).Count > 0;

        public bool IsOrderDispatchedMessageDisplayed() => driver.FindElements(orderDispatchedMessage).Count > 0;

        public bool IsContinueShoppingButtonDisplayed() => driver.FindElements(continueShoppingButton).Count > 0;

        // ===== Getters =====

        public string GetCheckoutCompleteTitle()
        {
            Logger.Info("Reading checkout complete title.");
            return driver.FindElement(checkoutCompleteTitle).Text;
        }

        public string GetThankYouMessage()
        {
            Logger.Info("Reading thank you message.");
            return driver.FindElement(thankYouMessage).Text;
        }

        public string GetSwagMessage()
        {
            Logger.Info("Reading swag message.");
            return driver.FindElement(swagMessage).Text;
        }

        public string GetOrderDispatchedMessage()
        {
            Logger.Info("Reading order dispatched message.");
            return driver.FindElement(orderDispatchedMessage).Text;
        }
    }
}