using System;
using System.Collections.Generic;
using System.Text;

namespace DemoStation.Core
{
    public class Representative
    {
        public int Id { get; set; }              // المعرف
        public string RepresentativeNumber { get; set; } = string.Empty; // رقم المندوب
        public string FirstName { get; set; } = string.Empty;    // الاسم
        public string FatherName { get; set; } = string.Empty;   // اسم الأب
        public string LastName { get; set; } = string.Empty;      // الكنية
        public string MotherName { get; set; } = string.Empty;   // اسم الأم
        public DateTime CreatedAt { get; set; }   // تاريخ الإضافة

        // علاقة One-To-Many مع المنافيست
        public ICollection<Manifest>? Manifests { get; set; } 
    }
}
