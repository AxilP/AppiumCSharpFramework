using AppiumCSharpFramework.Base;
using AppiumCSharpFramework.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;

namespace AppiumCSharpFramework.Pages
{
    public class CartPage : BasePage
    {
        // ===== Locators =====

        private readonly By cartScreen = MobileBy.AccessibilityId("cart screen");
        private readonly By cartTitle = MobileBy.XPath("//android.widget.TextView[@text='My Cart']");
        private readonly By productRows = MobileBy.AccessibilityId("product row");
        private readonly By productLabels = MobileBy.AccessibilityId("product label");
        private readonly By productPrices = MobileBy.AccessibilityId("product price");
        private readonly By increaseQuantityButton = MobileBy.AccessibilityId("counter plus button");
        private readonly By decreaseQuantityButton = MobileBy.AccessibilityId("counter minus button");
        private readonly By quantityLabel = MobileBy.AccessibilityId("counter amount");
        private readonly By removeItemButton = MobileBy.AccessibilityId("remove item");
        private readonly By totalItems = MobileBy.AccessibilityId("total number");
        private readonly By totalPrice = MobileBy.AccessibilityId("total price");
        private readonly By proceedToCheckoutButton = MobileBy.AccessibilityId("Proceed To Checkout button");

        // ===== Constructor =====

        public CartPage(AndroidDriver driver) : base(driver)
        {
        }

        // ===== Verification Methods =====

        public bool IsCartPageDisplayed() => driver.FindElements(cartTitle).Count > 0;

        public bool IsProceedToCheckoutButtonDisplayed() => driver.FindElements(proceedToCheckoutButton).Count > 0;

        public bool IsCartEmpty() => driver.FindElements(productRows).Count == 0;

        public bool IsProductDisplayed(string productName) =>
            driver.FindElements(MobileBy.XPath($"//android.widget.TextView[@content-desc='product label' and @text='{productName}']")).Count > 0;

        public bool IsProductRemoved(string productName) => !IsProductDisplayed(productName);

        // ===== Get Methods =====

        public int GetCartItemsCount()
        {
            Logger.Info("Getting cart items count.");
            return driver.FindElements(productRows).Count;
        }

        public string GetTotalItemsText()
        {
            Logger.Info("Reading total items.");
            return driver.FindElement(totalItems).Text;
        }

        public string GetTotalPrice()
        {
            Logger.Info("Reading total cart price.");
            return driver.FindElement(totalPrice).Text;
        }

        public int GetQuantity()
        {
            Logger.Info("Reading product quantity.");
            return int.Parse(driver.FindElement(quantityLabel).Text);
        }

        public string GetFirstProductName()
        {
            Logger.Info("Reading first product name.");
            return driver.FindElements(productLabels).First().Text;
        }

        public string GetFirstProductPrice()
        {
            Logger.Info("Reading first product price.");
            return driver.FindElements(productPrices).First().Text;
        }

        // ===== Action Methods =====

        public void TapIncreaseQuantity()
        {
            Logger.Info("Increasing product quantity.");
            driver.FindElement(increaseQuantityButton).Click();
        }

        public void TapDecreaseQuantity()
        {
            Logger.Info("Decreasing product quantity.");
            driver.FindElement(decreaseQuantityButton).Click();
        }

        public void TapRemoveItem()
        {
            Logger.Info("Removing product from cart.");
            driver.FindElement(removeItemButton).Click();
            Logger.Info("Product removed from cart.");
        }

        public void TapProceedToCheckout()
        {
            Logger.Info("Proceeding to checkout.");
            driver.FindElement(proceedToCheckoutButton).Click();
        }
    }
}