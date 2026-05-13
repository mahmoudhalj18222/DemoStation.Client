using DemoStation.Core;
using InvoiceModel = DemoStation.Core.Invoices;

namespace DemoStation.Client.Pages
{
    public partial class MazoutDailyReport
    {
        private DateTime startDate;
        private DateTime endDate;

        private bool IsLoading = true;

        private List<PriceFule> PriceFules { get; set; } = new();
        private HashSet<int> MazoutFuelIds { get; set; } = new();

        private List<InvoiceModel> UsedMazoutInvoices { get; set; } = new();
        private List<InvoiceModel> CancelledMazoutInvoices { get; set; } = new();

        private decimal TotalUsedLiters = 0m;
        private decimal TotalUsedAmount = 0m;
        private int CancelledCount = 0;
        private decimal TotalCancelledLiters = 0m;
        private decimal TotalCancelledAmount = 0m;

        private bool ShowUsedOperations = false;
        private bool ShowCancelledOperations = false;

        protected override async Task OnInitializedAsync()
        {
            startDate = DateTime.Today;
            endDate = DateTime.Today;

            PriceFules = await PriceFuelService.GetPriceFules() ?? new();
            MazoutFuelIds = PriceFules
                .Where(p => IsMazoutType(p.TypeFule))
                .Select(p => p.Id)
                .ToHashSet();

            await LoadReport();
        }

        private async Task LoadReport()
        {
            IsLoading = true;
            StateHasChanged();

            var invoices = await InvoicesService.GetInvoicesByDateAsync(startDate, endDate.AddDays(1)) ?? new();
            var mazoutInvoices = invoices.Where(i => MazoutFuelIds.Contains(i.PriceFuelID)).ToList();

            UsedMazoutInvoices = mazoutInvoices
                .Where(i => i.Status == "Used")
                .OrderByDescending(i => i.Id)
                .ToList();

            CancelledMazoutInvoices = mazoutInvoices
                .Where(i => IsCancelledStatus(i.Status))
                .OrderByDescending(i => i.Id)
                .ToList();

            CancelledCount = CancelledMazoutInvoices.Count;

            TotalUsedLiters = UsedMazoutInvoices.Sum(i => i.FuelLiters ?? 0m);
            TotalUsedAmount = UsedMazoutInvoices.Sum(i => i.Amount);

            TotalCancelledLiters = CancelledMazoutInvoices.Sum(i => i.FuelLiters ?? 0m);
            TotalCancelledAmount = CancelledMazoutInvoices.Sum(i => i.Amount);

            IsLoading = false;
            StateHasChanged();
        }

        private static bool IsCancelledStatus(string? status) =>
            !string.IsNullOrWhiteSpace(status) && status.StartsWith("Cancelled", StringComparison.OrdinalIgnoreCase);

        private static bool IsMazoutType(string? typeFule)
        {
            if (string.IsNullOrWhiteSpace(typeFule))
                return false;

            var normalized = typeFule.Trim().ToLowerInvariant();
            return normalized.Contains("مازوت")
                   || normalized.Contains("mazout")
                   || normalized.Contains("diesel");
        }

        private static string FormatInvoiceNumber(InvoiceModel invoice)
        {
            var year = invoice.CreatedAt.Year;
            return $"{year}-{invoice.number_invoice:D6}";
        }
    }
}
