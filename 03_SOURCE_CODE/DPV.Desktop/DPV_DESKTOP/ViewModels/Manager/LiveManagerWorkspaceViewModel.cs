using System.Collections.ObjectModel;
using System.Globalization;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.Api;
using DPV_DESKTOP.Services.Api;

namespace DPV_DESKTOP.ViewModels.Manager;

public sealed class EditableItineraryRow : ObservableObject
{
    private int _dayNumber = 1;
    private int _order = 1;
    private string _title = string.Empty;
    private string _content = string.Empty;
    private string _startTime = string.Empty;
    private string _endTime = string.Empty;
    private string? _placeId;

    public int DayNumber { get => _dayNumber; set => SetProperty(ref _dayNumber, value); }
    public int Order { get => _order; set => SetProperty(ref _order, value); }
    public string Title { get => _title; set => SetProperty(ref _title, value); }
    public string Content { get => _content; set => SetProperty(ref _content, value); }
    public string StartTime { get => _startTime; set => SetProperty(ref _startTime, value); }
    public string EndTime { get => _endTime; set => SetProperty(ref _endTime, value); }
    public string? PlaceId { get => _placeId; set => SetProperty(ref _placeId, value); }
}

public sealed class LiveManagerWorkspaceViewModel : ViewModelBase
{
    private readonly IManagerApiService _api;
    private readonly DesktopSessionState _session;

    private string _activeSection = "DASHBOARD";
    private string _bannerMessage = string.Empty;
    private string _bannerTone = "INFO";

    // Dashboard
    private ManagerDashboardApiResponse? _dashboard;
    private ManagerLookupsApiResponse? _lookups;

    // MGR-01: Departments
    private string _departmentSearch = string.Empty;
    private string _departmentStatusFilter = "ALL";
    private int _departmentPage = 1;
    private int _departmentTotalPages = 1;
    private long _departmentTotalCount;
    private ManagerDepartmentSummaryApiDto? _selectedDepartment;
    private ManagerDepartmentDetailApiResponse? _selectedDepartmentDetail;

    private string _newDeptCode = string.Empty;
    private string _newDeptName = string.Empty;
    private string _newDeptDomain = string.Empty;
    private string _newDeptDescription = string.Empty;
    private string _editDeptName = string.Empty;
    private string _editDeptDomain = string.Empty;
    private string _editDeptDescription = string.Empty;
    private string _assignStaffPosition = "TRUONG_BAN";
    private ManagerStaffLookupApiDto? _selectedDeptStaffCandidate;
    private string _assignStaffNote = string.Empty;

    // MGR-02: Tours
    private string _tourSearch = string.Empty;
    private string _tourStatusFilter = "ALL";
    private int _tourPage = 1;
    private int _tourTotalPages = 1;
    private long _tourTotalCount;
    private ManagerTourSummaryApiDto? _selectedTour;
    private ManagerTourDetailApiResponse? _selectedTourDetail;

    private bool _isEditingExistingTour;
    private string _tourCodeInput = string.Empty;
    private string _tourNameInput = string.Empty;
    private string _tourShortDescInput = string.Empty;
    private string _tourDaysInput = "3";
    private string _tourNightsInput = "2";
    private string _tourAdultPriceInput = "2990000";
    private string _tourChildPriceInput = "1990000";
    private string _tourMinGuestsInput = "1";
    private string _tourMaxGuestsInput = "20";
    private string _tourCoverImageUrlInput = string.Empty;
    private ManagerLookupOptionApiDto? _tourDepartmentInput;
    private ManagerLookupOptionApiDto? _tourTypeInput;

    // MGR-03: Departures
    private string _departureSearch = string.Empty;
    private string _departureStatusFilter = "ALL";
    private int _departurePage = 1;
    private int _departureTotalPages = 1;
    private long _departureTotalCount;
    private ManagerDepartureSummaryApiDto? _selectedDeparture;
    private ManagerDepartureDetailApiResponse? _selectedDepartureDetail;

    private string _depCodeInput = string.Empty;
    private ManagerTourSummaryApiDto? _depTourInput;
    private DateTime? _depStartDateInput = DateTime.Today.AddDays(14);
    private DateTime? _depEndDateInput = DateTime.Today.AddDays(16);
    private string _depMaxCapacityInput = "20";
    private string _depAdultPriceInput = "2990000";
    private string _depChildPriceInput = "1990000";
    private string _depInitialStatusInput = "MO_DANG_KY";
    private string _depTargetStatusInput = string.Empty;

    private ManagerStaffLookupApiDto? _selectedGuideCandidate;
    private string _assignGuideRole = "HDV_CHINH";
    private string _assignGuideNote = string.Empty;

