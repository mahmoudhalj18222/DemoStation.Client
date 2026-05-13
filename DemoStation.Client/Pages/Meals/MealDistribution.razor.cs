using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DemoStation.Core;
using Microsoft.JSInterop;

namespace DemoStation.Client.Pages.Meals
{
    public partial class MealDistribution
    {
        private DateTime selectedDate = DateTime.Today;
        private bool isLoading;

        private List<Workshop>? WorkedWorkshops;
        private List<DailyWorkshop>? DailyWorkshops;

        private readonly Dictionary<int, bool> eveningAllowedDraft = new();

        private string? currentUserName;

        protected override async Task OnInitializedAsync()
        {
            await LoadUserName();
            await LoadToday();
        }

        private async Task LoadUserName()
        {
            var authState = await AuthenticationStateProvider.GetAuthenticationStateAsync();
            currentUserName = authState.User.Identity?.Name;
        }

        private async Task LoadToday()
        {
            selectedDate = DateTime.Today;
            await LoadData();
        }

        private async Task LoadData()
        {
            isLoading = true;
            StateHasChanged();

            try
            {
                WorkedWorkshops = await ManifestService.GetWorkedWorkshopsByDateAsync(selectedDate);
                DailyWorkshops = await DailyWorkshopService.GetDailyWorkshopsByDateAsync(selectedDate) ?? new List<DailyWorkshop>();

                InitializeDrafts();
            }
            catch (Exception ex)
            {
                await JS.InvokeVoidAsync("alert", $"خطأ أثناء تحميل البيانات: {ex.Message}");
                WorkedWorkshops = new List<Workshop>();
                DailyWorkshops = new List<DailyWorkshop>();
            }
            finally
            {
                isLoading = false;
                StateHasChanged();
            }
        }

        private void InitializeDrafts()
        {
            if (WorkedWorkshops == null)
                return;

            foreach (var workshop in WorkedWorkshops)
            {
                if (!eveningAllowedDraft.ContainsKey(workshop.Id))
                    eveningAllowedDraft[workshop.Id] = false;
            }
        }

        private DailyWorkshop? GetDaily(int workshopId)
        {
            return DailyWorkshops?.FirstOrDefault(d => d.WorkshopId == workshopId && d.WorkDate.Date == selectedDate.Date);
        }

        private bool GetEveningAllowedDraft(int workshopId)
        {
            return eveningAllowedDraft.TryGetValue(workshopId, out var value) && value;
        }

        private void SetEveningAllowedDraft(int workshopId, Microsoft.AspNetCore.Components.ChangeEventArgs e)
        {
            var value = false;
            if (e?.Value is bool b)
                value = b;
            else if (bool.TryParse(e?.Value?.ToString(), out var parsed))
                value = parsed;

            eveningAllowedDraft[workshopId] = value;
        }

        private async Task CreateDailyIfMissing(int workshopId)
        {
            if (GetDaily(workshopId) != null)
                return;

            var daily = new DailyWorkshop
            {
                WorkshopId = workshopId,
                WorkDate = selectedDate.Date,
                EveningExpected = GetEveningAllowedDraft(workshopId),
            };

            try
            {
                var created = await DailyWorkshopService.CreateDailyWorkshopAsync(daily);
                if (created != null)
                {
                    DailyWorkshops ??= new List<DailyWorkshop>();
                    DailyWorkshops.Add(created);
                }
            }
            catch (Exception ex)
            {
                await JS.InvokeVoidAsync("alert", $"لم يتم إنشاء سجل اليوم: {ex.Message}");
            }
        }

        private void UpsertDaily(DailyWorkshop updated)
        {
            DailyWorkshops ??= new List<DailyWorkshop>();
            var index = DailyWorkshops.FindIndex(d => d.Id == updated.Id);
            if (index >= 0)
                DailyWorkshops[index] = updated;
            else
                DailyWorkshops.Add(updated);
        }

        private async Task GiveMorning(int workshopId)
        {
            var daily = GetDaily(workshopId);
            if (daily == null)
            {
                await CreateDailyIfMissing(workshopId);
                daily = GetDaily(workshopId);
            }

            if (daily == null)
                return;

            if (daily.MorningMealGiven)
            {
                await JS.InvokeVoidAsync("alert", "تم صرف وجبة الصباح مسبقاً.");
                return;
            }

            if (daily.MorningMealCouter <= 0)
            {
                await JS.InvokeVoidAsync("alert", "عدد وجبات الصباح مطلوب.");
                return;
            }

            daily.MorningBarcode = null;
            daily.MorningMealGiven = true;
            daily.MorningMealTime = DateTime.Now;
            daily.MorningMealGivenBy = currentUserName;

            try
            {
                var updated = await DailyWorkshopService.UpdateDailyWorkshopAsync(daily);
                if (updated != null)
                    UpsertDaily(updated);
            }
            catch (Exception ex)
            {
                await JS.InvokeVoidAsync("alert", $"لم يتم صرف وجبة الصباح: {ex.Message}");
            }
        }

