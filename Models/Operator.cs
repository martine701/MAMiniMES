using System;

namespace MAMiniMES.Models
{
    public class Operator
    {
        public int Id { get; set; }
        public string EmployeeId { get; set; }
        public string Name { get; set; }
        public string Skill { get; set; }
        public bool IsActive { get; set; }
        public DateTime ShiftStart { get; set; }
        public DateTime ShiftEnd { get; set; }
    }
}