    public LiveManagerWorkspaceViewModel(IManagerApiService api, DesktopSessionState session)
    {
        _api = api ?? throw new ArgumentNullException(nameof(api));
        _session = session ?? throw new ArgumentNullException(nameof(session));

        PageTitle = "Phân hệ Quản lý tổng — QUAN_LY_TONG";
        PageSubtitle = $"Kết nối trực tiếp {_session.ApiBaseUrl} • Phòng ban, sản phẩm tour & đợt khởi hành";

        DepartmentStatusFilterOptions = ["ALL", "HOAT_DONG", "NGUNG_HOAT_DONG"];
        DepartmentPositionOptions = ["TRUONG_BAN", "HDV"];
        TourStatusFilterOptions = ["ALL", "NHAP", "CHO_DUYET", "DA_DUYET", "TU_CHOI", "CONG_KHAI", "NGUNG_BAN"];
        DepartureStatusFilterOptions = ["ALL", "MOI_TAO", "MO_DANG_KY", "DA_DAY", "DONG_DANG_KY", "DA_KHOI_HANH", "DANG_DI", "DA_HOAN_THANH", "DA_HUY"];
        DepartureCreateStatusOptions = ["MO_DANG_KY", "MOI_TAO"];
        GuideRoleOptions = ["HDV_CHINH", "HDV_PHU", "HDV"];

        // Observable Collections
        TourStatusSummaryLines = new ObservableCollection<KeyValueDisplayItem>();
        DashboardRecentTours = new ObservableCollection<ManagerTourSummaryApiDto>();
        DashboardUpcomingDepartures = new ObservableCollection<ManagerDepartureSummaryApiDto>();

        LookupDepartments = new ObservableCollection<ManagerLookupOptionApiDto>();
        LookupTourTypes = new ObservableCollection<ManagerLookupOptionApiDto>();
        LookupPlaces = new ObservableCollection<ManagerPlaceLookupApiDto>();
        DepartmentStaffCandidates = new ObservableCollection<ManagerStaffLookupApiDto>();
        GuideCandidates = new ObservableCollection<ManagerStaffLookupApiDto>();

        Departments = new ObservableCollection<ManagerDepartmentSummaryApiDto>();
        DepartmentAssignments = new ObservableCollection<ManagerDepartmentAssignmentApiDto>();

        Tours = new ObservableCollection<ManagerTourSummaryApiDto>();
        TourPlaces = new ObservableCollection<ManagerTourPlaceApiDto>();
        TourDeparturesBrief = new ObservableCollection<ManagerTourDepartureBriefApiDto>();
        TourHistory = new ObservableCollection<ManagerTourHistoryItemApiDto>();

        Departures = new ObservableCollection<ManagerDepartureSummaryApiDto>();
        DepartureAllowedTransitions = new ObservableCollection<string>();
        DepartureGuideAssignments = new ObservableCollection<ManagerDepartureGuideAssignmentApiDto>();
        ItineraryRows = new ObservableCollection<EditableItineraryRow>();

        // Navigation & session commands
        SelectSectionCommand = new AsyncRelayCommand<string>(SelectSectionAsync);
        RefreshCurrentSectionCommand = new AsyncRelayCommand(RefreshCurrentSectionAsync);
        SwitchRoleCommand = new RelayCommand(() => SwitchRoleRequested?.Invoke(this, EventArgs.Empty));
        SignOutCommand = new RelayCommand(() => SignOutRequested?.Invoke(this, EventArgs.Empty));

        // MGR-01 commands
        SearchDepartmentsCommand = new AsyncRelayCommand(async () => { _departmentPage = 1; await LoadDepartmentsAsync(); });
        PrevDepartmentsPageCommand = new AsyncRelayCommand(async () => { if (_departmentPage > 1) { _departmentPage--; await LoadDepartmentsAsync(); } });
        NextDepartmentsPageCommand = new AsyncRelayCommand(async () => { if (_departmentPage < _departmentTotalPages) { _departmentPage++; await LoadDepartmentsAsync(); } });
        CreateDepartmentCommand = new AsyncRelayCommand(CreateDepartmentAsync);
        UpdateDepartmentCommand = new AsyncRelayCommand(UpdateDepartmentAsync);
        ToggleDepartmentStatusCommand = new AsyncRelayCommand(ToggleDepartmentStatusAsync);
        AssignDepartmentStaffCommand = new AsyncRelayCommand(AssignDepartmentStaffAsync);
        EndDepartmentAssignmentCommand = new AsyncRelayCommand<string>(EndDepartmentAssignmentAsync);

        // MGR-02 commands
        SearchToursCommand = new AsyncRelayCommand(async () => { _tourPage = 1; await LoadToursAsync(); });
        PrevToursPageCommand = new AsyncRelayCommand(async () => { if (_tourPage > 1) { _tourPage--; await LoadToursAsync(); } });
        NextToursPageCommand = new AsyncRelayCommand(async () => { if (_tourPage < _tourTotalPages) { _tourPage++; await LoadToursAsync(); } });
        PrepareNewTourFormCommand = new RelayCommand(PrepareNewTourForm);
        LoadSelectedTourIntoFormCommand = new RelayCommand(LoadSelectedTourIntoForm);
        SaveTourFormCommand = new AsyncRelayCommand(SaveTourFormAsync);
        SubmitSelectedTourCommand = new AsyncRelayCommand(() => RunTourTransitionAsync("submit"));
        PublishSelectedTourCommand = new AsyncRelayCommand(() => RunTourTransitionAsync("publish"));
        DiscontinueSelectedTourCommand = new AsyncRelayCommand(() => RunTourTransitionAsync("discontinue"));
        ReturnSelectedTourToDraftCommand = new AsyncRelayCommand(() => RunTourTransitionAsync("return-to-draft"));

        // MGR-03 commands
        SearchDeparturesCommand = new AsyncRelayCommand(async () => { _departurePage = 1; await LoadDeparturesAsync(); });
        PrevDeparturesPageCommand = new AsyncRelayCommand(async () => { if (_departurePage > 1) { _departurePage--; await LoadDeparturesAsync(); } });
        NextDeparturesPageCommand = new AsyncRelayCommand(async () => { if (_departurePage < _departureTotalPages) { _departurePage++; await LoadDeparturesAsync(); } });
        CreateDepartureCommand = new AsyncRelayCommand(CreateDepartureAsync);
        UpdateDepartureStatusCommand = new AsyncRelayCommand(UpdateDepartureStatusAsync);
        AddItineraryRowCommand = new RelayCommand(AddItineraryRow);
        RemoveItineraryRowCommand = new RelayCommand<EditableItineraryRow>(row => { if (row is not null) ItineraryRows.Remove(row); });
        SaveItineraryCommand = new AsyncRelayCommand(SaveItineraryAsync);
        AssignGuideCommand = new AsyncRelayCommand(AssignGuideAsync);
        CancelGuideAssignmentCommand = new AsyncRelayCommand<string>(CancelGuideAssignmentAsync);
    }

    public event EventHandler? SwitchRoleRequested;
    public event EventHandler? SignOutRequested;
    public event EventHandler<string>? SessionExpired;

    public string CurrentUsername => _session.User.Username;
    public string CurrentEmail => _session.User.Email;
    public string ApiBaseUrl => _session.ApiBaseUrl;
    public bool CanSwitchRole => _session.User.Roles.Count > 1;

    public IReadOnlyList<string> DepartmentStatusFilterOptions { get; }
    public IReadOnlyList<string> DepartmentPositionOptions { get; }
    public IReadOnlyList<string> TourStatusFilterOptions { get; }
    public IReadOnlyList<string> DepartureStatusFilterOptions { get; }
    public IReadOnlyList<string> DepartureCreateStatusOptions { get; }
    public IReadOnlyList<string> GuideRoleOptions { get; }

    public ObservableCollection<KeyValueDisplayItem> TourStatusSummaryLines { get; }
    public ObservableCollection<ManagerTourSummaryApiDto> DashboardRecentTours { get; }
    public ObservableCollection<ManagerDepartureSummaryApiDto> DashboardUpcomingDepartures { get; }

    public ObservableCollection<ManagerLookupOptionApiDto> LookupDepartments { get; }
    public ObservableCollection<ManagerLookupOptionApiDto> LookupTourTypes { get; }
    public ObservableCollection<ManagerPlaceLookupApiDto> LookupPlaces { get; }
    public ObservableCollection<ManagerStaffLookupApiDto> DepartmentStaffCandidates { get; }
    public ObservableCollection<ManagerStaffLookupApiDto> GuideCandidates { get; }

    public ObservableCollection<ManagerDepartmentSummaryApiDto> Departments { get; }
    public ObservableCollection<ManagerDepartmentAssignmentApiDto> DepartmentAssignments { get; }

    public ObservableCollection<ManagerTourSummaryApiDto> Tours { get; }
    public ObservableCollection<ManagerTourPlaceApiDto> TourPlaces { get; }
    public ObservableCollection<ManagerTourDepartureBriefApiDto> TourDeparturesBrief { get; }
    public ObservableCollection<ManagerTourHistoryItemApiDto> TourHistory { get; }

