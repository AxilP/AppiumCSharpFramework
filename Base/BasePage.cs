using AppiumCSharpFramework.WaitHelpers;
using OpenQA.Selenium.Appium.Android;

namespace AppiumCSharpFramework.Base
{
    public class BasePage
    {
        protected readonly AndroidDriver driver;
        protected readonly WaitHelper waitHelper;

        public BasePage(AndroidDriver driver)
        {
            this.driver = driver;
            waitHelper = new WaitHelper(driver);
        }
    }
}