class NotificationService : INotificationService
{
    public void SendOrderConfirmation(string message)
    {
        Console.WriteLine(message);
    }
}