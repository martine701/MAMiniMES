namespace MAMiniMES.Models
{
    public class MaterialConsumption
    {
        public int Id { get; set; }
        public string MaterialCode { get; set; }
        public string MaterialName { get; set; }
        public double QuantityRequired { get; set; }
        public double QuantityConsumed { get; set; }
        public string Unit { get; set; }
        public string BatchNumber { get; set; }
        public int ProductionOrderId { get; set; }

        public double ConsumptionPercentage => QuantityRequired > 0 ? QuantityConsumed / QuantityRequired : 0;
        public double RemainingPercentage => 100 - (ConsumptionPercentage * 100);
        public bool IsLowStock => RemainingPercentage < 20;
    }
}
