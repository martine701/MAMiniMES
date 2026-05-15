using System;

namespace MAMiniMES.Models
{
    public enum EquipmentStatus
    {
        Running,
        Idle,
        Setup,
        Maintenance,
        Breakdown
    }

    public class WorkCenter
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public EquipmentStatus Status { get; set; }
        public string CurrentOperator { get; set; }
        public string CurrentOrder { get; set; }
        public DateTime? LastStatusChange { get; set; }
        
        // OEE (Overall Equipment Effectiveness) metrics
        public double Availability { get; set; } // % of planned production time
        public double Performance { get; set; }  // % of ideal cycle time
        public double Quality { get; set; }      // % of good parts
        public double OEE => (Availability * Performance * Quality) / 10000; // All in %
    }
}
