using System;
using System.Collections.Generic;
using System.Text;

namespace DemoStation.Core
{
    public class Item
    {
        public int Id { get; set; }               // المعرف
        public string CardNumber { get; set; } = string.Empty;    // رقم البطاقة
        public string Name { get; set; } = string.Empty;          // اسم البضاعة
        public string? ImagePath { get; set; }    // مسار صورة البضاعة (أو Base64 حسب ما تفضّل)

        public DateTime CreatedDate { get; set; } = DateTime.Now;
        // علاقة One-To-Many مع المنافيست
        public ICollection<Manifest>? Manifests { get; set; }
    }
}
