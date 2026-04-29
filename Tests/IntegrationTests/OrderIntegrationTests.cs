using NUnit.Framework;
using ECommerceApp.Core;

namespace ECommerceApp.Tests.IntegrationTests;

[TestFixture]
public class OrderIntegrationTests
{
    [Test]
    public void FullOrderProcess_WhenValidCartAndPayment_ShouldCompleteSuccessfully()
    {
        var cart = new Cart();
        var orderService = new OrderService();
        var product1 = new Product(1, "Laptop", 25000, 5);
        var product2 = new Product(2, "Mouse", 500, 20);

        cart.AddProduct(product1, 1);
        cart.AddProduct(product2, 2);
        decimal totalPrice = cart.GetTotalPrice();
        bool orderCreated = orderService.CreateOrder(cart);
        bool paymentResult = orderService.Pay(totalPrice);
        string orderStatus = orderService.GetOrderStatus(paymentResult);

        Assert.That(cart.Products.Count, Is.EqualTo(3));
        Assert.That(totalPrice, Is.EqualTo(26000));
        Assert.That(orderCreated, Is.True);
        Assert.That(paymentResult, Is.True);
        Assert.That(orderStatus, Is.EqualTo("Paid"));
    }

    [Test]
    public void FullOrderProcess_WhenCartIsEmpty_ShouldNotCreateOrder()
    {
        var cart = new Cart();
        var orderService = new OrderService();

        bool orderCreated = orderService.CreateOrder(cart);

        Assert.That(orderCreated, Is.False);
    }

    [Test]
    public void FullOrderProcess_WhenPaymentAmountIsNegative_ShouldFailPayment()
    {
        var orderService = new OrderService();

        bool paymentResult = orderService.Pay(-200);

        Assert.That(paymentResult, Is.False);
    }
}
