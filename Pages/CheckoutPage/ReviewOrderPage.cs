using AppiumCSharpFramework.Base;
using AppiumCSharpFramework.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;

namespace AppiumCSharpFramework.Pages.CheckoutPage
{
    public class ReviewOrderPage : BasePage
    {
        // ===== Locators =====

        private readonly By reviewOrderScreen = MobileBy.AccessibilityId("checkout review order screen");
        private readonly By placeOrderButton = MobileBy.AccessibilityId("Place Order button");
        private readonly By totalItemsLabel = MobileBy.AccessibilityId("total number");
        private readonly By totalPriceLabel = MobileBy.AccessibilityId("total price");
        private readonly By deliveryAddressSection = MobileBy.AccessibilityId("checkout delivery address");
        private readonly By checkoutFooter = MobileBy.AccessibilityId("checkout footer");
        private readonly By productRows = MobileBy.AccessibilityId("product row");
        private readonly By productLabels = MobileBy.AccessibilityId("product label");
        private readonly By productPrices = MobileBy.AccessibilityId("product price");

        // ===== Constructor =====

        public ReviewOrderPage(AndroidDriver driver) : base(driver)
        {
        }

        // ===== Actions =====

        public void TapPlaceOrder()
        {
            Logger.Info("Placing order.");
            driver.FindElement(placeOrderButton).Click();
        }

        // ===== Validations =====

        public bool IsReviewOrderPageDisplayed() => driver.FindElements(reviewOrderScreen).Count > 0;

        public bool IsPlaceOrderButtonDisplayed() => driver.FindElement(placeOrderButton).Displayed;

        public bool IsDeliveryAddressDisplayed() => driver.FindElements(deliveryAddressSection).Count > 0;

        public bool IsCheckoutFooterDisplayed() => driver.FindElements(checkoutFooter).Count > 0;

        public bool HasProductsInOrder() => driver.FindElements(productRows).Count > 0;

        // ===== Getters =====

        public string GetTotalItems()
        {
            Logger.Info("Reading total items.");
            return driver.FindElement(totalItemsLabel).Text;
        }

        public string GetTotalPrice()
        {
            Logger.Info("Reading total price.");
            return driver.FindElement(totalPriceLabel).Text;
        }

        public int GetProductCount()
        {
            Logger.Info("Reading product count.");
            return driver.FindElements(productRows).Count;
        }

        public IList<AppiumElement> GetProducts()
        {
            Logger.Info("Getting products from review order.");
            return driver.FindElements(productRows);
        }

        public IList<AppiumElement> GetProductNames()
        {
            Logger.Info("Getting product names.");
            return driver.FindElements(productLabels);
        }

        public IList<AppiumElement> GetProductPrices()
        {
            Logger.Info("Getting product prices.");
            return driver.FindElements(productPrices);
        }
    }
}