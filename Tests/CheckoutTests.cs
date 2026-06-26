using AppiumCSharpFramework.Base;
using AppiumCSharpFramework.TestData;
using NUnit.Framework;

namespace AppiumCSharpFramework.Tests
{
    [TestFixture]
    [NonParallelizable]
    public class CheckoutTests : BaseTest
    {
        [SetUp]
        public void TestSetup()
        {
            loginPage.EnsureLoggedOut();
            loginPage.OpenLoginScreen();

            loginPage.Login(
                LoginTestData.ValidUsername,
                LoginTestData.ValidPassword);

            productsPage.OpenProduct(ProductTestData.Backpack);
            productsPage.AddProductToCart();

            productsPage.NavigateBackToProducts();

            productsPage.OpenCart();

            cartPage.TapProceedToCheckout();
        }

        [Test]
        public void VerifyUserCanEnterShippingAddress()
        {
            shippingAddressPage.EnterShippingAddress(
                CheckoutTestData.FullName,
                CheckoutTestData.AddressLine1,
                CheckoutTestData.AddressLine2,
                CheckoutTestData.City,
                CheckoutTestData.StateRegion,
                CheckoutTestData.ZipCode,
                CheckoutTestData.Country);

            Assert.That(
                shippingAddressPage.GetFullName(),
                Is.EqualTo(CheckoutTestData.FullName));
        }

        [Test]
        public void VerifyUserCanProceedToPaymentPage()
        {
            shippingAddressPage.EnterShippingAddress(
                CheckoutTestData.FullName,
                CheckoutTestData.AddressLine1,
                CheckoutTestData.AddressLine2,
                CheckoutTestData.City,
                CheckoutTestData.StateRegion,
                CheckoutTestData.ZipCode,
                CheckoutTestData.Country);

            shippingAddressPage.TapToPayment();

            Assert.That(
                paymentMethodPage.IsPaymentMethodPageDisplayed(),
                Is.True);
        }

        [Test]
        public void VerifyUserCanEnterPaymentDetails()
        {
            shippingAddressPage.EnterShippingAddress(
                CheckoutTestData.FullName,
                CheckoutTestData.AddressLine1,
                CheckoutTestData.AddressLine2,
                CheckoutTestData.City,
                CheckoutTestData.StateRegion,
                CheckoutTestData.ZipCode,
                CheckoutTestData.Country);

            shippingAddressPage.TapToPayment();

            paymentMethodPage.EnterPaymentDetails(
                CheckoutTestData.CardHolderName,
                CheckoutTestData.CardNumber,
                CheckoutTestData.ExpirationDate,
                CheckoutTestData.SecurityCode);

            Assert.That(
                paymentMethodPage.GetCardNumber(),
                Is.Not.Empty);
        }

        [Test]
        public void VerifyUserCanProceedToReviewOrderPage()
        {
            shippingAddressPage.EnterShippingAddress(
                CheckoutTestData.FullName,
                CheckoutTestData.AddressLine1,
                CheckoutTestData.AddressLine2,
                CheckoutTestData.City,
                CheckoutTestData.StateRegion,
                CheckoutTestData.ZipCode,
                CheckoutTestData.Country);

            shippingAddressPage.TapToPayment();

            paymentMethodPage.EnterPaymentDetails(
                CheckoutTestData.CardHolderName,
                CheckoutTestData.CardNumber,
                CheckoutTestData.ExpirationDate,
                CheckoutTestData.SecurityCode);

            paymentMethodPage.TapReviewOrder();

            Assert.That(
                reviewOrderPage.IsReviewOrderPageDisplayed(),
                Is.True);
        }

        [Test]
        public void VerifyReviewOrderPageDisplaysCorrectInformation()
        {
            shippingAddressPage.EnterShippingAddress(
                CheckoutTestData.FullName,
                CheckoutTestData.AddressLine1,
                CheckoutTestData.AddressLine2,
                CheckoutTestData.City,
                CheckoutTestData.StateRegion,
                CheckoutTestData.ZipCode,
                CheckoutTestData.Country);

            shippingAddressPage.TapToPayment();

            paymentMethodPage.EnterPaymentDetails(
                CheckoutTestData.CardHolderName,
                CheckoutTestData.CardNumber,
                CheckoutTestData.ExpirationDate,
                CheckoutTestData.SecurityCode);

            paymentMethodPage.TapReviewOrder();

            Assert.That(
                reviewOrderPage.IsPlaceOrderButtonDisplayed(),
                Is.True);

            Assert.That(
                reviewOrderPage.IsDeliveryAddressDisplayed(),
                Is.True);
        }

        [Test]
        public void VerifyUserCanPlaceOrder()
        {
            shippingAddressPage.EnterShippingAddress(
                CheckoutTestData.FullName,
                CheckoutTestData.AddressLine1,
                CheckoutTestData.AddressLine2,
                CheckoutTestData.City,
                CheckoutTestData.StateRegion,
                CheckoutTestData.ZipCode,
                CheckoutTestData.Country);

            shippingAddressPage.TapToPayment();

            paymentMethodPage.EnterPaymentDetails(
                CheckoutTestData.CardHolderName,
                CheckoutTestData.CardNumber,
                CheckoutTestData.ExpirationDate,
                CheckoutTestData.SecurityCode);

            paymentMethodPage.TapReviewOrder();

            reviewOrderPage.TapPlaceOrder();

            Assert.That(
                checkoutCompletePage.IsCheckoutCompletePageDisplayed(),
                Is.True);
        }

        [Test]
        public void VerifyCheckoutCompletePageIsDisplayed()
        {
            shippingAddressPage.EnterShippingAddress(
                CheckoutTestData.FullName,
                CheckoutTestData.AddressLine1,
                CheckoutTestData.AddressLine2,
                CheckoutTestData.City,
                CheckoutTestData.StateRegion,
                CheckoutTestData.ZipCode,
                CheckoutTestData.Country);

            shippingAddressPage.TapToPayment();

            paymentMethodPage.EnterPaymentDetails(
                CheckoutTestData.CardHolderName,
                CheckoutTestData.CardNumber,
                CheckoutTestData.ExpirationDate,
                CheckoutTestData.SecurityCode);

            paymentMethodPage.TapReviewOrder();

            reviewOrderPage.TapPlaceOrder();

            Assert.That(
                checkoutCompletePage.IsThankYouMessageDisplayed(),
                Is.True);

            Assert.That(
                checkoutCompletePage.IsContinueShoppingButtonDisplayed(),
                Is.True);
        }

        [Test]
        public void VerifyUserCanContinueShoppingAfterOrderCompletion()
        {
            shippingAddressPage.EnterShippingAddress(
                CheckoutTestData.FullName,
                CheckoutTestData.AddressLine1,
                CheckoutTestData.AddressLine2,
                CheckoutTestData.City,
                CheckoutTestData.StateRegion,
                CheckoutTestData.ZipCode,
                CheckoutTestData.Country);

            shippingAddressPage.TapToPayment();

            paymentMethodPage.EnterPaymentDetails(
                CheckoutTestData.CardHolderName,
                CheckoutTestData.CardNumber,
                CheckoutTestData.ExpirationDate,
                CheckoutTestData.SecurityCode);

            paymentMethodPage.TapReviewOrder();

            reviewOrderPage.TapPlaceOrder();

            checkoutCompletePage.TapContinueShopping();

            Assert.That(
                productsPage.IsProductsPageDisplayed(),
                Is.True);
        }
    }
}