        private async Task GiveEvening(int workshopId)
        {
            var daily = GetDaily(workshopId);
            if (daily == null)
            {
                await JS.InvokeVoidAsync("alert", "يجب إضافة سجل اليوم أولاً.");
                return;
            }

            if (!daily.EveningExpected)
            {
                await JS.InvokeVoidAsync("alert", "الوجبة المسائية غير مسموحة لهذه الورشة.");
                return;
            }

            if (daily.EveningMealGiven)
            {
                await JS.InvokeVoidAsync("alert", "تم صرف وجبة المساء مسبقاً.");
                return;
            }

            if (daily.EveningMealCounter <= 0)
            {
                await JS.InvokeVoidAsync("alert", "عدد وجبات المساء مطلوب.");
                return;
            }

            daily.EveningBarcode = null;
            daily.EveningMealGiven = true;
            daily.EveningMealTime = DateTime.Now;
            daily.EveningMealGivenBy = currentUserName;

            try
            {
                var updated = await DailyWorkshopService.UpdateDailyWorkshopAsync(daily);
                if (updated != null)
                    UpsertDaily(updated);
            }
            catch (Exception ex)
            {
                await JS.InvokeVoidAsync("alert", $"لم يتم صرف وجبة المساء: {ex.Message}");
            }
        }

        private async Task ToggleEveningAllowed(int workshopId, Microsoft.AspNetCore.Components.ChangeEventArgs e)
        {
            var daily = GetDaily(workshopId);
            if (daily == null)
                return;

            if (daily.EveningMealGiven)
                return;

            var value = false;
            if (e?.Value is bool b)
                value = b;
            else if (bool.TryParse(e?.Value?.ToString(), out var parsed))
                value = parsed;

            daily.EveningExpected = value;

            try
            {
                var updated = await DailyWorkshopService.UpdateDailyWorkshopAsync(daily);
                if (updated != null)
                    UpsertDaily(updated);
            }
            catch (Exception ex)
            {
                await JS.InvokeVoidAsync("alert", $"لم يتم تحديث صلاحية المساء: {ex.Message}");
            }
        }

        private async Task SaveMorningCorrection(int dailyId)
        {
            var daily = DailyWorkshops?.FirstOrDefault(d => d.Id == dailyId);
            if (daily == null)
                return;

            if (!daily.MorningMealGiven)
                return;

            if (daily.MorningMealCouter <= 0)
            {
                await JS.InvokeVoidAsync("alert", "عدد وجبات الصباح مطلوب.");
                return;
            }

            try
            {
                var updated = await DailyWorkshopService.UpdateDailyWorkshopAsync(daily);
                if (updated != null)
                    UpsertDaily(updated);
            }
            catch (Exception ex)
            {
                await JS.InvokeVoidAsync("alert", $"لم يتم حفظ تعديل الصباح: {ex.Message}");
            }
        }

        private async Task SaveEveningCorrection(int dailyId)
        {
            var daily = DailyWorkshops?.FirstOrDefault(d => d.Id == dailyId);
            if (daily == null)
                return;

            if (!daily.EveningMealGiven)
                return;

            if (!daily.EveningExpected)
            {
                await JS.InvokeVoidAsync("alert", "الوجبة المسائية غير مسموحة لهذه الورشة.");
                return;
            }

            if (daily.EveningMealCounter <= 0)
            {
                await JS.InvokeVoidAsync("alert", "عدد وجبات المساء مطلوب.");
                return;
            }

            try
            {
                var updated = await DailyWorkshopService.UpdateDailyWorkshopAsync(daily);
                if (updated != null)
                    UpsertDaily(updated);
            }
            catch (Exception ex)
            {
                await JS.InvokeVoidAsync("alert", $"لم يتم حفظ تعديل المساء: {ex.Message}");
            }
        }

        private async Task CancelMorning(int dailyId)
        {
            var daily = DailyWorkshops?.FirstOrDefault(d => d.Id == dailyId);
            if (daily == null)
                return;

            if (!daily.MorningMealGiven)
                return;

            var ok = await JS.InvokeAsync<bool>("confirm", "هل أنت متأكد من إلغاء صرف وجبة الصباح؟");
            if (!ok)
                return;

            daily.MorningMealGiven = false;
            daily.MorningMealTime = null;
            daily.MorningMealGivenBy = null;
            daily.MorningBarcode = null;
            daily.MorningMealCouter = 0;

            try
            {
                var updated = await DailyWorkshopService.UpdateDailyWorkshopAsync(daily);
                if (updated != null)
                    UpsertDaily(updated);
            }
            catch (Exception ex)
            {
                await JS.InvokeVoidAsync("alert", $"لم يتم إلغاء الصباح: {ex.Message}");
            }
        }

        private async Task CancelEvening(int dailyId)
        {
            var daily = DailyWorkshops?.FirstOrDefault(d => d.Id == dailyId);
            if (daily == null)
                return;

            if (!daily.EveningMealGiven)
                return;

            var ok = await JS.InvokeAsync<bool>("confirm", "هل أنت متأكد من إلغاء صرف وجبة المساء؟");
            if (!ok)
                return;

            daily.EveningMealGiven = false;
            daily.EveningMealTime = null;
            daily.EveningMealGivenBy = null;
            daily.EveningBarcode = null;
            daily.EveningMealCounter = 0;

            try
            {
                var updated = await DailyWorkshopService.UpdateDailyWorkshopAsync(daily);
                if (updated != null)
                    UpsertDaily(updated);
            }
            catch (Exception ex)
            {
                await JS.InvokeVoidAsync("alert", $"لم يتم إلغاء المساء: {ex.Message}");
            }
        }
    }
}
