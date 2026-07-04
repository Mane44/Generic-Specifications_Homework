using System;

namespace GenericSpecifications_Homework
{
    public class Product
    {
        public string Name { get; }
        public string Category { get; }
        public decimal Price { get; }
        public int Stock { get; }

        public Product(string name, string category, decimal price, int stock)
        {
            Name = name;
            Category = category;
            Price = price;
            Stock = stock;
        }
    }
}