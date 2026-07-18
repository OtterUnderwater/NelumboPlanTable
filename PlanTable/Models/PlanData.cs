using System;

namespace PlanTable.Models
{
    public class PlanData
    {
        public int ProdPlanRowID { get; set; }
        public string ProdPlanName { get; set; }
        public DateTime PlanStartTime { get; set; }
        public DateTime PlanEndTime { get; set; }
        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public double FullWorkTimeH { get; set; }
        public string StatusName { get; set; }
        public string StatusColor { get; set; }
        public double OutQty { get; set; }
        public double FixQty { get; set; }
        public double NotOutQty { get; set; }
        public int OrderID { get; set; }
        public int ItemID { get; set; }
        public Order Order { get; set; }
        public Item Item { get; set; }
    }
}
