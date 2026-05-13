
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Xml.Linq;

namespace DemoStation.Core
{
    public class Manifest
    {
        public int Id { get; set; }                     // المعرف

    
        public string QRalbayan { get; set; }
        public string QrCode { get; set; } = string.Empty;            // qr فريد

        // العلاقات
        public int WorkshopId { get; set; }            // رقم الورشة (FK)
        public Workshop? Workshop { get; set; }

        public int RepresentativeId { get; set; }      // رقم المندوب (FK)
        public Representative? Representative { get; set; }

        public int ItemId { get; set; }                // رقم البضاعة (FK)
        public Item? Item { get; set; }

        public string StatementNumber { get; set; } = string.Empty;   // رقم البيان
        public string CarNumber { get; set; } = string.Empty;          // رقم السيارة
        public decimal Price { get; set; }             // السعر
        public int NumberEsail { get; set; }

        public StateManifest StateManifest { get; set; }
        public DateTime Ceratedate { get; set; }
        public StatementType StatementType { get; set; } // نوع البيان (استيراد - تصدير)
        public string? Notes { get; set; }             // ملاحظات
    }
}

