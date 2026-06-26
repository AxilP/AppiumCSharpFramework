using AppiumCSharpFramework.Base;
using AppiumCSharpFramework.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;

namespace AppiumCSharpFramework.Pages.CheckoutPage
{
    public class PaymentMethodPage : BasePage
    {
        // ===== Locators =====

        private readonly By paymentScreen = MobileBy.AccessibilityId("checkout payment screen");
        private readonly By fullNameField = MobileBy.AccessibilityId("Full Name* input field");
        private readonly By cardNumberField = MobileBy.AccessibilityId("Card Number* input field");
        private readonly By expirationDateField = MobileBy.AccessibilityId("Expiration Date* input field");
        private readonly By securityCodeField = MobileBy.AccessibilityId("Security Code* input field");
        private readonly By billingAddressCheckbox = MobileBy.AccessibilityId("checkbox for My billing address is the same as my shipping address.");
        private readonly By reviewOrderButton = MobileBy.AccessibilityId("Review Order button");
        private readonly By fullNameError = MobileBy.AccessibilityId("Full Name*-error-message");
        private readonly By cardNumberError = MobileBy.AccessibilityId("Card Number*-error-message");
        private readonly By expirationDateError = MobileBy.AccessibilityId("Expiration Date*-error-message");
        private readonly By securityCodeError = MobileBy.AccessibilityId("Security Code*-error-message");

        // ===== Constructor =====

        public PaymentMethodPage(AndroidDriver driver) : base(driver)
        {
        }

        // ===== Actions =====

        public void EnterFullName(string fullName)
        {
            Logger.Info("Entering full name.");
            driver.FindElement(fullNameField).Clear();
            driver.FindElement(fullNameField).SendKeys(fullName);
        }

        public void EnterCardNumber(string cardNumber)
        {
            Logger.Info("Entering card number.");
            driver.FindElement(cardNumberField).Clear();
            driver.FindElement(cardNumberField).SendKeys(cardNumber);
        }

        public void EnterExpirationDate(string expirationDate)
        {
            Logger.Info("Entering expiration date.");
            driver.FindElement(expirationDateField).Clear();
            driver.FindElement(expirationDateField).SendKeys(expirationDate);
        }

        public void EnterSecurityCode(string securityCode)
        {
            Logger.Info("Entering security code.");
            driver.FindElement(securityCodeField).Clear();
            driver.FindElement(securityCodeField).SendKeys(securityCode);
        }

        public void EnterPaymentDetails(string fullName, string cardNumber, string expirationDate, string securityCode)
        {
            Logger.Info("Entering payment details.");
            EnterFullName(fullName);
            EnterCardNumber(cardNumber);
            EnterExpirationDate(expirationDate);
            EnterSecurityCode(securityCode);
        }

        public void TapBillingAddressCheckbox()
        {
            Logger.Info("Toggling billing address checkbox.");
            driver.FindElement(billingAddressCheckbox).Click();
        }

        public void TapReviewOrder()
        {
            Logger.Info("Proceeding to Review Order.");
            driver.FindElement(reviewOrderButton).Click();
        }

        public void ClearPaymentDetails()
        {
            Logger.Info("Clearing payment details.");
            driver.FindElement(fullNameField).Clear();
            driver.FindElement(cardNumberField).Clear();
            driver.FindElement(expirationDateField).Clear();
            driver.FindElement(securityCodeField).Clear();
        }

        // ===== Validations =====

        public bool IsPaymentMethodPageDisplayed() => driver.FindElements(paymentScreen).Count > 0;

        public bool IsReviewOrderButtonDisplayed() => driver.FindElement(reviewOrderButton).Displayed;

        public bool IsFullNameErrorDisplayed() => driver.FindElements(fullNameError).Count > 0;

        public bool IsCardNumberErrorDisplayed() => driver.FindElements(cardNumberError).Count > 0;

        public bool IsExpirationDateErrorDisplayed() => driver.FindElements(expirationDateError).Count > 0;

        public bool IsSecurityCodeErrorDisplayed() => driver.FindElements(securityCodeError).Count > 0;

        // ===== Getters =====

        public string GetFullName()
        {
            Logger.Info("Reading full name.");
            return driver.FindElement(fullNameField).Text;
        }

        public string GetCardNumber()
        {
            Logger.Info("Reading card number.");
            return driver.FindElement(cardNumberField).Text;
        }

        public string GetExpirationDate()
        {
            Logger.Info("Reading expiration date.");
            return driver.FindElement(expirationDateField).Text;
        }

        public string GetSecurityCode()
        {
            Logger.Info("Reading security code.");
            return driver.FindElement(securityCodeField).Text;
        }
    }
}