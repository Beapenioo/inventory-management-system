class PerishableProduct : Product
{
    public DateTime ExpiryDate { get; set; }
    public PerishableProduct(string name, double price, int stock, DateTime expiryDate) : base(name, price, stock)
    {
        ExpiryDate = expiryDate;
    }

    public override string ToString()
    {
        return $"Name: {Name}, Price: {Price}, Stock: {Stock}, Date: {ExpiryDate}";
    }

    public override void Discount()
    {
        if ((ExpiryDate - DateTime.Now).TotalDays <= 30)
        {
            Console.WriteLine("There is %50 discount in this product.");
        }
    }
}