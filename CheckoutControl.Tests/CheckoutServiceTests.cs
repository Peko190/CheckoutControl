using CheckoutControl.Core;
using Moq;
using NUnit.Framework;

namespace CheckoutControl.Tests;

[TestFixture]
public class CheckoutServiceTests
{

     // Един примерен тест. НЕ го изтривайте.
    [Test]
    public void IsFreeDelivery_Amount150_ReturnsTrue()
    {
        // Arrange
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        // Act
        bool actual = checkout.IsFreeDelivery(150m);

        // Assert
        Assert.That(actual, Is.True);
    }

    [TestCase(99, false)]
    [TestCase(100, true)]
    [TestCase(101, true)]

    public void isFreeDelivery(decimal amount, bool expected)
    {
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);


        bool actual = checkout.IsFreeDelivery(amount);

        
        Assert.That(actual, Is.EqualTo(expected));
    }
    // 2) Assert.Throws при отрицателна сума
    [Test]
    public void IsFreeDelivery_NegativeAmount_ThrowsArgumentOutOfRangeException()
    {
        
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        
        Assert.Throws<ArgumentOutOfRangeException>(
            () => checkout.IsFreeDelivery(-1m));
    }
    // 3) Setup / Returns + Assert.That за промокод SAVE10
    // 4) Verify / Times.Once за SAVE10
    [Test]
    public void CalculateFinalPrice_Save10_CallsGetDiscountOnce()
    {
        var discountMock = new Mock<IDiscountService>();

        discountMock
            .Setup(x => x.GetDiscount("SAVE10"))
            .Returns(10m);

        var checkout = new CheckoutService(discountMock.Object);

        decimal actual = checkout.CalculateFinalPrice(80m, "SAVE10");

        Assert.That(actual, Is.EqualTo(70m));

        discountMock.Verify(
            x => x.GetDiscount("SAVE10"),
            Times.Once());
    }
    

    // 5) Verify / Times.Never за празен промокод
    [Test]
    public void CalculateFinalPrice_EmptyPromoCode_DoesNotCallGetDiscount()
    {
        var discountMock = new Mock<IDiscountService>();
        var checkout = new CheckoutService(discountMock.Object);

        decimal actual = checkout.CalculateFinalPrice(80m, "");

        Assert.That(actual, Is.EqualTo(80m));

        discountMock.Verify(
            x => x.GetDiscount(It.IsAny<string>()),
            Times.Never());

    }
}

