using DemoStation.Client.Service;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using ServiceStack;

namespace DemoStation.Client.Pages
{
    public partial class Invoices
    {
        private DateTime startDate;
        private DateTime endDate;
        private int CurrentPage = 1;
        private int PageSize = 50;
        private List<Core.Invoices>? AllInvoices;
        private List<Core.Invoices>? Invoice;
        private int CancelledCount = 0;
        private string searchTerm = string.Empty;
        public Core.Invoices invoices = new Core.Invoices();
        private bool isAdmin = false;
        private string? currentUserRole;
        public List<Core.PriceFule>? PriceFules { get; set; }

        protected override async Task OnInitializedAsync()
        {
            PriceFules = await priceFuelService.GetPriceFules();

            await LoadToDayInvoices();
            await LoadUserRole();
        }
        private int TotalPages => AllInvoices != null ? (int)Math.Ceiling((double)AllInvoices.Count / PageSize) : 0;
        private List<Core.Invoices> PaginatedInvoices => AllInvoices?.Skip((CurrentPage - 1) * PageSize).Take(PageSize).ToList() ?? new List<Core.Invoices>();
        private async Task LoadToDayInvoices()
        {
            startDate = DateTime.Today;
            endDate = DateTime.Today;
            await LoadInvoicesByDate();
        }
        private async Task LoadInvoicesByDate()
        {
            Invoice = await InvoicesService.GetInvoicesByDateAsync(startDate, endDate.AddDays(1));
            ApplyCancelledFilterAndResetPagination();
            CurrentPage = 1;
            StateHasChanged();
        }
        private void GoToPage(int pageNumber)
        {
            CurrentPage = pageNumber;
            StateHasChanged();
        }

        private async Task ExportToExcel()
        {
            try
            {
                var excelData = await InvoicesService.GetInvoicesByExportAsync(startDate, endDate);
                await using var stream = new MemoryStream(excelData);
                using var streamRef = new DotNetStreamReference(stream);

                // تحميل الملف
                await JS.InvokeVoidAsync("downloadFileFromStream", $"Manifests_{DateTime.Now:yyyyMMdd}.csv", streamRef);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error exporting: {ex.Message}");
            }
        }
        private async Task LoadUserRole()
        {
            try
            {
                var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
                var user = authState.User;

             
                isAdmin = user.IsInRole("Admin");

                // يمكنك أيضاً تخزين اسم الدور للاستخدامات الأخرى
                if (user.IsInRole("Admin"))
                    currentUserRole = "Admin";
                else if (user.IsInRole("UserFinance"))
                    currentUserRole = "UserFinance";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading user role: {ex.Message}");
                isAdmin = false;
            }
        }
        // دالة مساعدة لإيجاد نوع الوقود
        private string GetFuelType(int priceFuelId)
        {
            var fuel = PriceFules?.FirstOrDefault(f => f.Id == priceFuelId);
            return fuel?.TypeFule ?? "غير محدد";
        }

        private static string FormatInvoiceNumber(Core.Invoices invoice)
        {
            var year = invoice.CreatedAt.Year;
            return $"{year}-{invoice.number_invoice:D6}";
        }

        private async Task SearchInvoices()
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                Invoice = await InvoicesService.GetInvoices();
                ApplyCancelledFilterAndResetPagination();
            }
            else
            {
                Invoice = await InvoicesService.SearchAsync(searchTerm);
                ApplyCancelledFilterAndResetPagination();
            }

            StateHasChanged();
        }

        private async Task DeleteInvoice(int id)
        {

            await InvoicesService.DeleteInvoiceAsync(id);
            await LoadInvoicesByDate();

        }

        private void ApplyCancelledFilterAndResetPagination()
        {
            var source = Invoice ?? new List<Core.Invoices>();
            CancelledCount = source.Count(i => IsCancelledStatus(i.Status));
            AllInvoices = source.Where(i => !IsCancelledStatus(i.Status)).ToList();
            CurrentPage = 1;
        }

        private static bool IsCancelledStatus(string? status) =>
            !string.IsNullOrWhiteSpace(status) && status.StartsWith("Cancelled", StringComparison.OrdinalIgnoreCase);

        private async Task ChangeInvoiceStatus(Core.Invoices invoice, string newStatus)
        {
            if (invoice.Status == newStatus)
                return;

            if (newStatus == "Cancelled")
            {
                var confirmed = await JS.InvokeAsync<bool>("confirm", "هل أنت متأكد من إلغاء هذه الفاتورة؟");
                if (!confirmed)
                    return;

                var reason = await JS.InvokeAsync<string?>("prompt", "اكتب سبب الإلغاء (سيظهر ضمن الحالة):", "");
                if (string.IsNullOrWhiteSpace(reason))
                    return;

                // Persist reason without backend changes by embedding it into Status.
                newStatus = $"Cancelled - {reason.Trim()}";
            }

            try
            {
                invoice.Status = newStatus;
                await InvoicesService.UpdateInvoiceAsync(invoice);

                // Refresh current filtered view (keeps date filter)
                await LoadInvoicesByDate();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error changing status: {ex.Message}");
            }
        }


        private string GetStatusClass(string status)
        {
            if (IsCancelledStatus(status))
                return "bg-danger";

            return status switch
            {
                "Pending" => "bg-warning text-dark",
                "Used" => "bg-success",
                "Expired" => "bg-secondary",
                _ => "bg-info"
            };
        }
        private string GetStatusText(string status)
        {
            if (IsCancelledStatus(status))
                return status.Contains('-') ? status : "ملغي";

            return status switch
            {
                "Pending" => "قيد الانتظار",
                "Used" => "تم الصرف",
                "Expired" => "منتهي",
                _ => status
            };
        }
    }
}
