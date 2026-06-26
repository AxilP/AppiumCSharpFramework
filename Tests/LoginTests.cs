using AppiumCSharpFramework.Base;
using AppiumCSharpFramework.Pages;
using AppiumCSharpFramework.TestData;
using NUnit.Framework;

namespace AppiumCSharpFramework.Tests
{
    [TestFixture]
    [NonParallelizable]
    public class LoginTests : BaseTest
    {

        [SetUp]
        public void TestSetup()
        {
            loginPage.EnsureLoggedOut();
            loginPage.OpenLoginScreen();
        }
        [Test]
        public void VerifyUserCanLoginWithValidCredentials()
        {
            loginPage.Login(
                LoginTestData.ValidUsername,
                LoginTestData.ValidPassword);

            Assert.That(
                loginPage.IsProductsPageDisplayed(),
                Is.True,
                "Products page is not displayed after successful login.");
        }

        [Test]
        public void VerifyLoginFailsWithInvalidUsername()
        {
            loginPage.Login(
                LoginTestData.InvalidUsername,
                LoginTestData.ValidPassword);

            Assert.That(
                loginPage.IsErrorMessageDisplayed(),
                Is.True);
        }

        [Test]
        public void VerifyLoginFailsWithInvalidPassword()
        {
            loginPage.Login(
                LoginTestData.ValidUsername,
                LoginTestData.InvalidPassword);

            Assert.That(
                loginPage.IsErrorMessageDisplayed(),
                Is.True);
        }

        [Test]
        public void VerifyLoginFailsWithInvalidCredentials()
        {
            loginPage.Login(
                LoginTestData.InvalidUsername,
                LoginTestData.InvalidPassword);

            Assert.That(
                loginPage.IsErrorMessageDisplayed(),
                Is.True);
        }

        [Test]
        public void VerifyLoginFailsWithEmptyUsername()
        {
            loginPage.Login(
                string.Empty,
                LoginTestData.ValidPassword);

            Assert.That(
                loginPage.IsErrorMessageDisplayed(),
                Is.True);
        }

        [Test]
        public void VerifyLoginFailsWithEmptyPassword()
        {
            loginPage.Login(
                LoginTestData.ValidUsername,
                string.Empty);

            Assert.That(
                loginPage.IsErrorMessageDisplayed(),
                Is.True);
        }

        [Test]
        public void VerifyLoginFailsWithEmptyCredentials()
        {
            loginPage.Login(
                string.Empty,
                string.Empty);

            Assert.That(
                loginPage.IsErrorMessageDisplayed(),
                Is.True);
        }

        [Test]
        public void VerifyPasswordFieldIsMasked()
        {
            Assert.That(
                loginPage.IsPasswordMasked(),
                Is.True);
        }

        [Test]
        public void VerifyCancelLogoutKeepsUserLoggedIn()
        {
            loginPage.Login(
                LoginTestData.ValidUsername,
                LoginTestData.ValidPassword);

            loginPage.CancelLogout();

            Assert.That(
                loginPage.IsProductsPageDisplayed(),
                Is.True);
        }

        [Test]
        public void VerifyUserCanLogoutSuccessfully()
        {
            loginPage.Login(
                LoginTestData.ValidUsername,
                LoginTestData.ValidPassword);

            Assert.That(
                loginPage.IsProductsPageDisplayed(),
                Is.True);

            loginPage.Logout();

            Assert.That(
                loginPage.IsLoginPageDisplayed(),
                Is.True);
        }
    }

}
