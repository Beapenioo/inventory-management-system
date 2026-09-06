using System.Linq.Expressions;

Product product1 = new Product("A", 200.0, 15);

Product product2 = new Product("B", 300.50, 90);

Console.WriteLine(product1.ToString());
Console.WriteLine(product2.ToString());


try
{
    product1.SetPrice(-50);
}
catch (Exception e)
{
    Console.WriteLine(e);
}

product1.AddStock(10);
Console.WriteLine(product1.Stock);

try
{
    product1.RemoveStock(100000);
}
catch (Exception e)
{
    Console.WriteLine(e);
}
Console.WriteLine(product1.Stock);

NotificationService nw = new NotificationService();
InvoiceService invoiceService = new InvoiceService();
OrderProcessor orderprocessor1 = new OrderProcessor(nw, invoiceService);

orderprocessor1.PlaceOrder(product1, 1000);
orderprocessor1.PlaceOrder(product2, 10);


Product product3 = new PerishableProduct("C", 250.0, 25, new DateTime(2027, 10, 12));

Product product4 = new ElectronicProduct("D", 500.50, 30, 6);

List<Product> products = new List<Product>();
products.Add(product3);
products.Add(product4);

foreach (Product p in products)
{
    Console.WriteLine(p.ToString());
}

Store store = new Store();
store.AddProduct(product3);
store.AddProduct(product4);
store.ListProducts();

