class OrderProcessor
{
    private INotificationService notification;
    private InvoiceService invoiceService;

    public OrderProcessor(INotificationService notificationService, InvoiceService invoiceService)
    {
        notification = notificationService;
        this.invoiceService = invoiceService;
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

    public void PlaceOrder(Product p, int quantity)
    {
        if (CheckStock(p, quantity))
        {
            double price = CalculateTotalPrice(p, quantity);
            RemoveStock(p, quantity);
            Console.WriteLine(invoiceService.CreateInvoice());
            p.Discount();
            Console.WriteLine($"Total Price: {price}");
            notification.SendOrderConfirmation("Order is placed.");

        }
        else
        {
            Console.WriteLine("Insufficient stock.");
        }
    }
}