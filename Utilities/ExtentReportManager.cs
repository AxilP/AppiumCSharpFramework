using AventStack.ExtentReports;
using AventStack.ExtentReports.Reporter;

namespace AppiumCSharpFramework.Utilities
{
    public static class ExtentReportManager
    {
        private static readonly ExtentReports extent;
        public static ExtentTest Test { get; set; } = null!;

        static ExtentReportManager()
        {
            string reportsFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Reports");
            Directory.CreateDirectory(reportsFolder);

            string reportPath = Path.Combine(reportsFolder,
                $"AutomationReport-{DateTime.Now:yyyyMMdd-HHmmss}.html");

            var spark = new ExtentSparkReporter(reportPath);

            spark.Config.DocumentTitle = "Appium Automation Report";
            spark.Config.ReportName = "Mobile Automation Execution";
            spark.Config.Theme = AventStack.ExtentReports.Reporter.Config.Theme.Dark;

            extent = new ExtentReports();
            extent.AttachReporter(spark);

            extent.AddSystemInfo("Framework", "Appium C#");
            extent.AddSystemInfo("Automation", "NUnit");
            extent.AddSystemInfo("Platform", "Android");
        }

        public static void CreateTest(string testName)
        {
            Test = extent.CreateTest(testName);
        }

        public static void Flush()
        {
            extent.Flush();
        }
    }
}