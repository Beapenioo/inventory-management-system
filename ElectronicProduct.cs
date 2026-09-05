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
}
