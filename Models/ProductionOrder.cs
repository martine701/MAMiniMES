using System;
using System.Collections.Generic;

namespace MAMiniMES.Models
{
    public enum OrderStatus
    {
        Pending,
        InProgress,
        Completed,
        OnHold,
        Cancelled
    }

    public enum Priority
    {
        Low,
        Normal,
        High,
        Urgent
    }



    public class ProductionOrder
    {
        public int Id { get; set; }
        public string OrderNumber { get; set; }
        public string ProductName { get; set; }
        public string ProductCode { get; set; }
        public int QuantityOrdered { get; set; }
        public int QuantityProduced { get; set; }
        public int QuantityRejected { get; set; }
        public OrderStatus Status { get; set; }
        public Priority Priority { get; set; }
        public DateTime PlannedStartDate { get; set; }
        public DateTime PlannedEndDate { get; set; }
        public DateTime? ActualStartDate { get; set; }
        public DateTime? ActualEndDate { get; set; }
        public string WorkCenter { get; set; }
        public string AssignedOperator { get; set; }
        public List<QualityCheck> QualityChecks { get; set; } = new();
        public List<MaterialConsumption> Materials { get; set; } = new();

        public int RemainingQuantity => QuantityOrdered - QuantityProduced;

        public double AverageCycleTime
        {
            get
            {
                if (ActualStartDate == null || QuantityProduced == 0) return 0;
                var elapsed = DateTime.Now - ActualStartDate.Value;
                return elapsed.TotalMinutes / QuantityProduced;
            }
        }

        public double ProductionRate
        {
            get
            {
                if (AverageCycleTime == 0) return 0;
                return 60.0 / AverageCycleTime;
            }
        }

        public DateTime? EstimatedCompletionTime
        {
            get
            {
                if (RemainingQuantity == 0 || ProductionRate == 0) return null;
                var hoursRemaining = RemainingQuantity / ProductionRate;
                return DateTime.Now.AddHours(hoursRemaining);
            }
        }

        public TimeSpan? ElapsedTime
        {
            get
            {
                if (ActualStartDate == null) return null;
                var endTime = ActualEndDate ?? DateTime.Now;
                return endTime - ActualStartDate.Value;
            }
        }

        // Calculated properties for KPIs
        public double CompletionPercentage => QuantityOrdered > 0 
            ? (double)QuantityProduced / QuantityOrdered * 100 
            : 0;
        
        public int QuantityGood => QuantityProduced - QuantityRejected;
        
        public double YieldRate => QuantityProduced > 0 
            ? (double)QuantityGood / QuantityProduced * 100 
            : 0;
    }
}