    public ObservableCollection<ManagerDepartureSummaryApiDto> Departures { get; }
    public ObservableCollection<string> DepartureAllowedTransitions { get; }
    public ObservableCollection<ManagerDepartureGuideAssignmentApiDto> DepartureGuideAssignments { get; }
    public ObservableCollection<EditableItineraryRow> ItineraryRows { get; }

    public string ActiveSection
    {
        get => _activeSection;
        private set
        {
            if (SetProperty(ref _activeSection, value))
            {
                OnPropertyChanged(nameof(ActiveSectionTitle));
                OnPropertyChanged(nameof(IsDashboardSection));
                OnPropertyChanged(nameof(IsDepartmentsSection));
                OnPropertyChanged(nameof(IsToursSection));
                OnPropertyChanged(nameof(IsDeparturesSection));
            }
        }
    }

    public string ActiveSectionTitle => ActiveSection switch
    {
        "DEPARTMENTS" => "MGR-01 • Phòng ban & Phân công nhân sự",
        "TOURS" => "MGR-02 • Sản phẩm tour & Vòng đời",
        "DEPARTURES" => "MGR-03 • Đợt khởi hành, Lịch trình & Phân công HDV",
        _ => "Tổng quan Quản lý tổng"
    };

    public bool IsDashboardSection => ActiveSection == "DASHBOARD";
    public bool IsDepartmentsSection => ActiveSection == "DEPARTMENTS";
    public bool IsToursSection => ActiveSection == "TOURS";
    public bool IsDeparturesSection => ActiveSection == "DEPARTURES";

    public string BannerMessage
    {
        get => _bannerMessage;
        private set
        {
            if (SetProperty(ref _bannerMessage, value))
            {
                OnPropertyChanged(nameof(HasBanner));
            }
        }
    }

    public string BannerTone { get => _bannerTone; private set => SetProperty(ref _bannerTone, value); }
    public bool HasBanner => !string.IsNullOrWhiteSpace(BannerMessage);

    public ManagerDashboardApiResponse? Dashboard { get => _dashboard; private set => SetProperty(ref _dashboard, value); }

    // MGR-01 properties
    public string DepartmentSearch { get => _departmentSearch; set => SetProperty(ref _departmentSearch, value); }
    public string DepartmentStatusFilter { get => _departmentStatusFilter; set => SetProperty(ref _departmentStatusFilter, value); }
    public string DepartmentsPaginationText => $"Trang {_departmentPage}/{Math.Max(1, _departmentTotalPages)} • {_departmentTotalCount} phòng ban";

    public ManagerDepartmentSummaryApiDto? SelectedDepartment
    {
        get => _selectedDepartment;
        set
        {
            if (SetProperty(ref _selectedDepartment, value) && value is not null)
            {
                _ = LoadDepartmentDetailAsync(value.DepartmentId);
            }
        }
    }

    public ManagerDepartmentDetailApiResponse? SelectedDepartmentDetail
    {
        get => _selectedDepartmentDetail;
        private set
        {
            if (SetProperty(ref _selectedDepartmentDetail, value))
            {
                OnPropertyChanged(nameof(HasSelectedDepartmentDetail));
                OnPropertyChanged(nameof(ToggleDepartmentStatusButtonText));
            }
        }
    }

    public bool HasSelectedDepartmentDetail => SelectedDepartmentDetail is not null;
    public string ToggleDepartmentStatusButtonText =>
        SelectedDepartmentDetail?.Status == "HOAT_DONG" ? "Ngừng hoạt động" : "Kích hoạt lại";

    public string NewDeptCode { get => _newDeptCode; set => SetProperty(ref _newDeptCode, value); }
    public string NewDeptName { get => _newDeptName; set => SetProperty(ref _newDeptName, value); }
    public string NewDeptDomain { get => _newDeptDomain; set => SetProperty(ref _newDeptDomain, value); }
    public string NewDeptDescription { get => _newDeptDescription; set => SetProperty(ref _newDeptDescription, value); }
    public string EditDeptName { get => _editDeptName; set => SetProperty(ref _editDeptName, value); }
    public string EditDeptDomain { get => _editDeptDomain; set => SetProperty(ref _editDeptDomain, value); }
    public string EditDeptDescription { get => _editDeptDescription; set => SetProperty(ref _editDeptDescription, value); }
    public string AssignStaffPosition
    {
        get => _assignStaffPosition;
        set
        {
            if (SetProperty(ref _assignStaffPosition, value))
            {
                RebuildDepartmentStaffCandidates();
            }
        }
    }
    public ManagerStaffLookupApiDto? SelectedDeptStaffCandidate { get => _selectedDeptStaffCandidate; set => SetProperty(ref _selectedDeptStaffCandidate, value); }
    public string AssignStaffNote { get => _assignStaffNote; set => SetProperty(ref _assignStaffNote, value); }

    // MGR-02 properties
    public string TourSearch { get => _tourSearch; set => SetProperty(ref _tourSearch, value); }
    public string TourStatusFilter { get => _tourStatusFilter; set => SetProperty(ref _tourStatusFilter, value); }
    public string ToursPaginationText => $"Trang {_tourPage}/{Math.Max(1, _tourTotalPages)} • {_tourTotalCount} sản phẩm tour";

    public ManagerTourSummaryApiDto? SelectedTour
    {
        get => _selectedTour;
        set
        {
            if (SetProperty(ref _selectedTour, value) && value is not null)
            {
                _ = LoadTourDetailAsync(value.TourId);
            }
        }
    }

    public ManagerTourDetailApiResponse? SelectedTourDetail
    {
        get => _selectedTourDetail;
        private set
        {
            if (SetProperty(ref _selectedTourDetail, value))
            {
                OnPropertyChanged(nameof(HasSelectedTourDetail));
                OnPropertyChanged(nameof(CanEditSelectedTour));
                OnPropertyChanged(nameof(CanSubmitSelectedTour));
                OnPropertyChanged(nameof(CanPublishSelectedTour));
                OnPropertyChanged(nameof(CanDiscontinueSelectedTour));
                OnPropertyChanged(nameof(CanReturnSelectedTourToDraft));
            }
        }
    }

    public bool HasSelectedTourDetail => SelectedTourDetail is not null;
    public bool CanEditSelectedTour => SelectedTourDetail?.CanEdit == true;
    public bool CanSubmitSelectedTour => SelectedTourDetail?.CanSubmit == true;
    public bool CanPublishSelectedTour => SelectedTourDetail?.CanPublish == true;
    public bool CanDiscontinueSelectedTour => SelectedTourDetail?.CanDiscontinue == true;
    public bool CanReturnSelectedTourToDraft => SelectedTourDetail?.CanReturnToDraft == true;

