using NUnit.Framework;
using ECommerceApp.Core;

namespace ECommerceApp.Tests.UnitTests;

[TestFixture]
public class OrderGrayBoxTests
{
    [Test]
    public void CreateOrder_WhenCartIsEmpty_ShouldReturnFalse()
    {
        var cart = new Cart();
        var orderService = new OrderService();

        bool result = orderService.CreateOrder(cart);

        Assert.That(result, Is.False);
    }

    [Test]
    public void CreateOrder_WhenCartHasProduct_ShouldReturnTrue()
    {
        var cart = new Cart();
        var orderService = new OrderService();
        var product = new Product(1, "Laptop", 25000, 5);

        cart.AddProduct(product, 1);
        bool result = orderService.CreateOrder(cart);

        Assert.That(result, Is.True);
    }

    [Test]
    public void Pay_WhenAmountIsPositive_ShouldReturnTrue()
    {
        var orderService = new OrderService();

        bool result = orderService.Pay(25000);

        Assert.That(result, Is.True);
    }

    [Test]
    public void Pay_WhenAmountIsNegative_ShouldReturnFalse()
    {
        var orderService = new OrderService();

        bool result = orderService.Pay(-50);

        Assert.That(result, Is.False);
    }

    [Test]
    public void GetOrderStatus_WhenPaymentIsSuccessful_ShouldReturnPaid()
    {
        var orderService = new OrderService();

        string status = orderService.GetOrderStatus(true);

        Assert.That(status, Is.EqualTo("Paid"));
    }
}
