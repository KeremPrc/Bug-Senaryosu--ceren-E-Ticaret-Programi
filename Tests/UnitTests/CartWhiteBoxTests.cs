using NUnit.Framework;
using ECommerceApp.Core;

namespace ECommerceApp.Tests.UnitTests;

[TestFixture]
public class CartWhiteBoxTests
{
    [Test]
    public void AddProduct_WhenValidProductAndQuantityOne_ShouldAddProductToCart()
    {
        var cart = new Cart();
        var product = new Product(1, "Laptop", 25000, 10);

        cart.AddProduct(product, 1);

        Assert.That(cart.Products.Count, Is.EqualTo(1));
        Assert.That(cart.Products[0].Name, Is.EqualTo("Laptop"));
    }

    [Test]
    public void AddProduct_WhenQuantityTwo_ShouldAddTwoProductsToCart()
    {
        var cart = new Cart();
        var product = new Product(1, "Mouse", 500, 10);

        cart.AddProduct(product, 2);

        Assert.That(cart.Products.Count, Is.EqualTo(2));
    }

    [Test]
    public void AddProduct_WhenQuantityZero_ShouldThrowException()
    {
        var cart = new Cart();
        var product = new Product(1, "Keyboard", 1000, 10);

        Assert.Throws<ArgumentException>(() => cart.AddProduct(product, 0));
    }

    [Test]
    public void AddProduct_WhenQuantityNegative_ShouldThrowException()
    {
        var cart = new Cart();
        var product = new Product(1, "Monitor", 7000, 10);

        Assert.Throws<ArgumentException>(() => cart.AddProduct(product, -3));
    }
}
