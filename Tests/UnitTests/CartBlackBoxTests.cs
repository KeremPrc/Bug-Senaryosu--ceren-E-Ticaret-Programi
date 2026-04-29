using NUnit.Framework;
using ECommerceApp.Core;

namespace ECommerceApp.Tests.UnitTests;

[TestFixture]
public class CartBlackBoxTests
{
    [Test]
    public void AddProduct_WhenQuantityGreaterThanStock_ShouldThrowException()
    {
        var cart = new Cart();
        var product = new Product(1, "Phone", 15000, 2);

        Assert.Throws<InvalidOperationException>(() => cart.AddProduct(product, 5));
    }

    [Test]
    public void GetTotalPrice_WhenCartHasMultipleProducts_ShouldReturnCorrectTotal()
    {
        var cart = new Cart();
        var product1 = new Product(1, "Mouse", 500, 10);
        var product2 = new Product(2, "Keyboard", 1000, 10);

        cart.AddProduct(product1, 1);
        cart.AddProduct(product2, 1);

        decimal total = cart.GetTotalPrice();

        Assert.That(total, Is.EqualTo(1500));
    }

    [Test]
    public void RemoveProduct_WhenProductExists_ShouldRemoveProductFromCart()
    {
        var cart = new Cart();
        var product = new Product(1, "Headset", 1200, 5);

        cart.AddProduct(product, 1);
        cart.RemoveProduct(1);

        Assert.That(cart.Products.Count, Is.EqualTo(0));
    }

    [Test]
    public void GetTotalPrice_WhenCartIsEmpty_ShouldReturnZero()
    {
        var cart = new Cart();

        decimal total = cart.GetTotalPrice();

        Assert.That(total, Is.EqualTo(0));
    }
}
