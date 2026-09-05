class PerishableProduct : Product
{
    public string? ExpiryDate { get; set; }
    public PerishableProduct(string name, double price, int stock, string expiryDate) : base(name, price, stock)
    {
        ExpiryDate = expiryDate;
    }

    public override string ToString()
    {
        return $"Name: {Name}, Price: {Price}, Stock: {Stock}, Date: {ExpiryDate}";
    }
}