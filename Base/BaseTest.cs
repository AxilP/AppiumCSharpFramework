using AppiumCSharpFramework.Drivers;
using AppiumCSharpFramework.Pages;
using AppiumCSharpFramework.Pages.CheckoutPage;
using AppiumCSharpFramework.Utilities;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium.Appium.Android;

namespace AppiumCSharpFramework.Base
{
    [SetUpFixture]
    public class TestSuiteSetup
    {
        [OneTimeSetUp]
        public void GlobalSetup()
        {
        }

        [OneTimeTearDown]
        public void GlobalTearDown()
        {
            AppiumServerManager.StopServer();
            Logger.Close();
        }
    }

    public class BaseTest
    {
        protected AndroidDriver driver = null!;
        protected LoginPage loginPage = null!;
        protected ProductsPage productsPage = null!;
        protected CartPage cartPage = null!;
        protected ShippingAddressPage shippingAddressPage = null!;
        protected PaymentMethodPage paymentMethodPage = null!;
        protected ReviewOrderPage reviewOrderPage = null!;
        protected CheckoutCompletePage checkoutCompletePage = null!;

        [SetUp]
        public virtual void Setup()
        {
            Logger.Info($"========== Test Started : {TestContext.CurrentContext.Test.Name} ==========");

            EmulatorManager.StartEmulator();
            AppiumServerManager.StartServer();

            AndroidDriverManager.InitializeDriver();

            ExtentReportManager.CreateTest(TestContext.CurrentContext.Test.Name);
            ExtentReportManager.Test.Info("Driver initialized.");

            Logger.Info("Driver Initialized.");

            driver = AndroidDriverManager.Driver!;

            loginPage = new LoginPage(driver);
            productsPage = new ProductsPage(driver);
            cartPage = new CartPage(driver);
            shippingAddressPage = new ShippingAddressPage(driver);
            paymentMethodPage = new PaymentMethodPage(driver);
            reviewOrderPage = new ReviewOrderPage(driver);
            checkoutCompletePage = new CheckoutCompletePage(driver);

            loginPage.EnsureLoggedOut();

            Logger.Info("Application is ready for test execution.");
            ExtentReportManager.Test.Info("Application is ready for test execution.");
        }

        [TearDown]
        public virtual void TearDown()
        {
            Logger.Info($"Test Result : {TestContext.CurrentContext.Result.Outcome.Status}");

            if (TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Passed)
            {
                ExtentReportManager.Test.Pass("Test Passed");
            }
            else
            {
                string screenshot = ScreenshotHelper.Capture(driver, TestContext.CurrentContext.Test.Name);

                ExtentReportManager.Test.Fail(TestContext.CurrentContext.Result.Message);
                ExtentReportManager.Test.AddScreenCaptureFromPath(screenshot, "Failure Screenshot");
                ExtentReportManager.Test.Fail(TestContext.CurrentContext.Result.StackTrace);
            }

            ExtentReportManager.Flush();

            AndroidDriverManager.QuitDriver();

            Logger.Info("Driver Closed.");
            Logger.Info("====================================================");
        }
    }
}