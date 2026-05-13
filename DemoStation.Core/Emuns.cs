using System;
using System.Collections.Generic;
using System.Text;

namespace DemoStation.Core
{
    public enum WorkshopCategory
    {
        Light = 1,   // خفيف
        Medium = 2,  // وسط
        Heavy = 3    // ثقيل
    }

    public enum CardColor
    {
        Red = 1,     // حمراء
        Green = 2    // خضراء
    }

    public enum StatementType
    {
        Import = 1,  // استيراد
        Export = 2   // تصدير
    }

    public enum StateManifest
    {
        Pending = 1,
        Used = 2,
        Cancelled = 3,
        Expired = 4
    }

    public enum UserRole
    {
        Admin = 1,   // ادمن
        User = 2     // مستخدم
    }
}
