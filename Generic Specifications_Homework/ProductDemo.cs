using GenericSpecifications_Homework;
using System;

namespace GenericSpecifications_Homework
{
    public static class ProductDemo
    {
        public static void Run()
        {
            var products = new Product[]
            {
                new Product("Keyboard", "Electronics", 80m, 3),
                new Product("Monitor", "Electronics", 95m, 8),
                new Product("Mouse", "Electronics", 110m, 0),
                new Product("Laptop", "Electronics", 1200m, 5)
            };

            ISpecification<Product> inStock = ISpecification.Create<Product>(p => p.Stock > 0);
            ISpecification<Product> outOfStock = ISpecification.Create<Product>(p => p.Stock == 0);
            ISpecification<Product> electronics = ISpecification.Create<Product>(p => p.Category == "Electronics");
            ISpecification<Product> affordable = new PropertyInRangeSpecification<Product, decimal>(p => p.Price, 0m, 100m);
            ISpecification<Product> premiumPrice = new PropertyInRangeSpecification<Product, decimal>(p => p.Price, 500m, decimal.MaxValue);

            ISpecification<Product> promoEligible = ISpecification.AllOf(inStock, electronics, affordable);
            ISpecification<Product> restockCandidates = outOfStock.And(electronics);
            ISpecification<Product> premiumElectronics = electronics.And(premiumPrice);
            ISpecification<Product> affordableElectronics = electronics.And(affordable);

            Console.WriteLine("-- E-commerce product filtering");

            Console.WriteLine("Promo eligible:");
            foreach (var p in products.Where(promoEligible))
            {
                Console.WriteLine($"- {p.Name} (${p.Price}, stock={p.Stock})");
            }

            Console.WriteLine("Restock candidates:");
            foreach (var p in products.Where(restockCandidates))
            {
                Console.WriteLine($"- {p.Name} (stock={p.Stock})");
            }

            var firstPremium = products.FirstOrDefault(premiumElectronics);
            Console.WriteLine("Premium electronics (first match):");
            if (firstPremium != null)
            {
                Console.WriteLine($"- {firstPremium.Name} (${firstPremium.Price})");
            }

            int affordableCount = products.Count(affordableElectronics);
            Console.WriteLine($"Affordable electronics count: {affordableCount}");
        }
    }
}