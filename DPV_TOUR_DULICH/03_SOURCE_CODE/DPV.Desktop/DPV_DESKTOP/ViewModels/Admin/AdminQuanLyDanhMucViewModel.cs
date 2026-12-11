using System.Collections.ObjectModel;
using System.Windows.Input;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models;
using DPV_DESKTOP.Services;

namespace DPV_DESKTOP.ViewModels.Admin;

public sealed class AdminQuanLyDanhMucViewModel : ViewModelBase
{
    private readonly IAdminDemoDataService _dataService;
    private readonly INotificationService _notificationService;
    private readonly IDialogService _dialogService;
    private readonly List<MasterCategoryDemoItem> _allItems;

    private string _selectedCategoryKey = "DIA_DIEM";
    private string _searchText = string.Empty;
    private string _selectedStatus = "Tất cả";
    private MasterCategoryDemoItem? _selectedItem;

    public AdminQuanLyDanhMucViewModel(
        IAdminDemoDataService dataService,
        INotificationService notificationService,
        IDialogService dialogService)
    {
        _dataService = dataService;
        _notificationService = notificationService;
        _dialogService = dialogService;

        PageTitle = "Quản Lý Danh Mục (Master Data)";
        PageSubtitle = "Chuẩn hóa dữ liệu nền dùng chung (Quốc gia, Tỉnh/Thành, Địa điểm, Loại Tour, Ngôn ngữ, Chuyên môn HDV).";
        Breadcrumbs = ["Quản trị hệ thống", "Quản lý danh mục"];

        _allItems = _dataService.GetMasterCategories().ToList();
        StatusOptions = ["Tất cả", "ACTIVE", "INACTIVE"];

        CategoryTabs =
        [
            new("QUOC_GIA", "Quốc gia", "IconDashboard", _allItems.Count(x => x.CategoryKey == "QUOC_GIA")),
            new("TINH_THANH", "Tỉnh / Thành", "IconDepartments", _allItems.Count(x => x.CategoryKey == "TINH_THANH")),
            new("DIA_DIEM", "Địa điểm", "IconTours", _allItems.Count(x => x.CategoryKey == "DIA_DIEM")),
            new("LOAI_TOUR", "Loại Tour", "IconCategories", _allItems.Count(x => x.CategoryKey == "LOAI_TOUR")),
            new("NGON_NGU", "Ngôn ngữ", "IconAccounts", _allItems.Count(x => x.CategoryKey == "NGON_NGU")),
            new("CHUYEN_MON_HDV", "Chuyên môn HDV", "IconAssignment", _allItems.Count(x => x.CategoryKey == "CHUYEN_MON_HDV"))
        ];

        SelectCategoryTabCommand = new RelayCommand<string>(SelectCategoryTab);
        ResetFilterCommand = new RelayCommand(ResetFilters);
        SaveRecordDemoCommand = new RelayCommand(SaveSelectedDemo);
        ToggleStatusDemoCommand = new RelayCommand<MasterCategoryDemoItem>(ToggleItemStatusDemo);
        AddRecordDemoCommand = new RelayCommand(() =>
            _dialogService.ShowInfo(
                $"Thêm bản ghi danh mục ({SelectedCategoryKey})",
                "Template Placeholder",
                "Form thêm mới Master Data sẽ gọi API tương ứng khi tích hợp Backend. Không cho phép xóa cứng bản ghi đã liên kết TOUR.",
                "INFO"));

        ApplyFilter();
    }

    public IReadOnlyList<MasterCategoryTabItem> CategoryTabs { get; }
    public IReadOnlyList<string> StatusOptions { get; }
    public ObservableCollection<MasterCategoryDemoItem> FilteredItems { get; } = new();

    public int TotalMasterRecords => _allItems.Count;
    public int TotalLinkedTours => _allItems.Sum(x => x.LinkedTourCount);

    public string SelectedCategoryKey
    {
        get => _selectedCategoryKey;
        set
        {
            if (SetProperty(ref _selectedCategoryKey, value))
                ApplyFilter();
        }
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
                ApplyFilter();
        }
    }

    public string SelectedStatus
    {
        get => _selectedStatus;
        set
        {
            if (SetProperty(ref _selectedStatus, value))
                ApplyFilter();
        }
    }

    public MasterCategoryDemoItem? SelectedItem
    {
        get => _selectedItem;
        set => SetProperty(ref _selectedItem, value);
    }

    public ICommand SelectCategoryTabCommand { get; }
    public ICommand ResetFilterCommand { get; }
    public ICommand SaveRecordDemoCommand { get; }
    public ICommand ToggleStatusDemoCommand { get; }
    public ICommand AddRecordDemoCommand { get; }

    private void SelectCategoryTab(string? key)
    {
        if (!string.IsNullOrWhiteSpace(key))
            SelectedCategoryKey = key;
    }

    private void ApplyFilter()
    {
        IEnumerable<MasterCategoryDemoItem> query = _allItems.Where(x => x.CategoryKey == SelectedCategoryKey);

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var term = SearchText.Trim();
            query = query.Where(x =>
                x.Name.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.Code.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                x.GroupOrParent.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        if (SelectedStatus != "Tất cả")
            query = query.Where(x => x.StatusCode.Equals(SelectedStatus, StringComparison.OrdinalIgnoreCase));

        FilteredItems.Clear();
        foreach (var item in query)
            FilteredItems.Add(item);

        if (SelectedItem is null || !FilteredItems.Contains(SelectedItem))
            SelectedItem = FilteredItems.FirstOrDefault();
    }

    private void ResetFilters()
    {
        _searchText = string.Empty;
        _selectedStatus = "Tất cả";
        OnPropertyChanged(nameof(SearchText));
        OnPropertyChanged(nameof(SelectedStatus));
        ApplyFilter();
    }

    private void SaveSelectedDemo()
    {
        if (SelectedItem is null) return;
        _notificationService.Show(
            "Đã lưu bản ghi mẫu",
            $"Cập nhật '{SelectedItem.Code} – {SelectedItem.Name}' trên giao diện Template.",
            "SUCCESS");
    }

    private void ToggleItemStatusDemo(MasterCategoryDemoItem? item)
    {
        if (item is null) return;
        var toInactive = item.StatusCode == "ACTIVE";
        item.StatusCode = toInactive ? "INACTIVE" : "ACTIVE";
        item.StatusLabel = toInactive ? "Tạm dừng" : "Đang dùng";
        ApplyFilter();
        _notificationService.Show(
            "Đổi trạng thái danh mục (Demo)",
            $"{item.Code} đã chuyển sang '{item.StatusLabel}'.",
            toInactive ? "WARNING" : "SUCCESS");
    }
}
