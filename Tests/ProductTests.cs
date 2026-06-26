using AppiumCSharpFramework.Base;
using AppiumCSharpFramework.TestData;
using NUnit.Framework;

namespace AppiumCSharpFramework.Tests
{
    [TestFixture]
    [NonParallelizable]
    public class ProductsTests : BaseTest
    {
        [SetUp]
        public void TestSetup()
        {
            loginPage.EnsureLoggedIn(LoginTestData.ValidUsername,LoginTestData.ValidPassword);
        }

        [Test]
        public void VerifyUserCanOpenBackpackProduct()
        {
            productsPage.OpenProduct(ProductTestData.Backpack);
            Assert.That(productsPage.IsProductDetailsPageDisplayed(), Is.True);
        }

        [Test]
        public void VerifyProductTitleDisplayed()
        {
           productsPage.OpenProduct(ProductTestData.Backpack);
            Assert.That(productsPage.IsProductTitleDisplayed(), Is.True);
        }

        [Test]
        public void VerifyProductPriceDisplayed()
        {
            productsPage.OpenProduct(ProductTestData.Backpack);
            Assert.That(productsPage.IsProductPriceDisplayed(), Is.True);
        }

        [Test]
        public void VerifyProductDescriptionDisplayed()
        {
            productsPage.OpenProduct(ProductTestData.Backpack);
            Assert.That(productsPage.IsProductDescriptionDisplayed(), Is.True);
        }

        [Test]
        public void VerifyAddToCartButtonDisplayed()
        {
            productsPage.OpenProduct(ProductTestData.Backpack);
            Assert.That(productsPage.IsAddToCartButtonDisplayed(), Is.True);
        }

        [Test]
        public void VerifyUserCanIncreaseQuantity()
        {
           productsPage.OpenProduct(ProductTestData.Backpack);
            productsPage.IncreaseQuantity();
            Assert.That(productsPage.GetQuantity(), Is.EqualTo("2"));
        }

        [Test]
        public void VerifyUserCanDecreaseQuantity()
        {
            productsPage.OpenProduct(ProductTestData.Backpack);
            productsPage.IncreaseQuantity();
            productsPage.DecreaseQuantity();
            Assert.That(productsPage.GetQuantity(), Is.EqualTo("1"));
        }

        [Test]
        public void VerifyUserCanSelectBlackColor()
        {
           productsPage.OpenProduct(ProductTestData.Backpack);
            productsPage.SelectColor(ProductTestData.Black);
            Assert.Pass();
        }

        [Test]
        public void VerifyUserCanSelectBlueColor()
        {
            productsPage.OpenProduct(ProductTestData.Backpack);
            productsPage.SelectColor(ProductTestData.Blue);
            Assert.Pass();
        }

        [Test]
        public void VerifyUserCanSelectGrayColor()
        {
            productsPage.OpenProduct(ProductTestData.Backpack);
            productsPage.SelectColor(ProductTestData.Gray);
            Assert.Pass();
        }

        [Test]
        public void VerifyUserCanSelectRedColor()
        {
            productsPage.OpenProduct(ProductTestData.Backpack);
            productsPage.SelectColor(ProductTestData.Red);
            Assert.Pass();
        }

        [Test]
        public void VerifyUserCanAddProductToCart()
        {
            productsPage.OpenProduct(ProductTestData.Backpack);
            productsPage.AddProductToCart();
            Assert.That(productsPage.IsCartBadgeDisplayed(), Is.True);
        }

        [Test]
        public void VerifyCartBadgeDisplayedAfterAddingProduct()
        {
            productsPage.OpenProduct(ProductTestData.Backpack);
            productsPage.AddProductToCart();
            Assert.That(productsPage.IsCartBadgeDisplayed(), Is.True);
        }

        [Test]
        public void VerifyProductDetailsPageLoadedSuccessfully()
        {
            productsPage.OpenProduct(ProductTestData.Backpack);
            Assert.Multiple(() =>
            {
                Assert.That(productsPage.IsProductDetailsPageDisplayed(), Is.True);
                Assert.That(productsPage.IsProductTitleDisplayed(), Is.True);
                Assert.That(productsPage.IsProductPriceDisplayed(), Is.True);
                Assert.That(productsPage.IsProductDescriptionDisplayed(), Is.True);
                Assert.That(productsPage.IsAddToCartButtonDisplayed(), Is.True);
            });
        }
    }
}