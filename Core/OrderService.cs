namespace ECommerceApp.Core;

public class OrderService
{
    public bool CreateOrder(Cart cart)
    {
        if (cart == null)
            return false;

        if (cart.Products.Count == 0)
            return false;

        return true;
    }

    public bool Pay(decimal amount)
    {
        if (amount <= 0)
            return false;

        return true;
    }

    public string GetOrderStatus(bool isPaid)
    {
        return isPaid ? "Paid" : "Pending";
    }
}
