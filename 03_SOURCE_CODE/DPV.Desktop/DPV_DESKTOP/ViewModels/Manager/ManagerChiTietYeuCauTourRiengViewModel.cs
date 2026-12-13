using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.Manager;
using DPV_DESKTOP.Navigation;
using DPV_DESKTOP.Services;
using DPV_DESKTOP.Services.Manager;

namespace DPV_DESKTOP.ViewModels.Manager;

public sealed class ManagerChiTietYeuCauTourRiengViewModel : ViewModelBase
{
    private readonly IManagerDemoDataService _dataService;
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly Action<ManagerRouteKey, object?> _navigate;
    private readonly Action _goBack;

    private string _selectedDepartment = string.Empty;
    private string _selectedGuide = string.Empty;
    private string _managerNote = string.Empty;

    private string _newItemName = string.Empty;
    private string _newItemQuantityText = "1";
    private string _newItemUnitPriceText = "5000000";
    private string _newItemNote = string.Empty;

    public ManagerChiTietYeuCauTourRiengViewModel(
        IManagerDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService,
        Action<ManagerRouteKey, object?> navigate,
        Action goBack,
        string? requestCode = null)
    {
        _dataService = dataService;
        _notificationService = notificationService;
        _dialogService = dialogService;
        _navigate = navigate;
        _goBack = goBack;

        Request = (!string.IsNullOrWhiteSpace(requestCode)
            ? _dataService.GetCustomTourRequestByCode(requestCode)
            : null) ?? _dataService.GetCustomTourRequests().First();

        PageTitle = $"Chi Tiết Yêu Cầu Tour Riêng — {Request.Code}";
        PageSubtitle = $"{Request.CustomerOrOrgName} • {Request.DestinationSummary} • {Request.ExpectedDates}";
        Breadcrumbs = ["Quản lý tổng", "Yêu cầu Tour riêng", Request.Code];

        DepartmentOptions = _dataService.GetDepartmentOptions();
        GuideOptions = _dataService.GetGuideCandidates().Select(g => $"{g.FullName} ({g.Code})").ToList();

        _selectedDepartment = DepartmentOptions.Contains(Request.AssignedDepartment)
            ? Request.AssignedDepartment
            : DepartmentOptions.FirstOrDefault() ?? string.Empty;
        _selectedGuide = GuideOptions.Contains(Request.ProposedGuide)
            ? Request.ProposedGuide
            : GuideOptions.FirstOrDefault() ?? string.Empty;
        _managerNote = Request.ManagerNote;

        QuotationItems = new ObservableCollection<QuotationLineItemModel>(Request.QuotationItems);
        HistoryEntries = new ObservableCollection<ManagerHistoryEntry>(Request.History);

        RecalculateQuotationTotal();

        GoBackCommand = new RelayCommand(_goBack);
        SaveAssignmentCommand = new RelayCommand(SaveAssignment);
        AddQuotationItemCommand = new RelayCommand(() => AddQuotationItem());
        SendQuotationDemoCommand = new RelayCommand(PromptSendQuotation);
        MarkCompletedDemoCommand = new RelayCommand(PromptMarkCompleted);
        CreateTourFromRequestCommand = new RelayCommand(() => _navigate(ManagerRouteKey.CreateTour, null));
    }

    public CustomTourRequestModel Request { get; }
    public IReadOnlyList<string> DepartmentOptions { get; }
    public IReadOnlyList<string> GuideOptions { get; }
    public ObservableCollection<QuotationLineItemModel> QuotationItems { get; }
    public ObservableCollection<ManagerHistoryEntry> HistoryEntries { get; }

    public string SelectedDepartment { get => _selectedDepartment; set => SetProperty(ref _selectedDepartment, value); }
    public string SelectedGuide { get => _selectedGuide; set => SetProperty(ref _selectedGuide, value); }
    public string ManagerNote { get => _managerNote; set => SetProperty(ref _managerNote, value); }

    public string NewItemName { get => _newItemName; set => SetProperty(ref _newItemName, value); }
    public string NewItemQuantityText { get => _newItemQuantityText; set => SetProperty(ref _newItemQuantityText, value); }
    public string NewItemUnitPriceText { get => _newItemUnitPriceText; set => SetProperty(ref _newItemUnitPriceText, value); }
    public string NewItemNote { get => _newItemNote; set => SetProperty(ref _newItemNote, value); }

    public decimal BudgetDifference => Request.QuotedTotal - Request.ExpectedBudget;

    public string BudgetDifferenceFormatted => Request.QuotedTotal <= 0
        ? "Chưa có hạng mục báo giá"
        : BudgetDifference <= 0
            ? $"Tiết kiệm {Math.Abs(BudgetDifference):N0} đ so với ngân sách khách"
            : $"Vượt ngân sách khách +{BudgetDifference:N0} đ";

    public string BudgetDifferenceTone => Request.QuotedTotal <= 0
        ? "NEUTRAL"
        : BudgetDifference <= 0 ? "SUCCESS" : "WARNING";

    public string GuestBreakdownText => $"{Request.AdultCount} người lớn, {Request.ChildCount} trẻ em (Tổng {Request.TotalGuests} khách)";

    public ICommand GoBackCommand { get; }
    public ICommand SaveAssignmentCommand { get; }
    public ICommand AddQuotationItemCommand { get; }
    public ICommand SendQuotationDemoCommand { get; }
    public ICommand MarkCompletedDemoCommand { get; }
    public ICommand CreateTourFromRequestCommand { get; }

