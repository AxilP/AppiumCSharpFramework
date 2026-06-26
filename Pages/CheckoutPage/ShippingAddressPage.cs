using AppiumCSharpFramework.Base;
using AppiumCSharpFramework.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;

namespace AppiumCSharpFramework.Pages.CheckoutPage
{
    public class ShippingAddressPage : BasePage
    {
        // ===== Locators =====

        private readonly By checkoutAddressScreen = MobileBy.AccessibilityId("checkout address screen");
        private readonly By checkoutTitle = MobileBy.XPath("//android.widget.TextView[@text='Checkout']");
        private readonly By fullNameField = MobileBy.AccessibilityId("Full Name* input field");
        private readonly By addressLine1Field = MobileBy.AccessibilityId("Address Line 1* input field");
        private readonly By addressLine2Field = MobileBy.AccessibilityId("Address Line 2 input field");
        private readonly By cityField = MobileBy.AccessibilityId("City* input field");
        private readonly By stateRegionField = MobileBy.AccessibilityId("State/Region input field");
        private readonly By zipCodeField = MobileBy.AccessibilityId("Zip Code* input field");
        private readonly By countryField = MobileBy.AccessibilityId("Country* input field");
        private readonly By toPaymentButton = MobileBy.AccessibilityId("To Payment button");

        // ===== Constructor =====

        public ShippingAddressPage(AndroidDriver driver) : base(driver)
        {
        }

        // ===== Actions =====

        public void EnterFullName(string fullName)
        {
            Logger.Info("Entering full name.");
            driver.FindElement(fullNameField).Clear();
            driver.FindElement(fullNameField).SendKeys(fullName);
        }

        public void EnterAddressLine1(string addressLine1)
        {
            Logger.Info("Entering address line 1.");
            driver.FindElement(addressLine1Field).Clear();
            driver.FindElement(addressLine1Field).SendKeys(addressLine1);
        }

        public void EnterAddressLine2(string addressLine2)
        {
            Logger.Info("Entering address line 2.");
            driver.FindElement(addressLine2Field).Clear();
            driver.FindElement(addressLine2Field).SendKeys(addressLine2);
        }

        public void EnterCity(string city)
        {
            Logger.Info("Entering city.");
            driver.FindElement(cityField).Clear();
            driver.FindElement(cityField).SendKeys(city);
        }

        public void EnterStateRegion(string stateRegion)
        {
            Logger.Info("Entering state/region.");
            driver.FindElement(stateRegionField).Clear();
            driver.FindElement(stateRegionField).SendKeys(stateRegion);
        }

        public void EnterZipCode(string zipCode)
        {
            Logger.Info("Entering zip code.");
            driver.FindElement(zipCodeField).Clear();
            driver.FindElement(zipCodeField).SendKeys(zipCode);
        }

        public void EnterCountry(string country)
        {
            Logger.Info("Entering country.");
            driver.FindElement(countryField).Clear();
            driver.FindElement(countryField).SendKeys(country);
        }

        public void EnterShippingAddress(string fullName, string addressLine1, string addressLine2, string city, string stateRegion, string zipCode, string country)
        {
            Logger.Info("Entering shipping address.");
            EnterFullName(fullName);
            EnterAddressLine1(addressLine1);
            EnterAddressLine2(addressLine2);
            EnterCity(city);
            EnterStateRegion(stateRegion);
            EnterZipCode(zipCode);
            EnterCountry(country);
        }

        public void TapToPayment()
        {
            Logger.Info("Proceeding to Payment.");
            driver.FindElement(toPaymentButton).Click();
        }

        public void ClearShippingAddress()
        {
            Logger.Info("Clearing shipping address.");
            driver.FindElement(fullNameField).Clear();
            driver.FindElement(addressLine1Field).Clear();
            driver.FindElement(addressLine2Field).Clear();
            driver.FindElement(cityField).Clear();
            driver.FindElement(stateRegionField).Clear();
            driver.FindElement(zipCodeField).Clear();
            driver.FindElement(countryField).Clear();
        }

        // ===== Validations =====

        public bool IsShippingAddressPageDisplayed() => driver.FindElements(checkoutAddressScreen).Count > 0;

        public bool IsToPaymentButtonDisplayed() => driver.FindElement(toPaymentButton).Displayed;

        // ===== Getters =====

        public string GetFullName()
        {
            Logger.Info("Reading full name.");
            return driver.FindElement(fullNameField).Text;
        }

        public string GetAddressLine1()
        {
            Logger.Info("Reading address line 1.");
            return driver.FindElement(addressLine1Field).Text;
        }

        public string GetAddressLine2()
        {
            Logger.Info("Reading address line 2.");
            return driver.FindElement(addressLine2Field).Text;
        }

        public string GetCity()
        {
            Logger.Info("Reading city.");
            return driver.FindElement(cityField).Text;
        }

        public string GetStateRegion()
        {
            Logger.Info("Reading state/region.");
            return driver.FindElement(stateRegionField).Text;
        }

        public string GetZipCode()
        {
            Logger.Info("Reading zip code.");
            return driver.FindElement(zipCodeField).Text;
        }

        public string GetCountry()
        {
            Logger.Info("Reading country.");
            return driver.FindElement(countryField).Text;
        }
    }
}