    public bool IsEditingExistingTour
    {
        get => _isEditingExistingTour;
        private set
        {
            if (SetProperty(ref _isEditingExistingTour, value))
            {
                OnPropertyChanged(nameof(TourFormTitle));
                OnPropertyChanged(nameof(TourFormSubmitText));
                OnPropertyChanged(nameof(IsTourCodeEditable));
            }
        }
    }

    public string TourFormTitle => IsEditingExistingTour ? $"Chỉnh sửa tour {TourCodeInput}" : "Tạo sản phẩm tour mới (NHAP)";
    public string TourFormSubmitText => IsEditingExistingTour ? "Lưu thay đổi tour" : "Tạo tour nháp";
    public bool IsTourCodeEditable => !IsEditingExistingTour;

    public string TourCodeInput { get => _tourCodeInput; set => SetProperty(ref _tourCodeInput, value); }
    public string TourNameInput { get => _tourNameInput; set => SetProperty(ref _tourNameInput, value); }
    public string TourShortDescInput { get => _tourShortDescInput; set => SetProperty(ref _tourShortDescInput, value); }
    public string TourDaysInput { get => _tourDaysInput; set => SetProperty(ref _tourDaysInput, value); }
    public string TourNightsInput { get => _tourNightsInput; set => SetProperty(ref _tourNightsInput, value); }
    public string TourAdultPriceInput { get => _tourAdultPriceInput; set => SetProperty(ref _tourAdultPriceInput, value); }
    public string TourChildPriceInput { get => _tourChildPriceInput; set => SetProperty(ref _tourChildPriceInput, value); }
    public string TourMinGuestsInput { get => _tourMinGuestsInput; set => SetProperty(ref _tourMinGuestsInput, value); }
    public string TourMaxGuestsInput { get => _tourMaxGuestsInput; set => SetProperty(ref _tourMaxGuestsInput, value); }
    public string TourCoverImageUrlInput { get => _tourCoverImageUrlInput; set => SetProperty(ref _tourCoverImageUrlInput, value); }
    public ManagerLookupOptionApiDto? TourDepartmentInput { get => _tourDepartmentInput; set => SetProperty(ref _tourDepartmentInput, value); }
    public ManagerLookupOptionApiDto? TourTypeInput { get => _tourTypeInput; set => SetProperty(ref _tourTypeInput, value); }

    // MGR-03 properties
    public string DepartureSearch { get => _departureSearch; set => SetProperty(ref _departureSearch, value); }
    public string DepartureStatusFilter { get => _departureStatusFilter; set => SetProperty(ref _departureStatusFilter, value); }
    public string DeparturesPaginationText => $"Trang {_departurePage}/{Math.Max(1, _departureTotalPages)} • {_departureTotalCount} đợt khởi hành";

    public ManagerDepartureSummaryApiDto? SelectedDeparture
    {
        get => _selectedDeparture;
        set
        {
            if (SetProperty(ref _selectedDeparture, value) && value is not null)
            {
                _ = LoadDepartureDetailAsync(value.DepartureId);
            }
        }
    }

    public ManagerDepartureDetailApiResponse? SelectedDepartureDetail
    {
        get => _selectedDepartureDetail;
        private set
        {
            if (SetProperty(ref _selectedDepartureDetail, value))
            {
                OnPropertyChanged(nameof(HasSelectedDepartureDetail));
            }
        }
    }

    public bool HasSelectedDepartureDetail => SelectedDepartureDetail is not null;

    public string DepCodeInput { get => _depCodeInput; set => SetProperty(ref _depCodeInput, value); }
    public ManagerTourSummaryApiDto? DepTourInput { get => _depTourInput; set => SetProperty(ref _depTourInput, value); }
    public DateTime? DepStartDateInput { get => _depStartDateInput; set => SetProperty(ref _depStartDateInput, value); }
    public DateTime? DepEndDateInput { get => _depEndDateInput; set => SetProperty(ref _depEndDateInput, value); }
    public string DepMaxCapacityInput { get => _depMaxCapacityInput; set => SetProperty(ref _depMaxCapacityInput, value); }
    public string DepAdultPriceInput { get => _depAdultPriceInput; set => SetProperty(ref _depAdultPriceInput, value); }
    public string DepChildPriceInput { get => _depChildPriceInput; set => SetProperty(ref _depChildPriceInput, value); }
    public string DepInitialStatusInput { get => _depInitialStatusInput; set => SetProperty(ref _depInitialStatusInput, value); }
    public string DepTargetStatusInput { get => _depTargetStatusInput; set => SetProperty(ref _depTargetStatusInput, value); }

    public ManagerStaffLookupApiDto? SelectedGuideCandidate { get => _selectedGuideCandidate; set => SetProperty(ref _selectedGuideCandidate, value); }
    public string AssignGuideRole { get => _assignGuideRole; set => SetProperty(ref _assignGuideRole, value); }
    public string AssignGuideNote { get => _assignGuideNote; set => SetProperty(ref _assignGuideNote, value); }

    // Commands
    public AsyncRelayCommand<string> SelectSectionCommand { get; }
    public AsyncRelayCommand RefreshCurrentSectionCommand { get; }
    public RelayCommand SwitchRoleCommand { get; }
    public RelayCommand SignOutCommand { get; }

    public AsyncRelayCommand SearchDepartmentsCommand { get; }
    public AsyncRelayCommand PrevDepartmentsPageCommand { get; }
    public AsyncRelayCommand NextDepartmentsPageCommand { get; }
    public AsyncRelayCommand CreateDepartmentCommand { get; }
    public AsyncRelayCommand UpdateDepartmentCommand { get; }
    public AsyncRelayCommand ToggleDepartmentStatusCommand { get; }
    public AsyncRelayCommand AssignDepartmentStaffCommand { get; }
    public AsyncRelayCommand<string> EndDepartmentAssignmentCommand { get; }

    public AsyncRelayCommand SearchToursCommand { get; }
    public AsyncRelayCommand PrevToursPageCommand { get; }
    public AsyncRelayCommand NextToursPageCommand { get; }
    public RelayCommand PrepareNewTourFormCommand { get; }
    public RelayCommand LoadSelectedTourIntoFormCommand { get; }
    public AsyncRelayCommand SaveTourFormCommand { get; }
    public AsyncRelayCommand SubmitSelectedTourCommand { get; }
    public AsyncRelayCommand PublishSelectedTourCommand { get; }
    public AsyncRelayCommand DiscontinueSelectedTourCommand { get; }
    public AsyncRelayCommand ReturnSelectedTourToDraftCommand { get; }

