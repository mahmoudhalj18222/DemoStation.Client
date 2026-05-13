using DemoStation.Client.Service;
using DemoStation.Core;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;
using ServiceStack;

namespace DemoStation.Client.Pages.WorkShap
{
    public partial class MainfestWorkShop
    {
        private DateTime? startDate;
        private DateTime? endDate;
        private int CurrentPage = 1;
        private int PageSize = 100;
        private List<Core.Manifest>? AllManifests;
        private string searchTerm = string.Empty;
        private List<Core.Manifest>? Manifests;
        private List<Core.Item>? items;
        private List<Core.Representative>? representatives;
        private List<Core.Workshop>? Workshops;
        private bool isAdmin = false;
        private string? currentUserRole;

        private int TotalPages => AllManifests != null ? (int)Math.Ceiling((double)AllManifests.Count / PageSize) : 0;
        private List<Core.Manifest> PaginatedManifests => AllManifests?.Skip((CurrentPage - 1) * PageSize).Take(PageSize).ToList() ?? new List<Core.Manifest>();
        private void GoToPage(int page)
        {
            CurrentPage = page;
            StateHasChanged();
        }
        protected override async Task OnInitializedAsync()
        {
            await LoadTodayManifests();
            items = await ItemServices.GetItemsAsync();
            representatives = await RepresentativeService.GetRepresentativesAsync();
            Workshops = await WorkshopService.GetWorkshopsAsync();
            await LoadUserRole();
        }

        private async Task LoadTodayManifests()
        {
            startDate = DateTime.Today;
            endDate = DateTime.Today;
            await LoadManifestsByDate();
        }
        private async Task LoadManifestsByDate()
        {
            Manifests = await ManifestService.GetManifestsByDateAsync(startDate, endDate);
            AllManifests = Manifests != null ? new List<Core.Manifest>(Manifests) : new List<Core.Manifest>();
            CurrentPage = 1;
            StateHasChanged();
        }
        private async Task LoadUserRole()
        {
            try
            {
                var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
                var user = authState.User;

                // التحقق من دور المستخدم
                isAdmin = user.IsInRole("Admin");

                // يمكنك أيضاً تخزين اسم الدور للاستخدامات الأخرى
                if (user.IsInRole("Admin"))
                    currentUserRole = "Admin";
                else if (user.IsInRole("UserKashef"))
                    currentUserRole = "UserKashef";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading user role: {ex.Message}");
                isAdmin = false;
            }
        }

        private string GetWorkshopName(int workshopId)
        {
            return Workshops?.FirstOrDefault(w => w.Id == workshopId)?.Name ?? "غير محدد";
        }


        private string GetRepresentativeFullName(int representativeId)
        {
            var rep = representatives?.FirstOrDefault(r => r.Id == representativeId);
            return rep != null ? $"{rep.FirstName} {rep.FatherName} {rep.LastName}" : "غير محدد";
        }

        private string GetItemName(int itemId)
        {
            return items?.FirstOrDefault(i => i.Id == itemId)?.Name ?? "غير محدد";
        }

        private string GetStatementTypeText(StatementType statementType)
        {
            return statementType switch
            {
                StatementType.Import => "استيراد",
                StatementType.Export => "تصدير",
                _ => "غير محدد"
            };
        }

        private string GetStatusClass(StateManifest status)
        {
            return status switch
            {
                StateManifest.Pending => "bg-warning text-dark",
                StateManifest.Used => "bg-success",
                StateManifest.Cancelled => "bg-danger",
                StateManifest.Expired => "bg-secondary",
                _ => "bg-info"
            };
        }

        private string GetStatusText(StateManifest status)
        {
            return status switch
            {
                StateManifest.Pending => "قيد الانتظار",
                StateManifest.Used => "تم الصرف",
                StateManifest.Cancelled => "ملغي",
                StateManifest.Expired => "منتهي",
                _ => status.ToString()
            };
        }

        private async Task SearchManifests()
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                Manifests = await ManifestService.GetManifestsAsync();
            }
            else
            {
                // Assuming ManifestService has a SearchAsync method that can filter by QrCode, StatementNumber, or CarNumber
                // You might need to adjust this based on your actual ManifestService implementation
                Manifests = await ManifestService.SearchManifestsAsync(searchTerm);
            }
        }

        private async Task DeleteManifest(int id)
        {
            await ManifestService.DeleteManifestAsync(id);
            Manifests = await ManifestService.GetManifestsAsync(); // Refresh the list after deletion
        }

        private async Task ExportToExcel()
        {
            try
            {
                var excelData = await ManifestService.ExportToExcelAsync(startDate, endDate);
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
    }
    }

