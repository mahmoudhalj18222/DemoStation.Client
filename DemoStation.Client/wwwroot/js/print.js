/**
 * دالة طباعة ذكية تقوم باستخراج محتوى الفاتورة فقط ووضعه في نافذة مستقلة
 * تضمن هذه الطريقة عدم ظهور الـ Navbar أو الـ Sidebar أو أي عناصر أخرى من المشروع
 */
window.printElement = function (elementId) {
    const element = document.getElementById(elementId);
    if (!element) return;

    // الحصول على جميع ملفات الـ CSS المرتبطة بالصفحة لضمان بقاء التنسيق
    let styles = '';
    const styleSheets = document.styleSheets;
    try {
        for (let i = 0; i < styleSheets.length; i++) {
            const rules = styleSheets[i].cssRules || styleSheets[i].rules;
            for (let j = 0; j < rules.length; j++) {
                styles += rules[j].cssText;
            }
        }
    } catch (e) {
        console.warn("Could not load some styles due to CORS or other issues.");
    }

    // إنشاء نافذة طباعة جديدة
    const printWindow = window.open('', '_blank', 'width=900,height=800');

    // بناء هيكل الصفحة للنافذة الجديدة
    printWindow.document.write(`
        <!DOCTYPE html>
        <html dir="rtl" lang="ar">
        <head>
            <title>طباعة الفاتورة</title>
            <style>
                ${styles}
                /* تنسيقات إضافية لضمان جودة الطباعة A5 */
                @page {
                    size: A5;
                    margin: 0;
                }
                body {
                    margin: 0;
                    padding: 0;
                    background: white !important;
                    -webkit-print-color-adjust: exact !important;
                    print-color-adjust: exact !important;
                }
                .invoice-preview-card {
                    width: 148mm !important;
                    min-height: 210mm !important;
                    box-shadow: none !important;
                    border: none !important;
                    margin: 0 auto !important;
                    padding: 10mm !important;
                }
                /* إخفاء أي أزرار قد تظهر بالخطأ */
                .no-print, .control-panel, .action-buttons {
                    display: none !important;
                }
            </style>
        </head>
        <body>
            <div class="invoice-preview-card">
                ${element.innerHTML}
            </div>
            <script>
                // الانتظار قليلاً لضمان تحميل الصور والباركود
                setTimeout(() => {
                    window.print();
                    window.close();
                }, 500);
            <\/script>
        </body>
        </html>
    `);

    printWindow.document.close();
};

window.printReceipt = function () {
    // استدعاء الدالة الجديدة
    window.printElement("invoiceToPrint");
};