    public AsyncRelayCommand SearchDeparturesCommand { get; }
    public AsyncRelayCommand PrevDeparturesPageCommand { get; }
    public AsyncRelayCommand NextDeparturesPageCommand { get; }
    public AsyncRelayCommand CreateDepartureCommand { get; }
    public AsyncRelayCommand UpdateDepartureStatusCommand { get; }
    public RelayCommand AddItineraryRowCommand { get; }
    public RelayCommand<EditableItineraryRow> RemoveItineraryRowCommand { get; }
    public AsyncRelayCommand SaveItineraryCommand { get; }
    public AsyncRelayCommand AssignGuideCommand { get; }
    public AsyncRelayCommand<string> CancelGuideAssignmentCommand { get; }

    public async Task InitializeAsync()
    {
        await LoadLookupsAsync();
        await LoadDashboardAsync();
    }

    public async Task SelectSectionAsync(string? section)
    {
        if (string.IsNullOrWhiteSpace(section))
        {
            return;
        }

        ActiveSection = section.Trim().ToUpperInvariant();
        ClearBanner();
        await RefreshCurrentSectionAsync();
    }

    public Task RefreshCurrentSectionAsync() => ActiveSection switch
    {
        "DEPARTMENTS" => LoadDepartmentsAsync(),
        "TOURS" => LoadToursAsync(),
        "DEPARTURES" => LoadDeparturesSectionAsync(),
        _ => LoadDashboardAsync()
    };

    public async Task LoadLookupsAsync()
    {
        try
        {
            _lookups = await _api.GetLookupsAsync();
            ReplaceItems(LookupDepartments, _lookups.Departments);
            ReplaceItems(LookupTourTypes, _lookups.TourTypes);
            ReplaceItems(LookupPlaces, _lookups.Places);
            ReplaceItems(GuideCandidates, _lookups.GuideCandidates);
            RebuildDepartmentStaffCandidates();

            TourDepartmentInput ??= LookupDepartments.FirstOrDefault();
            TourTypeInput ??= LookupTourTypes.FirstOrDefault();
            SelectedGuideCandidate ??= GuideCandidates.FirstOrDefault();
        }
        catch (DesktopApiException ex)
        {
            HandleApiError(ex);
        }
    }

    public async Task LoadDashboardAsync()
    {
        await ExecuteBusyAsync(async () =>
        {
            var data = await _api.GetDashboardAsync();
            Dashboard = data;
            ReplaceItems(TourStatusSummaryLines, data.TourCountsByStatus.Select(kv => new KeyValueDisplayItem(kv.Key, kv.Value.ToString(CultureInfo.InvariantCulture))));
            ReplaceItems(DashboardRecentTours, data.RecentTours);
            ReplaceItems(DashboardUpcomingDepartures, data.UpcomingDepartures);
        });
    }

    // ===== MGR-01 =====

    public async Task LoadDepartmentsAsync()
    {
        await ExecuteBusyAsync(async () =>
        {
            var statusParam = DepartmentStatusFilter == "ALL" ? null : DepartmentStatusFilter;
            var res = await _api.GetDepartmentsAsync(DepartmentSearch, statusParam, _departmentPage, 20);
            _departmentTotalCount = res.TotalCount;
            _departmentTotalPages = Math.Max(1, res.TotalPages);
            ReplaceItems(Departments, res.Items);
            OnPropertyChanged(nameof(DepartmentsPaginationText));

            if (SelectedDepartmentDetail is not null)
            {
                await LoadDepartmentDetailCoreAsync(SelectedDepartmentDetail.DepartmentId);
            }
            else if (res.Items.Count > 0)
            {
                await LoadDepartmentDetailCoreAsync(res.Items[0].DepartmentId);
            }
        });
    }

    public Task LoadDepartmentDetailAsync(string departmentId) =>
        ExecuteBusyAsync(() => LoadDepartmentDetailCoreAsync(departmentId));

    private async Task LoadDepartmentDetailCoreAsync(string departmentId)
    {
        var detail = await _api.GetDepartmentDetailAsync(departmentId);
        SelectedDepartmentDetail = detail;
        EditDeptName = detail.Name;
        EditDeptDomain = detail.DomainArea ?? string.Empty;
        EditDeptDescription = detail.Description ?? string.Empty;
        ReplaceItems(DepartmentAssignments, detail.Assignments);
    }

    public async Task CreateDepartmentAsync()
    {
        if (string.IsNullOrWhiteSpace(NewDeptCode) || string.IsNullOrWhiteSpace(NewDeptName))
        {
            SetBanner("Vui lòng nhập đầy đủ Mã phòng ban và Tên phòng ban.", "WARNING");
            return;
        }

        await ExecuteBusyAsync(async () =>
        {
            var created = await _api.CreateDepartmentAsync(new CreateManagerDepartmentApiRequest(
                NewDeptCode.Trim(),
                NewDeptName.Trim(),
                NullIfBlank(NewDeptDescription),
                NullIfBlank(NewDeptDomain)));
            NewDeptCode = string.Empty;
            NewDeptName = string.Empty;
            NewDeptDomain = string.Empty;
            NewDeptDescription = string.Empty;
            SetBanner($"Đã tạo phòng ban {created.Code} — {created.Name}.", "SUCCESS");
            await LoadLookupsAsync();
            await LoadDepartmentsAsync();
            await LoadDepartmentDetailCoreAsync(created.DepartmentId);
        });
    }

    public async Task UpdateDepartmentAsync()
    {
        if (SelectedDepartmentDetail is null)
        {
            SetBanner("Chọn một phòng ban trước khi lưu thay đổi.", "WARNING");
            return;
        }
        if (string.IsNullOrWhiteSpace(EditDeptName))
        {
            SetBanner("Tên phòng ban không được để trống.", "WARNING");
            return;
        }

        await ExecuteBusyAsync(async () =>
        {
            var updated = await _api.UpdateDepartmentAsync(
                SelectedDepartmentDetail.DepartmentId,
                new UpdateManagerDepartmentApiRequest(
                    EditDeptName.Trim(),
                    NullIfBlank(EditDeptDescription),
                    NullIfBlank(EditDeptDomain)));
            SetBanner($"Đã cập nhật phòng ban {updated.Code}.", "SUCCESS");
            await LoadDepartmentsAsync();
        });
    }

    public async Task ToggleDepartmentStatusAsync()
    {
        if (SelectedDepartmentDetail is null)
        {
            return;
        }

        var nextStatus = SelectedDepartmentDetail.Status == "HOAT_DONG" ? "NGUNG_HOAT_DONG" : "HOAT_DONG";
        await ExecuteBusyAsync(async () =>
        {
            var updated = await _api.UpdateDepartmentStatusAsync(SelectedDepartmentDetail.DepartmentId, nextStatus);
            SetBanner($"Đã đổi trạng thái phòng ban {updated.Code} sang {updated.Status}.", "SUCCESS");
            await LoadDepartmentsAsync();
        });
    }

