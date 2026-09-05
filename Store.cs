class Store
{
    List<Product> products = new List<Product>();

    public void AddProduct(Product product)
    {
        products.Add(product);
    }

    public void ListProducts()
    {
        foreach (Product p in products)
        {
            Console.WriteLine(p);
        }
    }
}