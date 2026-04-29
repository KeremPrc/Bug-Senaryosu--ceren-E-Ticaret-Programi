using ECommerceApp.Core;

Console.WriteLine("ECommerceApp demo started.");

var cart = new Cart();
var orderService = new OrderService();

var laptop = new Product(1, "Laptop", 25000, 5);
var mouse = new Product(2, "Mouse", 500, 20);

cart.AddProduct(laptop, 1);
cart.AddProduct(mouse, 2);

Console.WriteLine($"Sepetteki ürün adedi: {cart.Products.Count}");
Console.WriteLine($"Toplam tutar: {cart.GetTotalPrice()} TL");

var orderCreated = orderService.CreateOrder(cart);
var paid = orderService.Pay(cart.GetTotalPrice());
var status = orderService.GetOrderStatus(paid);

Console.WriteLine($"Sipariş oluşturuldu mu? {orderCreated}");
Console.WriteLine($"Ödeme başarılı mı? {paid}");
Console.WriteLine($"Sipariş durumu: {status}");
