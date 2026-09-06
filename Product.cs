using System.Runtime.InteropServices;
using Microsoft.VisualBasic;
class Product
{
    public string Name { get; private set; }
    public double Price { get; private set; }
    public int Stock { get; private set; }

    public Product(string name, double price, int stock)
    {
        this.Name = name;
        if (price > 0) this.Price = price;
        else throw new Exception("Price should be bigger than 0.");
        if (stock > 0) this.Stock = stock;
        else throw new Exception("Stock should be bigger than 0.");
    }

    public void SetPrice(double p)
    {
        if (p > 0) Price = p;
        else throw new Exception("Price should be bigger than 0.");
    }

    public void AddStock(int a)
    {
        if (a > 0)
        {
            Stock += a;
        }
        else throw new Exception("Number should be bigger than 0.");
    }
    public void RemoveStock(int s)
    {
        if (s > 0 && s <= Stock)
        {
            Stock -= s;
        }
        else throw new Exception("Number should be bigger than 0 and smaller than current stock number.");

    }

    public override string ToString()
    {
        return $"Name: {Name}, Price: {Price}, Stock: {Stock}";
    }


    public virtual void Discount()
    {

    }

}