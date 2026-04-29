namespace ECommerceApp.Core;

public class OrderService
{
    public bool CreateOrder(Cart cart)
    {
        // BUG 4: Sepet boş olsa bile sipariş oluşturur.
        // Normalde cart null veya cart.Products.Count == 0 ise false dönmelidir.
        return true;
    }

    public bool Pay(decimal amount)
    {
        // BUG 5: Bazı negatif ödeme tutarlarını kabul eder.
        // Normalde amount <= 0 ise false dönmelidir.
        if (amount < -100)
            return false;

        return true;
    }

    public string GetOrderStatus(bool isPaid)
    {
        return isPaid ? "Paid" : "Pending";
    }
}
