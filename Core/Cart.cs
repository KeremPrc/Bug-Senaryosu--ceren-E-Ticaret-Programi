using System;
using System.Collections.Generic;
using System.Linq;

namespace ECommerceApp.Core;

public class Cart
{
    private readonly List<Product> _products = new();

    public IReadOnlyList<Product> Products => _products;

    public void AddProduct(Product product, int quantity)
    {
        if (product == null)
            throw new ArgumentNullException(nameof(product));

        if (quantity <= 0)
            throw new ArgumentException("Ürün adedi sıfır veya negatif olamaz.", nameof(quantity));

        if (quantity > product.Stock)
            throw new InvalidOperationException("Sepete eklenmek istenen ürün adedi stok miktarından fazla olamaz.");

        for (int i = 0; i < quantity; i++)
        {
            _products.Add(product);
        }
    }

    public void RemoveProduct(int productId)
    {
        var product = _products.FirstOrDefault(p => p.Id == productId);

        if (product != null)
        {
            _products.Remove(product);
        }
    }

    public decimal GetTotalPrice()
    {
        return _products.Sum(p => p.Price);
    }

    public void Clear()
    {
        _products.Clear();
    }
}
