using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MAMiniMES.Models;

namespace MAMiniMES.Services
{
    public class MESDataService
    {
        private static List<ProductionOrder> _productionOrders;
        private static List<WorkCenter> _workCenters;
        private static List<Operator> _operators;

        public MESDataService()
        {
            InitializeSampleData();
        }

        private void InitializeSampleData()
        {
            if (_productionOrders == null)
            {
                _operators = new List<Operator>
                {
                    new Operator { Id = 1, EmployeeId = "OP001", Name = "John Smith", Skill = "Level 3", IsActive = true, ShiftStart = DateTime.Today.AddHours(6), ShiftEnd = DateTime.Today.AddHours(14) },
                    new Operator { Id = 2, EmployeeId = "OP002", Name = "Maria Garcia", Skill = "Level 2", IsActive = true, ShiftStart = DateTime.Today.AddHours(14), ShiftEnd = DateTime.Today.AddHours(22) },
                    new Operator { Id = 3, EmployeeId = "OP003", Name = "Chen Wei", Skill = "Level 3", IsActive = false, ShiftStart = DateTime.Today.AddHours(22), ShiftEnd = DateTime.Today.AddHours(6) }
                };

                _workCenters = new List<WorkCenter>
                {
                    new WorkCenter { Id = 1, Code = "WC-100", Name = "Assembly Line 1", Status = EquipmentStatus.Running, CurrentOperator = "John Smith", CurrentOrder = "PO-2024-001", Availability = 92, Performance = 87, Quality = 96 },
                    new WorkCenter { Id = 2, Code = "WC-200", Name = "CNC Machining", Status = EquipmentStatus.Setup, CurrentOperator = "Maria Garcia", Availability = 88, Performance = 91, Quality = 98 },
                    new WorkCenter { Id = 3, Code = "WC-300", Name = "Quality Inspection", Status = EquipmentStatus.Idle, Availability = 95, Performance = 85, Quality = 99 },
                    new WorkCenter { Id = 4, Code = "WC-400", Name = "Packaging Line", Status = EquipmentStatus.Maintenance, Availability = 75, Performance = 80, Quality = 97 }
                };

                _productionOrders = new List<ProductionOrder>
                {
                    new ProductionOrder
                    {
                        Id = 1,
                        OrderNumber = "PO-2024-001",
                        ProductName = "Widget Pro X1",
                        ProductCode = "WPX1-100",
                        QuantityOrdered = 1000,
                        QuantityProduced = 750,
                        QuantityRejected = 15,
                        Status = OrderStatus.InProgress,
                        Priority = Priority.High,
                        PlannedStartDate = DateTime.Today.AddHours(-6),
                        PlannedEndDate = DateTime.Today.AddHours(10),
                        ActualStartDate = DateTime.Today.AddHours(-5.5),
                        WorkCenter = "WC-100",
                        AssignedOperator = "John Smith",
                        Materials = new List<MaterialConsumption>
                        {
                            new MaterialConsumption { MaterialCode = "RM-001", MaterialName = "Steel Plate", QuantityRequired = 1000, QuantityConsumed = 750, Unit = "pcs", BatchNumber = "B20240501" },
                            new MaterialConsumption { MaterialCode = "RM-002", MaterialName = "Fastener Kit", QuantityRequired = 1000, QuantityConsumed = 750, Unit = "kits", BatchNumber = "B20240415" }
                        },
                        QualityChecks = new List<QualityCheck>
                        {
                            new QualityCheck { CheckType = "Dimensional Check", Result = QualityResult.Pass, CheckDateTime = DateTime.Now.AddHours(-2), Inspector = "QC-Team A" },
                            new QualityCheck { CheckType = "Visual Inspection", Result = QualityResult.Pass, CheckDateTime = DateTime.Now.AddHours(-1), Inspector = "QC-Team A" }
                        }
                    },
                    new ProductionOrder
                    {
                        Id = 2,
                        OrderNumber = "PO-2024-002",
                        ProductName = "Component Series Z",
                        ProductCode = "CSZ-250",
                        QuantityOrdered = 500,
                        QuantityProduced = 0,
                        QuantityRejected = 0,
                        Status = OrderStatus.Pending,
                        Priority = Priority.Normal,
                        PlannedStartDate = DateTime.Today.AddHours(12),
                        PlannedEndDate = DateTime.Today.AddDays(1).AddHours(6),
                        WorkCenter = "WC-200",
                        AssignedOperator = "Maria Garcia",
                        Materials = new List<MaterialConsumption>
                        {
                            new MaterialConsumption { MaterialCode = "RM-003", MaterialName = "Aluminum Block", QuantityRequired = 500, QuantityConsumed = 0, Unit = "pcs", BatchNumber = "B20240510" }
                        }
                    },
                    new ProductionOrder
                    {
                        Id = 3,
                        OrderNumber = "PO-2024-003",
                        ProductName = "Housing Assembly",
                        ProductCode = "HA-500",
                        QuantityOrdered = 2000,
                        QuantityProduced = 2000,
                        QuantityRejected = 45,
                        Status = OrderStatus.Completed,
                        Priority = Priority.Urgent,
                        PlannedStartDate = DateTime.Today.AddDays(-2),
                        PlannedEndDate = DateTime.Today.AddDays(-1),
                        ActualStartDate = DateTime.Today.AddDays(-2).AddHours(1),
                        ActualEndDate = DateTime.Today.AddHours(-2),
                        WorkCenter = "WC-100",
                        AssignedOperator = "John Smith",
                        Materials = new List<MaterialConsumption>
                        {
                            new MaterialConsumption { MaterialCode = "RM-004", MaterialName = "Plastic Housing", QuantityRequired = 2000, QuantityConsumed = 2000, Unit = "pcs", BatchNumber = "B20240425" }
                        },
                        QualityChecks = new List<QualityCheck>
                        {
                            new QualityCheck { CheckType = "Final Inspection", Result = QualityResult.Pass, CheckDateTime = DateTime.Today.AddHours(-3), Inspector = "QC-Team B" }
                        }
                    }
                };
            }
        }

        public Task<List<ProductionOrder>> GetProductionOrdersAsync()
        {
            return Task.FromResult(_productionOrders);
        }

        public Task<List<WorkCenter>> GetWorkCentersAsync()
        {
            return Task.FromResult(_workCenters);
        }

        public Task<List<Operator>> GetOperatorsAsync()
        {
            return Task.FromResult(_operators);
        }

        public Task<ProductionOrder> GetProductionOrderAsync(int id)
        {
            return Task.FromResult(_productionOrders.FirstOrDefault(po => po.Id == id));
        }

        public Task UpdateProductionOrderAsync(ProductionOrder order)
        {
            var index = _productionOrders.FindIndex(po => po.Id == order.Id);
            if (index >= 0)
            {
                _productionOrders[index] = order;
            }
            return Task.CompletedTask;
        }

        public Task AddQualityCheckAsync(int orderId, QualityCheck check)
        {
            var order = _productionOrders.FirstOrDefault(po => po.Id == orderId);
            if (order != null)
            {
                check.Id = order.QualityChecks.Count + 1;
                check.ProductionOrderId = orderId;
                order.QualityChecks.Add(check);
            }
            return Task.CompletedTask;
        }
    }
}