    public async Task AssignDepartmentStaffAsync()
    {
        if (SelectedDepartmentDetail is null)
        {
            SetBanner("Vui lòng chọn phòng ban cần phân công.", "WARNING");
            return;
        }
        if (SelectedDeptStaffCandidate is null)
        {
            SetBanner("Vui lòng chọn nhân sự để phân công.", "WARNING");
            return;
        }

        await ExecuteBusyAsync(async () =>
        {
            var assigned = await _api.AssignDepartmentStaffAsync(
                SelectedDepartmentDetail.DepartmentId,
                new AssignDepartmentStaffApiRequest(
                    SelectedDeptStaffCandidate.StaffProfileId,
                    AssignStaffPosition,
                    NullIfBlank(AssignStaffNote)));
            AssignStaffNote = string.Empty;
            SetBanner($"Đã phân công {assigned.StaffName} ({assigned.Position}).", "SUCCESS");
            await LoadDepartmentDetailCoreAsync(SelectedDepartmentDetail.DepartmentId);
        });
    }

    public async Task EndDepartmentAssignmentAsync(string? assignmentId)
    {
        if (SelectedDepartmentDetail is null || string.IsNullOrWhiteSpace(assignmentId))
        {
            return;
        }

        await ExecuteBusyAsync(async () =>
        {
            var ended = await _api.EndDepartmentAssignmentAsync(SelectedDepartmentDetail.DepartmentId, assignmentId);
            SetBanner($"Đã kết thúc phân công của {ended.StaffName}.", "SUCCESS");
            await LoadDepartmentDetailCoreAsync(SelectedDepartmentDetail.DepartmentId);
        });
    }

    // ===== MGR-02 =====

    public async Task LoadToursAsync()
    {
        await ExecuteBusyAsync(async () =>
        {
            var statusParam = TourStatusFilter == "ALL" ? null : TourStatusFilter;
            var res = await _api.GetToursAsync(statusParam, departmentId: null, tourTypeId: null, search: TourSearch, page: _tourPage, pageSize: 20);
            _tourTotalCount = res.TotalCount;
            _tourTotalPages = Math.Max(1, res.TotalPages);
            ReplaceItems(Tours, res.Items);
            OnPropertyChanged(nameof(ToursPaginationText));

            if (DepTourInput is null && res.Items.Count > 0)
            {
                DepTourInput = res.Items[0];
            }

            if (SelectedTourDetail is not null)
            {
                await LoadTourDetailCoreAsync(SelectedTourDetail.TourId);
            }
            else if (res.Items.Count > 0)
            {
                await LoadTourDetailCoreAsync(res.Items[0].TourId);
            }
        });
    }

    public Task LoadTourDetailAsync(string tourId) =>
        ExecuteBusyAsync(() => LoadTourDetailCoreAsync(tourId));

    private async Task LoadTourDetailCoreAsync(string tourId)
    {
        var detail = await _api.GetTourDetailAsync(tourId);
        SelectedTourDetail = detail;
        ReplaceItems(TourPlaces, detail.Places);
        ReplaceItems(TourDeparturesBrief, detail.Departures);
        ReplaceItems(TourHistory, detail.History);
    }

    public void PrepareNewTourForm()
    {
        IsEditingExistingTour = false;
        TourCodeInput = string.Empty;
        TourNameInput = string.Empty;
        TourShortDescInput = string.Empty;
        TourDaysInput = "3";
        TourNightsInput = "2";
        TourAdultPriceInput = "2990000";
        TourChildPriceInput = "1990000";
        TourMinGuestsInput = "1";
        TourMaxGuestsInput = "20";
        TourCoverImageUrlInput = string.Empty;
        TourDepartmentInput = LookupDepartments.FirstOrDefault();
        TourTypeInput = LookupTourTypes.FirstOrDefault();
    }

    public void LoadSelectedTourIntoForm()
    {
        if (SelectedTourDetail is null)
        {
            SetBanner("Chọn một tour để nạp vào form chỉnh sửa.", "WARNING");
            return;
        }
        if (!SelectedTourDetail.CanEdit)
        {
            SetBanner($"Tour ở trạng thái {SelectedTourDetail.Status} không được phép chỉnh sửa.", "WARNING");
            return;
        }

        IsEditingExistingTour = true;
        TourCodeInput = SelectedTourDetail.Code;
        TourNameInput = SelectedTourDetail.Name;
        TourShortDescInput = SelectedTourDetail.ShortDescription ?? string.Empty;
        TourDaysInput = SelectedTourDetail.Days.ToString(CultureInfo.InvariantCulture);
        TourNightsInput = SelectedTourDetail.Nights.ToString(CultureInfo.InvariantCulture);
        TourAdultPriceInput = SelectedTourDetail.AdultPrice.ToString("0", CultureInfo.InvariantCulture);
        TourChildPriceInput = SelectedTourDetail.ChildPrice?.ToString("0", CultureInfo.InvariantCulture) ?? string.Empty;
        TourMinGuestsInput = SelectedTourDetail.MinGuests.ToString(CultureInfo.InvariantCulture);
        TourMaxGuestsInput = SelectedTourDetail.MaxGuests?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;
        TourCoverImageUrlInput = SelectedTourDetail.CoverImageUrl ?? string.Empty;
        TourDepartmentInput = LookupDepartments.FirstOrDefault(d => d.Id == SelectedTourDetail.DepartmentId) ?? LookupDepartments.FirstOrDefault();
        TourTypeInput = LookupTourTypes.FirstOrDefault(t => t.Id == SelectedTourDetail.TourTypeId) ?? LookupTourTypes.FirstOrDefault();
    }

    public async Task UploadTourCoverImageAsync(string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
        {
            return;
        }

        await ExecuteBusyAsync(async () =>
        {
            var uploaded = await _api.UploadTourImageAsync(filePath);
            TourCoverImageUrlInput = uploaded.Url;
            SetBanner($"Đã tải ảnh bìa lên: {uploaded.Url}", "SUCCESS");
        });
    }

