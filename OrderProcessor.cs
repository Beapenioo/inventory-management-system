class OrderProcessor
{
    private INotificationService notification;
    public OrderProcessor(INotificationService notificationService)
    {
        notification = notificationService;
    }
    private bool CheckStock(Product product, int amount)
    {
        if (product.Stock >= amount) return true;
        else return false;
    }

    private double CalculateTotalPrice(Product p, int quantity)
    {
        return p.Price * quantity;
    }

    private void RemoveStock(Product p, int quantity)
    {
        p.RemoveStock(quantity);
    }

    private string CreateInvoice()
    {
        return "Invoice is created.";
    }

    public void PlaceOrder(Product p, int quantity)
    {
        if (CheckStock(p, quantity))
        {
            double price = CalculateTotalPrice(p, quantity);
            RemoveStock(p, quantity);
            Console.WriteLine(CreateInvoice());
            Console.WriteLine($"Total Price: {price}");

            notification.SendOrderConfirmation("Order is placed.");

        }
        else
        {
            Console.WriteLine("Insufficient stock.");
        }
    }
}