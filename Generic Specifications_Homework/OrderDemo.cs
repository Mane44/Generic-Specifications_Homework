using GenericSpecifications_Homework;
using System;

namespace GenericSpecifications_Homework
{
    public static class OrderDemo
    {
        public static void Run()
        {
            var orders = new ShipmentOrder[]
            {
                new ShipmentOrder("O-100", 1.2, false, false, Zone.Local),
                new ShipmentOrder("O-101", 18.5, false, true, Zone.Local),
                new ShipmentOrder("O-102", 0.8, true, false, Zone.International),
                new ShipmentOrder("O-103", 25, true, true, Zone.International),
                new ShipmentOrder("O-104", 4.5, false, false, Zone.Regional),
            };

            ISpecification<ShipmentOrder> isFragile = ISpecification.Create<ShipmentOrder>(o => o.IsFragile);
            ISpecification<ShipmentOrder> isExpress = ISpecification.Create<ShipmentOrder>(o => o.IsExpress);
            ISpecification<ShipmentOrder> isHeavy = ISpecification.Create<ShipmentOrder>(o => o.WeightKg >= 15);
            ISpecification<ShipmentOrder> isLight = new PropertyInRangeSpecification<ShipmentOrder, double>(o => o.WeightKg, 0, 10);
            ISpecification<ShipmentOrder> isDomestic = ISpecification.Create<ShipmentOrder>(o => o.Zone == Zone.Local || o.Zone == Zone.Regional);

            ISpecification<ShipmentOrder> airExpress = isExpress.And(isFragile.Not()).And(isLight);
            ISpecification<ShipmentOrder> freight = isHeavy.Or(isFragile);
            ISpecification<ShipmentOrder> standard = isDomestic;

            Console.WriteLine("-- Order fulfillment routing");

            foreach (var order in orders)
            {
                string route;
                if (airExpress.IsSatisfiedBy(order))
                {
                    route = "AIR EXPRESS";
                }
                else if (freight.IsSatisfiedBy(order))
                {
                    route = "FREIGHT";
                }
                else if (standard.IsSatisfiedBy(order))
                {
                    route = "STANDARD";
                }
                else
                {
                    route = "CUSTOM";
                }

                Console.WriteLine($"{order.Id}: {order.WeightKg}kg, fragile={order.IsFragile}, express={order.IsExpress}, zone={order.Zone} -> {route}");
            }
        }
    }
}