    public async Task SaveTourFormAsync()
    {
        if (string.IsNullOrWhiteSpace(TourNameInput))
        {
            SetBanner("Tên tour không được để trống.", "WARNING");
            return;
        }
        if (!IsEditingExistingTour && string.IsNullOrWhiteSpace(TourCodeInput))
        {
            SetBanner("Mã tour không được để trống khi tạo mới.", "WARNING");
            return;
        }
        if (TourDepartmentInput is null || TourTypeInput is null)
        {
            SetBanner("Vui lòng chọn Phòng ban và Loại tour.", "WARNING");
            return;
        }
        if (!TryParsePositiveInt(TourDaysInput, out var days) ||
            !TryParseNonNegativeInt(TourNightsInput, out var nights) ||
            !TryParsePositiveDecimal(TourAdultPriceInput, out var adultPrice) ||
            !TryParsePositiveInt(TourMinGuestsInput, out var minGuests))
        {
            SetBanner("Số ngày, số đêm, giá người lớn hoặc số khách tối thiểu không hợp lệ.", "WARNING");
            return;
        }

        decimal? childPrice = null;
        if (!string.IsNullOrWhiteSpace(TourChildPriceInput))
        {
            if (!decimal.TryParse(TourChildPriceInput.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var parsedChild) || parsedChild < 0)
            {
                SetBanner("Giá trẻ em không hợp lệ.", "WARNING");
                return;
            }
            childPrice = parsedChild;
        }

        int? maxGuests = null;
        if (!string.IsNullOrWhiteSpace(TourMaxGuestsInput))
        {
            if (!TryParsePositiveInt(TourMaxGuestsInput, out var parsedMax))
            {
                SetBanner("Số khách tối đa không hợp lệ.", "WARNING");
                return;
            }
            maxGuests = parsedMax;
        }

        await ExecuteBusyAsync(async () =>
        {
            if (IsEditingExistingTour && SelectedTourDetail is not null)
            {
                var updated = await _api.UpdateTourAsync(
                    SelectedTourDetail.TourId,
                    new UpdateManagerTourApiRequest(
                        TourNameInput.Trim(),
                        NullIfBlank(TourShortDescInput),
                        SelectedTourDetail.Description,
                        days,
                        nights,
                        adultPrice,
                        childPrice,
                        SelectedTourDetail.InfantPrice,
                        minGuests,
                        maxGuests,
                        TourTypeInput.Id,
                        TourDepartmentInput.Id,
                        NullIfBlank(TourCoverImageUrlInput),
                        SelectedTourDetail.Images.Select(i => new ManagerTourImageApiRequest(i.Url, i.Title, i.Caption, i.Placement, i.Order)).ToList(),
                        SelectedTourDetail.Places.Select(p => new ManagerTourPlaceApiRequest(p.PlaceId, p.Order, p.Note)).ToList()));
                SetBanner($"Đã cập nhật tour {updated.Code}.", "SUCCESS");
                await LoadToursAsync();
                await LoadTourDetailCoreAsync(updated.TourId);
            }
            else
            {
                var created = await _api.CreateTourAsync(
                    new CreateManagerTourApiRequest(
                        TourCodeInput.Trim(),
                        TourNameInput.Trim(),
                        NullIfBlank(TourShortDescInput),
                        Description: null,
                        days,
                        nights,
                        adultPrice,
                        childPrice,
                        InfantPrice: null,
                        minGuests,
                        maxGuests,
                        TourTypeInput.Id,
                        TourDepartmentInput.Id,
                        NullIfBlank(TourCoverImageUrlInput),
                        Images: [],
                        Places: []));
                SetBanner($"Đã tạo tour nháp {created.Code}.", "SUCCESS");
                PrepareNewTourForm();
                await LoadToursAsync();
                await LoadTourDetailCoreAsync(created.TourId);
            }
        });
    }

    public async Task RunTourTransitionAsync(string action)
    {
        if (SelectedTourDetail is null)
        {
            return;
        }

        await ExecuteBusyAsync(async () =>
        {
            var res = await _api.TriggerTourActionAsync(SelectedTourDetail.TourId, action);
            SetBanner(res.Message, "SUCCESS");
            await LoadToursAsync();
            await LoadTourDetailCoreAsync(res.TourId);
        });
    }

    // ===== MGR-03 =====

    private async Task LoadDeparturesSectionAsync()
    {
        await ExecuteBusyAsync(async () =>
        {
            if (Tours.Count == 0)
            {
                var toursRes = await _api.GetToursAsync(page: 1, pageSize: 50);
                ReplaceItems(Tours, toursRes.Items);
                DepTourInput ??= Tours.FirstOrDefault();
            }

            await LoadDeparturesCoreAsync();
        });
    }

    public Task LoadDeparturesAsync() => ExecuteBusyAsync(LoadDeparturesCoreAsync);

    private async Task LoadDeparturesCoreAsync()
    {
        var statusParam = DepartureStatusFilter == "ALL" ? null : DepartureStatusFilter;
        var res = await _api.GetDeparturesAsync(
            tourId: null,
            status: statusParam,
            fromDate: null,
            toDate: null,
            search: DepartureSearch,
            page: _departurePage,
            pageSize: 20);
        _departureTotalCount = res.TotalCount;
        _departureTotalPages = Math.Max(1, res.TotalPages);
        ReplaceItems(Departures, res.Items);
        OnPropertyChanged(nameof(DeparturesPaginationText));

        if (SelectedDepartureDetail is not null)
        {
            await LoadDepartureDetailCoreAsync(SelectedDepartureDetail.DepartureId);
        }
        else if (res.Items.Count > 0)
        {
            await LoadDepartureDetailCoreAsync(res.Items[0].DepartureId);
        }
    }

    public Task LoadDepartureDetailAsync(string departureId) =>
        ExecuteBusyAsync(() => LoadDepartureDetailCoreAsync(departureId));

    private async Task LoadDepartureDetailCoreAsync(string departureId)
    {
        var detail = await _api.GetDepartureDetailAsync(departureId);
        SelectedDepartureDetail = detail;
        ReplaceItems(DepartureAllowedTransitions, detail.AllowedTransitions);
        DepTargetStatusInput = detail.AllowedTransitions.FirstOrDefault() ?? string.Empty;
        ReplaceItems(DepartureGuideAssignments, detail.GuideAssignments);
        ReplaceItems(ItineraryRows, detail.Itinerary.Select(i => new EditableItineraryRow
        {
            DayNumber = i.DayNumber,
            Order = i.Order,
            Title = i.Title,
            Content = i.Content ?? string.Empty,
            StartTime = i.StartTime ?? string.Empty,
            EndTime = i.EndTime ?? string.Empty,
            PlaceId = i.PlaceId
        }));
    }

    public async Task CreateDepartureAsync()
    {
        if (DepTourInput is null || string.IsNullOrWhiteSpace(DepCodeInput))
        {
            SetBanner("Vui lòng chọn Tour và nhập Mã đợt khởi hành.", "WARNING");
            return;
        }
        if (!DepStartDateInput.HasValue || !DepEndDateInput.HasValue || DepEndDateInput.Value.Date < DepStartDateInput.Value.Date)
        {
            SetBanner("Ngày khởi hành / kết thúc không hợp lệ.", "WARNING");
            return;
        }
        if (!TryParsePositiveInt(DepMaxCapacityInput, out var maxCap) ||
            !TryParsePositiveDecimal(DepAdultPriceInput, out var adultPrice))
        {
            SetBanner("Sức chứa hoặc giá người lớn không hợp lệ.", "WARNING");
            return;
        }

        decimal? childPrice = null;
        if (!string.IsNullOrWhiteSpace(DepChildPriceInput) &&
            decimal.TryParse(DepChildPriceInput.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out var parsedChild) &&
            parsedChild >= 0)
        {
            childPrice = parsedChild;
        }

        await ExecuteBusyAsync(async () =>
        {
            var created = await _api.CreateDepartureAsync(new CreateManagerDepartureApiRequest(
                DepTourInput.TourId,
                DepCodeInput.Trim(),
                DateTime.SpecifyKind(DepStartDateInput.Value.Date, DateTimeKind.Utc),
                DateTime.SpecifyKind(DepEndDateInput.Value.Date, DateTimeKind.Utc),
                maxCap,
                adultPrice,
                childPrice,
                InfantPrice: null,
                DepInitialStatusInput));
            DepCodeInput = string.Empty;
            SetBanner($"Đã tạo đợt khởi hành {created.Code}.", "SUCCESS");
            await LoadDeparturesCoreAsync();
            await LoadDepartureDetailCoreAsync(created.DepartureId);
        });
    }