    public bool AddQuotationItem(string? nameOverride = null, decimal? qtyOverride = null, decimal? unitPriceOverride = null, string? noteOverride = null)
    {
        var itemName = (nameOverride ?? NewItemName)?.Trim();
        var qty = qtyOverride ?? ParseDecimal(NewItemQuantityText);
        var unitPrice = unitPriceOverride ?? ParseDecimal(NewItemUnitPriceText);
        var note = (noteOverride ?? NewItemNote)?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(itemName) || qty <= 0 || unitPrice <= 0)
        {
            _notificationService.Show("Dữ liệu hạng mục chưa hợp lệ", "Cần nhập tên hạng mục, số lượng > 0 và đơn giá > 0 VNĐ.", "WARNING");
            return false;
        }

        var item = new QuotationLineItemModel(itemName, qty, unitPrice, string.IsNullOrWhiteSpace(note) ? "Bổ sung bởi QUAN_LY_TONG" : note);
        Request.QuotationItems.Add(item);
        QuotationItems.Add(item);

        RecalculateQuotationTotal();

        NewItemName = string.Empty;
        NewItemQuantityText = "1";
        NewItemUnitPriceText = "5000000";
        NewItemNote = string.Empty;

        _notificationService.Show("Đã thêm hạng mục báo giá (Demo)", $"{item.ItemName}: {item.LineTotalFormatted}.", "SUCCESS");
        return true;
    }

    private void RecalculateQuotationTotal()
    {
        Request.QuotedTotal = QuotationItems.Sum(x => x.LineTotal);
        OnPropertyChanged(nameof(BudgetDifference));
        OnPropertyChanged(nameof(BudgetDifferenceFormatted));
        OnPropertyChanged(nameof(BudgetDifferenceTone));
    }

    private void SaveAssignment()
    {
        Request.AssignedDepartment = SelectedDepartment;
        Request.ProposedGuide = SelectedGuide;
        Request.ManagerNote = ManagerNote?.Trim() ?? string.Empty;

        if (Request.StatusCode == "MOI_TAO")
        {
            Request.StatusCode = "DANG_XU_LY";
            Request.StatusLabel = "Đang xử lý (Đã phân Ban)";
            Request.StatusTone = "INFO";
        }

        AppendHistory($"Cập nhật phân công: {Request.AssignedDepartment}", $"HDV đề xuất: {Request.ProposedGuide}");
        _notificationService.Show("Đã lưu phân công (Demo)", $"{Request.Code} đã cập nhật Ban phụ trách & ghi chú.", "SUCCESS");
    }

    private void PromptSendQuotation()
    {
        if (Request.QuotedTotal <= 0)
        {
            _notificationService.Show("Chưa có bảng báo giá", "Vui lòng thêm ít nhất 01 hạng mục chiết tính trước khi gửi báo giá cho khách.", "WARNING");
            return;
        }

        _dialogService.ShowConfirm(
            $"Duyệt & Gửi Báo Giá — {Request.Code}",
            $"Tổng báo giá: {Request.QuotedTotalFormatted}",
            $"Xác nhận duyệt phương án chiết tính và gửi báo giá chính thức tới {Request.ContactPerson} ({Request.CustomerOrOrgName}) trên giao diện mô phỏng?",
            "Gửi báo giá (Demo)",
            () =>
            {
                Request.StatusCode = "DA_BAO_GIA";
                Request.StatusLabel = "Đã gửi báo giá";
                Request.StatusTone = "INFO";
                AppendHistory($"Duyệt & gửi báo giá {Request.QuotedTotalFormatted} cho khách", Request.ManagerNote);
                _notificationService.Show("Đã gửi báo giá cho khách (Demo)", $"{Request.Code} → Trạng thái DA_BAO_GIA.", "SUCCESS");
            },
            "INFO");
    }

    private void PromptMarkCompleted()
    {
        _dialogService.ShowConfirm(
            $"Đánh dấu Chốt hợp đồng / Hoàn tất — {Request.Code}",
            $"Đoàn: {Request.CustomerOrOrgName}",
            "Mô phỏng khách hàng đã xác nhận báo giá và chuyển yêu cầu sang trạng thái HOAN_TAT để lập Đợt khởi hành riêng?",
            "Xác nhận hoàn tất (Demo)",
            () =>
            {
                Request.StatusCode = "HOAN_TAT";
                Request.StatusLabel = "Đã chốt hợp đồng";
                Request.StatusTone = "SUCCESS";
                AppendHistory("Chốt phương án & chuyển trạng thái HOAN_TAT", "Sẵn sàng lập đợt khởi hành cho đoàn riêng.");
                _notificationService.Show("Đã chốt yêu cầu Tour riêng (Demo)", $"{Request.Code} → HOAN_TAT.", "SUCCESS");
            },
            "SUCCESS");
    }

    private void AppendHistory(string action, string note)
    {
        var entry = new ManagerHistoryEntry(
            DateTime.Now.ToString("dd/MM HH:mm", CultureInfo.InvariantCulture),
            "Lê Thị Lan Anh",
            "QUAN_LY_TONG",
            action,
            note);
        Request.History.Add(entry);
        HistoryEntries.Add(entry);
    }

    private static decimal ParseDecimal(string text)
        => decimal.TryParse(text?.Replace(".", "").Replace(",", "").Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? Math.Max(0m, v) : 0m;
}
