using System.Collections.Generic;
using System.Linq;

namespace ECommerceApp.Core;

public class Cart
{
    private readonly List<Product> _products = new();
    public IReadOnlyList<Product> Products => _products;

    public void AddProduct(Product product, int quantity)
    {
        // BUG 1: quantity <= 0 kontrolü yoktur.
        // Normalde sıfır veya negatif adet için ArgumentException fırlatılmalıdır.

        // BUG 2: stok kontrolü yoktur.
        // Normalde quantity > product.Stock durumunda InvalidOperationException fırlatılmalıdır.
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
        // BUG 3: Sepetteki tüm ürünlerin toplamı yerine sadece ilk ürünün fiyatını döndürür.
        if (_products.Count == 0)
            return 0;

        return _products.First().Price;
    }

    public void Clear()
    {
        _products.Clear();
    }
}
