class ElectronicProduct : Product
{
    public int WarrantyMonts { get; set; }

    public ElectronicProduct(string name, double price, int stock, int warrantyMonths) : base(name, price, stock)
    {
        WarrantyMonts = warrantyMonths;
    }
    public override string ToString()
    {
        return $"Name: {Name}, Price: {Price}, Stock: {Stock}, Warranty Months: {WarrantyMonts}";
    }

    public override void Discount()
    {
        if (WarrantyMonts < 3)
        {
            Console.WriteLine("There is %50 discount in this product.");
        }
    }
}
