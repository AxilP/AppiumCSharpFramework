using OpenQA.Selenium;
using OpenQA.Selenium.Appium.Android;

namespace AppiumCSharpFramework.Utilities
{
    public static class ScreenshotHelper
    {
        public static string Capture(AndroidDriver driver, string testName)
        {
            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports", "Screenshots");
            Directory.CreateDirectory(folder);

            string fileName = $"{testName}_{DateTime.Now:yyyyMMdd_HHmmss}.png";
            string path = Path.Combine(folder, fileName);

            Screenshot screenshot = ((ITakesScreenshot)driver).GetScreenshot();
            screenshot.SaveAsFile(path);

            return path;
        }
    }
}