    public async Task UpdateDepartureStatusAsync()
    {
        if (SelectedDepartureDetail is null || string.IsNullOrWhiteSpace(DepTargetStatusInput))
        {
            SetBanner("Chọn trạng thái đích hợp lệ cho đợt khởi hành.", "WARNING");
            return;
        }

        await ExecuteBusyAsync(async () =>
        {
            var updated = await _api.UpdateDepartureStatusAsync(SelectedDepartureDetail.DepartureId, DepTargetStatusInput);
            SetBanner($"Đã chuyển trạng thái đợt {updated.Code} sang {updated.Status}.", "SUCCESS");
            await LoadDeparturesCoreAsync();
            await LoadDepartureDetailCoreAsync(updated.DepartureId);
        });
    }

    private void AddItineraryRow()
    {
        var nextOrder = ItineraryRows.Count + 1;
        ItineraryRows.Add(new EditableItineraryRow
        {
            DayNumber = Math.Max(1, ItineraryRows.LastOrDefault()?.DayNumber ?? 1),
            Order = nextOrder,
            Title = "Mốc lịch trình mới"
        });
    }

    public async Task SaveItineraryAsync()
    {
        if (SelectedDepartureDetail is null)
        {
            return;
        }

        var items = ItineraryRows
            .Select((r, idx) => new ManagerItineraryItemApiRequest(
                Math.Max(1, r.DayNumber),
                r.Title.Trim(),
                NullIfBlank(r.Content),
                r.PlaceId,
                NullIfBlank(r.StartTime),
                NullIfBlank(r.EndTime),
                r.Order > 0 ? r.Order : idx + 1))
            .ToList();

        if (items.Any(i => string.IsNullOrWhiteSpace(i.Title)))
        {
            SetBanner("Tiêu đề từng mốc lịch trình không được để trống.", "WARNING");
            return;
        }

        await ExecuteBusyAsync(async () =>
        {
            var updated = await _api.SaveDepartureItineraryAsync(
                SelectedDepartureDetail.DepartureId,
                new SaveDepartureItineraryApiRequest(items));
            SetBanner($"Đã lưu lịch trình ({updated.Itinerary.Count} mục) cho đợt {updated.Code}.", "SUCCESS");
            await LoadDepartureDetailCoreAsync(updated.DepartureId);
        });
    }

    public async Task AssignGuideAsync()
    {
        if (SelectedDepartureDetail is null || SelectedGuideCandidate is null)
        {
            SetBanner("Vui lòng chọn đợt khởi hành và Hướng dẫn viên.", "WARNING");
            return;
        }

        await ExecuteBusyAsync(async () =>
        {
            var assigned = await _api.AssignDepartureGuideAsync(
                SelectedDepartureDetail.DepartureId,
                new AssignDepartureGuideApiRequest(
                    SelectedGuideCandidate.StaffProfileId,
                    AssignGuideRole,
                    NullIfBlank(AssignGuideNote)));
            AssignGuideNote = string.Empty;
            SetBanner($"Đã phân công {assigned.StaffName} ({assigned.Role}).", "SUCCESS");
            await LoadDepartureDetailCoreAsync(SelectedDepartureDetail.DepartureId);
        });
    }

    public async Task CancelGuideAssignmentAsync(string? assignmentId)
    {
        if (SelectedDepartureDetail is null || string.IsNullOrWhiteSpace(assignmentId))
        {
            return;
        }

        await ExecuteBusyAsync(async () =>
        {
            var cancelled = await _api.CancelDepartureGuideAsync(SelectedDepartureDetail.DepartureId, assignmentId);
            SetBanner($"Đã hủy phân công HDV {cancelled.StaffName}.", "SUCCESS");
            await LoadDepartureDetailCoreAsync(SelectedDepartureDetail.DepartureId);
        });
    }

    // ===== Helpers =====

    private void RebuildDepartmentStaffCandidates()
    {
        if (_lookups is null)
        {
            return;
        }

        var source = string.Equals(AssignStaffPosition, "HDV", StringComparison.OrdinalIgnoreCase)
            ? _lookups.GuideCandidates
            : _lookups.DepartmentHeadCandidates;

        ReplaceItems(DepartmentStaffCandidates, source);
        SelectedDeptStaffCandidate = DepartmentStaffCandidates.FirstOrDefault();
    }

    private async Task ExecuteBusyAsync(Func<Task> action)
    {
        IsLoading = true;
        try
        {
            await action();
        }
        catch (DesktopApiException ex)
        {
            HandleApiError(ex);
        }
        catch (Exception ex)
        {
            SetBanner($"Lỗi không mong đợi: {ex.Message}", "ERROR");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void HandleApiError(DesktopApiException ex)
    {
        if (ex.StatusCode == 401)
        {
            SessionExpired?.Invoke(this, "Phiên đăng nhập QUAN_LY_TONG đã hết hạn. Vui lòng đăng nhập lại.");
            return;
        }

        SetBanner(ex.ToUserMessage(), ex.StatusCode == 403 ? "WARNING" : "ERROR");
    }

    private void SetBanner(string message, string tone)
    {
        BannerTone = tone;
        BannerMessage = message;
    }

    private void ClearBanner()
    {
        BannerMessage = string.Empty;
    }

    private static string? NullIfBlank(string? value) => string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static bool TryParsePositiveInt(string? raw, out int value) =>
        int.TryParse(raw?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value) && value >= 1;

    private static bool TryParseNonNegativeInt(string? raw, out int value) =>
        int.TryParse(raw?.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value) && value >= 0;

    private static bool TryParsePositiveDecimal(string? raw, out decimal value) =>
        decimal.TryParse(raw?.Trim(), NumberStyles.Number, CultureInfo.InvariantCulture, out value) && value > 0;

    private static void ReplaceItems<T>(ObservableCollection<T> target, IEnumerable<T> source)
    {
        target.Clear();
        foreach (var item in source)
        {
            target.Add(item);
        }
    }
}
