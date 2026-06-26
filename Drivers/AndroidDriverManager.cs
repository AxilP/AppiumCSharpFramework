using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using AppiumCSharpFramework.Configuration;

namespace AppiumCSharpFramework.Drivers
{
    public class AndroidDriverManager
    {
        public static AndroidDriver? Driver { get; private set; }

        public static void InitializeDriver()
        {
            var options = new AppiumOptions();
            var config = AppConfig.Configuration.GetSection("Appium");

            options.PlatformName = config["PlatformName"];
            options.AutomationName = config["AutomationName"];
            options.DeviceName = config["DeviceName"];
            options.PlatformVersion = config["PlatformVersion"];

            options.AddAdditionalAppiumOption("appPackage", config["AppPackage"]);

            options.AddAdditionalAppiumOption("appActivity", config["AppActivity"]);

            options.AddAdditionalAppiumOption("noReset", bool.Parse(config["NoReset"]!));

            Driver = new AndroidDriver(new Uri(config["ServerUrl"]!), options,TimeSpan.FromMinutes(2));
            Driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(int.Parse(config["ImplicitWait"]!));
        }

        public static void QuitDriver()
        {
            if (Driver != null)
            {
                Driver.Quit();
                Driver.Dispose();
                Driver = null;
            }
        }
    }
}