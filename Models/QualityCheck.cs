using System;

namespace MAMiniMES.Models
{
    public enum QualityResult
    {
        Pass,
        Fail,
        Pending
    }

    public class QualityCheck
    {
        public int Id { get; set; }
        public string CheckType { get; set; }
        public QualityResult Result { get; set; }
        public DateTime CheckDateTime { get; set; }
        public string Inspector { get; set; }
        public string Notes { get; set; }
        public int ProductionOrderId { get; set; }
    }
}
