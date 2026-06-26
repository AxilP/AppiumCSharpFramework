using AppiumCSharpFramework.Base;
using AppiumCSharpFramework.TestData;
using NUnit.Framework;

namespace AppiumCSharpFramework.Tests
{
    [TestFixture]
    [NonParallelizable]
    public class CartTests : BaseTest
    {
        [SetUp]
        public void TestSetup()
        {
            loginPage.EnsureLoggedIn(LoginTestData.ValidUsername,LoginTestData.ValidPassword);

            Assert.That(loginPage.IsProductsPageDisplayed(),Is.True,"Products page is not displayed.");
        }

        [Test]
        public void VerifyUserCanOpenCartPage()
        {
            productsPage.OpenCart();

            Assert.That(cartPage.IsCartPageDisplayed(),Is.True);
        }

        [Test]
        public void VerifyCartContainsAddedProducts()
        {
            productsPage.OpenCart();

            Assert.That(cartPage.GetCartItemsCount(),Is.GreaterThan(0));
        }

        [Test]
        public void VerifyUserCanIncreaseProductQuantity()
        {
            productsPage.OpenCart();

            int initialQuantity = cartPage.GetQuantity();

            cartPage.TapIncreaseQuantity();

            int updatedQuantity = cartPage.GetQuantity();

            Assert.That(updatedQuantity,Is.EqualTo(initialQuantity + 1));
        }

        [Test]
        public void VerifyUserCanDecreaseProductQuantity()
        {
            productsPage.OpenCart();

            cartPage.TapIncreaseQuantity();

            int quantityBeforeDecrease = cartPage.GetQuantity();

            cartPage.TapDecreaseQuantity();

            int quantityAfterDecrease = cartPage.GetQuantity();

            Assert.That(quantityAfterDecrease,Is.EqualTo(quantityBeforeDecrease - 1));
        }

        [Test]
        public void VerifyUserCanRemoveProductFromCart()
        {
            productsPage.OpenCart();

            int initialCount = cartPage.GetCartItemsCount();

            cartPage.TapRemoveItem();

            Assert.That(cartPage.GetCartItemsCount(),Is.LessThan(initialCount));
        }

        [Test]
        public void VerifyCartTotalUpdatesAfterQuantityIncrease()
        {
            productsPage.OpenCart();

            string initialTotal = cartPage.GetTotalPrice();

            cartPage.TapIncreaseQuantity();

            string updatedTotal = cartPage.GetTotalPrice();

            Assert.That(updatedTotal,Is.Not.EqualTo(initialTotal));
        }

        [Test]
        public void VerifyCartTotalUpdatesAfterQuantityDecrease()
        {
            productsPage.OpenCart();

            cartPage.TapIncreaseQuantity();

            string totalBeforeDecrease = cartPage.GetTotalPrice();

            cartPage.TapDecreaseQuantity();

            string totalAfterDecrease = cartPage.GetTotalPrice();

            Assert.That(totalAfterDecrease,Is.Not.EqualTo(totalBeforeDecrease));
        }

        [Test]
        public void VerifyCartTotalUpdatesAfterProductRemoval()
        {
            productsPage.OpenCart();

            string initialTotal = cartPage.GetTotalPrice();

            cartPage.TapRemoveItem();

            string updatedTotal = cartPage.GetTotalPrice();

            Assert.That(updatedTotal,Is.Not.EqualTo(initialTotal));
        }

        // [Test]
        // public void VerifyUserCanProceedToCheckout()
        // {
        //     productsPage.OpenCart();

        //     cartPage.TapProceedToCheckout();

        //     Assert.That(checkoutPage.IsCheckoutPageDisplayed(),Is.True);
        // }

        [Test]
        public void VerifyMultipleProductsAreDisplayedInCart()
        {
            productsPage.OpenCart();

            Assert.That(cartPage.GetCartItemsCount(),Is.GreaterThanOrEqualTo(2));
        }
    }
}





