using AppiumCSharpFramework.Base;
using AppiumCSharpFramework.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;

namespace AppiumCSharpFramework.Pages
{
    public class ProductsPage : BasePage
    {
        // ==========================
        // Product Listing Page
        // ==========================

        private readonly By productsTitle = MobileBy.XPath("//android.widget.TextView[@text='Products']");
        private readonly By cartBadge = MobileBy.AccessibilityId("cart badge");
        private readonly By cartButton = MobileBy.AccessibilityId("cart badge");

        // ==========================
        // Product Details Page
        // ==========================

        private readonly By productScreen = MobileBy.AccessibilityId("product screen");
        private readonly By productPrice = MobileBy.AccessibilityId("product price");
        private readonly By productDescription = MobileBy.AccessibilityId("product description");
        private readonly By addToCartButton = MobileBy.AccessibilityId("Add To Cart button");
        private readonly By plusButton = MobileBy.AccessibilityId("counter plus button");
        private readonly By minusButton = MobileBy.AccessibilityId("counter minus button");
        private readonly By quantityLabel = MobileBy.AccessibilityId("counter amount");

        // ==========================
        // Constructor
        // ==========================

        public ProductsPage(AndroidDriver driver) : base(driver)
        {
        }

        // ==========================
        // Dynamic Locators
        // ==========================

        private By ProductByName(string productName) =>MobileBy.XPath($"//android.widget.TextView[@text='{productName}']");

        private By ColorByName(string color) =>MobileBy.AccessibilityId($"{color} circle");

        // ==========================
        // Product Listing Methods
        // ==========================

        public bool IsProductsPageDisplayed() => driver.FindElements(productsTitle).Count > 0;

        public void OpenProduct(string productName)
        {
            Logger.Info($"Opening product: {productName}");
            driver.FindElement(ProductByName(productName)).Click();
        }

        public void OpenCart()
        {
            Logger.Info("Opening shopping cart.");
            driver.FindElement(cartButton).Click();
        }

        // ==========================
        // Product Details Methods
        // ==========================

        public bool IsProductDetailsPageDisplayed() => driver.FindElements(productScreen).Count > 0;

        public string GetProductTitle()
        {
            Logger.Info("Reading product title.");
            return driver.FindElement(MobileBy.XPath("//android.widget.TextView[contains(@text,'Sauce Labs')]")).Text;
        }

        public string GetProductPrice()
        {
            Logger.Info("Reading product price.");
            return driver.FindElement(productPrice).Text;
        }

        public string GetProductDescription()
        {
            Logger.Info("Reading product description.");
            return driver.FindElement(productDescription).Text;
        }

        public void AddProductToCart()
        {
            Logger.Info("Adding product to cart.");
            driver.FindElement(addToCartButton).Click();
            Logger.Info("Product added to cart successfully.");
        }

        public void SelectColor(string color)
        {
            Logger.Info($"Selecting color: {color}");
            driver.FindElement(ColorByName(color)).Click();
        }

        public void IncreaseQuantity()
        {
            Logger.Info("Increasing product quantity.");
            driver.FindElement(plusButton).Click();
        }

        public void DecreaseQuantity()
        {
            Logger.Info("Decreasing product quantity.");
            driver.FindElement(minusButton).Click();
        }

        public string GetQuantity()
        {
            Logger.Info("Reading selected quantity.");
            return driver.FindElement(quantityLabel).Text;
        }

        public void NavigateBackToProducts()
        {
            Logger.Info("Navigating back to Products page.");
            driver.Navigate().Back();
        }

        // ==========================
        // Verification Methods
        // ==========================

        public bool IsProductTitleDisplayed() => driver.FindElements(MobileBy.XPath("//android.widget.TextView[contains(@text,'Sauce Labs')]")).Count > 0;

        public bool IsProductPriceDisplayed() => driver.FindElements(productPrice).Count > 0;

        public bool IsProductDescriptionDisplayed() => driver.FindElements(productDescription).Count > 0;

        public bool IsAddToCartButtonDisplayed() => driver.FindElements(addToCartButton).Count > 0;

        public bool IsCartBadgeDisplayed() => driver.FindElements(cartBadge).Count > 0;
    }
}