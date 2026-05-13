using System;
using System.Collections.Generic;
using System.Text;

namespace DemoStation.Core
{
    public class Workshop
    {
        public int Id { get; set; }                   // المعرف
        public string WorkshopNumber { get; set; } = string.Empty;    // رقم الورشة
        public string Name { get; set; } = string.Empty;              // اسم الورشة
        public WorkshopCategory Category { get; set; } // التصنيف (خفيف - وسط - ثقيل)
        public CardColor CardColor { get; set; }      // لون البطاقة (حمراء - خضراء)
        public string? Notes { get; set; }            // الملاحظات

        // علاقة One-To-Many مع المنافيست
        public ICollection<Manifest>? Manifests { get; set; }
    }
}
