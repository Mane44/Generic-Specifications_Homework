using System;

namespace GenericSpecifications_Homework
{
    public enum Zone
    {
        Local,
        Regional,
        International
    }

    public class ShipmentOrder
    {
        public string Id { get; }
        public double WeightKg { get; }
        public bool IsFragile { get; }
        public bool IsExpress { get; }
        public Zone Zone { get; }

        public ShipmentOrder(string id, double weightKg, bool isFragile, bool isExpress, Zone zone)
        {
            Id = id;
            WeightKg = weightKg;
            IsFragile = isFragile;
            IsExpress = isExpress;
            Zone = zone;
        }
    }
}