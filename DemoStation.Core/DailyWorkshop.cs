using System;

namespace DemoStation.Core
{
    public class DailyWorkshop
    {
        public int Id { get; set; }
        public int WorkshopId { get; set; }
        public Workshop? Workshop { get; set; }
        public DateTime WorkDate { get; set; }
        

        // وجبة صباحية
        public bool MorningMealGiven { get; set; } = false;
        public DateTime? MorningMealTime { get; set; }
        public string? MorningMealGivenBy { get; set; }
        public string? MorningBarcode { get; set; }
        public int MorningMealCouter { get; set; } = 0;

        // وجبة مسائية (فقط إذا الموظف حدد الورشة تاخد وجبتين)
        public bool EveningExpected { get; set; } = false;      // هل الورشة تنتظر وجبة مسائية؟
        public bool EveningMealGiven { get; set; } = false;
        public DateTime? EveningMealTime { get; set; }
        public string? EveningMealGivenBy { get; set; }
        public string? EveningBarcode { get; set; }
        public int EveningMealCounter { get; set; } = 0;

        // ملاحظات
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}