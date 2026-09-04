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
catch(Exception e)
{
    Console.WriteLine(e);
}
Console.WriteLine(product1.Stock);


OrderProcessor orderprocessor1 = new OrderProcessor();

orderprocessor1.PlaceOrder(product1, 1000);
orderprocessor1.PlaceOrder(product2, 10);