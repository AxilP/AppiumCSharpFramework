using AppiumCSharpFramework.Base;
using AppiumCSharpFramework.Utilities;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using AppiumCSharpFramework.WaitHelpers;

namespace AppiumCSharpFramework.Pages
{
    public class LoginPage : BasePage
    {
        // ===== Locators =====

        private readonly By menuButton = MobileBy.AccessibilityId("open menu");

        private readonly By loginMenuOption = MobileBy.AccessibilityId("menu item log in");

        private readonly By logoutMenuOption = MobileBy.AccessibilityId("menu item log out");

        private readonly By confirmLogoutButton = MobileBy.Id("android:id/button1");

        private readonly By cancelLogoutButton = MobileBy.Id("android:id/button2");

        private readonly By logoutSuccessOkButton = MobileBy.Id("android:id/button1");

        private readonly By usernameField = MobileBy.AccessibilityId("Username input field");

        private readonly By passwordField = MobileBy.AccessibilityId("Password input field");

        private readonly By loginButton = MobileBy.AccessibilityId("Login button");

        private readonly By errorMessage = MobileBy.Id("com.saucelabs.mydemoapp.rn:id/errorTV");

        private readonly By productsTitle = MobileBy.XPath("//android.widget.TextView[@text='Products']");

        // ===== Constructor =====

        public LoginPage(AndroidDriver driver)
            : base(driver)
        {
        }

        // ===== Methods =====

        public void OpenLoginScreen()
        {
            Logger.Info("Opening Login screen.");

            driver.FindElement(menuButton).Click();
            driver.FindElement(loginMenuOption).Click();
        }

        public void EnterUsername(string username)
        {
            Logger.Info("Entering username.");

            driver.FindElement(usernameField).Clear();
            driver.FindElement(usernameField).SendKeys(username);
        }

        public void EnterPassword(string password)
        {
            Logger.Info("Entering password.");

            driver.FindElement(passwordField).Clear();
            driver.FindElement(passwordField).SendKeys(password);
        }

        public void TapLoginButton()
        {
            Logger.Info("Clicking Login button.");

            driver.FindElement(loginButton).Click();
        }

        public void Login(string username, string password)
        {
            Logger.Info("Starting login process.");

            EnterUsername(username);
            EnterPassword(password);
            TapLoginButton();

            Logger.Info("Login request submitted.");
        }

        public string GetErrorMessage()
        {
            Logger.Info("Reading login error message.");

            return driver.FindElement(errorMessage).Text;
        }

        public bool IsLoginPageDisplayed()
        {
            return driver.FindElements(loginButton).Count > 0;
        }

        public bool IsProductsPageDisplayed()
        {
            return driver.FindElements(productsTitle).Count > 0;
        }

        public bool IsUsernameFieldDisplayed()
        {
            return driver.FindElements(usernameField).Count > 0;
        }

        public bool IsPasswordFieldDisplayed()
        {
            return driver.FindElements(passwordField).Count > 0;
        }

        public bool IsLoginButtonDisplayed()
        {
            return driver.FindElements(loginButton).Count > 0;
        }

        public bool IsErrorMessageDisplayed()
        {
            return driver.FindElements(errorMessage).Count > 0;
        }

        public bool IsLogoutPopupDisplayed()
        {
            return driver.FindElements(confirmLogoutButton).Count > 0;
        }

        public void ClearCredentials()
        {
            Logger.Info("Clearing login credentials.");

            driver.FindElement(usernameField).Clear();
            driver.FindElement(passwordField).Clear();
        }

        public bool IsPasswordMasked()
        {
            return driver.FindElement(passwordField)
                .GetAttribute("password") == "true";
        }

        public bool IsUserLoggedIn()
        {
            return driver.FindElements(productsTitle).Count > 0;
        }

        public void Logout()
        {
            if (!IsUserLoggedIn())
            {
                Logger.Warning("Logout skipped. User is already logged out.");
                return;
            }

            Logger.Info("Logging out user.");

            driver.FindElement(menuButton).Click();
            waitHelper.WaitForElementClickable(logoutMenuOption).Click();
            waitHelper.WaitForElementClickable(confirmLogoutButton).Click();
            waitHelper.WaitForElementClickable(logoutSuccessOkButton).Click();

            Logger.Info("User logged out successfully.");
        }

        public void CancelLogout()
        {
            if (!IsUserLoggedIn())
            {
                Logger.Warning("Cancel logout skipped. User is already logged out.");
                return;
            }

            Logger.Info("Cancelling logout.");

            driver.FindElement(menuButton).Click();

            waitHelper.WaitForElementClickable(logoutMenuOption).Click();
            waitHelper.WaitForElementClickable(cancelLogoutButton).Click();

            Logger.Info("Logout cancelled.");
        }

        public void EnsureLoggedOut()
        {
            Logger.Info("Ensuring user is logged out.");

            if (IsUserLoggedIn())
            {
                Logout();
            }
        }

        public void EnsureLoggedIn(string username, string password)
        {
            Logger.Info("Ensuring user is logged in.");

            if (IsLoginPageDisplayed())
            {
                Login(username, password);
            }
        }

        public void OpenLogoutPopup()
        {
            Logger.Info("Opening logout confirmation popup.");

            driver.FindElement(menuButton).Click();

            waitHelper.WaitForElementClickable(logoutMenuOption)
                      .Click();
        }
    }
}