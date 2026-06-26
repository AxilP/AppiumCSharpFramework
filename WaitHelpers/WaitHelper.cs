using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace AppiumCSharpFramework.WaitHelpers
{
    public class WaitHelper
    {
        private readonly IWebDriver driver;

        public WaitHelper(IWebDriver driver)
        {
            this.driver = driver;
        }

        public IWebElement WaitForElementVisible(
            By locator,
            int timeout = 10)
        {
            WebDriverWait wait = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(timeout));

            return wait.Until(
                ExpectedConditions.ElementIsVisible(locator));
        }

        public IWebElement WaitForElementClickable(
            By locator,
            int timeout = 10)
        {
            WebDriverWait wait = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(timeout));

            return wait.Until(
                ExpectedConditions.ElementToBeClickable(locator));
        }

        public bool WaitForElementInvisible(
            By locator,
            int timeout = 10)
        {
            WebDriverWait wait = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(timeout));

            return wait.Until(
                ExpectedConditions.InvisibilityOfElementLocated(locator));
        }

        public bool WaitForTextPresent(
            By locator,
            string text,
            int timeout = 10)
        {
            WebDriverWait wait = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(timeout));

            return wait.Until(
                ExpectedConditions.TextToBePresentInElementLocated(
                    locator,
                    text));
        }

        public bool WaitForElementExists(
            By locator,
            int timeout = 10)
        {
            WebDriverWait wait = new WebDriverWait(
                driver,
                TimeSpan.FromSeconds(timeout));

            return wait.Until(
                d => d.FindElements(locator).Count > 0);
        }
    }
}