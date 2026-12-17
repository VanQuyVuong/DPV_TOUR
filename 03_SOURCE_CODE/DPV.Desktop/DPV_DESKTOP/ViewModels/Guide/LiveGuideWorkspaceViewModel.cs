using System.Collections.ObjectModel;
using DPV_DESKTOP.Commands;
using DPV_DESKTOP.Models.Api;
using DPV_DESKTOP.Services.Api;

namespace DPV_DESKTOP.ViewModels.Guide;

public sealed class LiveGuideWorkspaceViewModel : ViewModelBase
{
    private readonly IGuideApiService _guideApi;
    private readonly DesktopSessionState _session;

    private string _bannerMessage = string.Empty;
    private string _bannerTone = "INFO";

    // HDV-01 Schedule
    private bool _hasStaffProfile = true;
    private GuideStaffProfileApiDto? _guideProfile;
    private string _scopeFilter = "ACTIVE_UPCOMING";
    private string _guideRoleFilter = "ALL";
    private string _scheduleSearch = string.Empty;
    private int _schedulePage = 1;
    private int _scheduleTotalPages = 1;
    private long _scheduleTotalCount;
    private GuideAssignedDepartureItemApiDto? _selectedDeparture;

    // HDV-02 Detail & HDV-03 Passengers
    private string _detailTab = "ITINERARY";
    private GuideDepartureDetailApiResponse? _departureDetail;
    private GuideDeparturePassengersHeaderApiDto? _passengersHeader;
    private string _passengerSearch = string.Empty;
    private string _passengerTypeFilter = "ALL";
    private int _passengerPage = 1;
    private int _passengerTotalPages = 1;
    private long _passengerTotalCount;

    public LiveGuideWorkspaceViewModel(IGuideApiService guideApi, DesktopSessionState session)
    {
        _guideApi = guideApi ?? throw new ArgumentNullException(nameof(guideApi));
        _session = session ?? throw new ArgumentNullException(nameof(session));

        PageTitle = "Phân hệ Hướng dẫn viên — HDV";
        PageSubtitle = $"Kết nối trực tiếp {_session.ApiBaseUrl} • Lịch phân công & Hành khách tối thiểu";

        ScopeFilterOptions = ["ACTIVE_UPCOMING", "COMPLETED", "ALL"];
        GuideRoleFilterOptions = ["ALL", "HDV_CHINH", "HDV_PHU"];
        PassengerTypeFilterOptions = ["ALL", "NGUOI_LON", "TRE_EM", "EM_BE"];

        Departures = new ObservableCollection<GuideAssignedDepartureItemApiDto>();
        CoGuides = new ObservableCollection<GuideCoGuideApiDto>();
        DepartmentContacts = new ObservableCollection<GuideDepartmentContactApiDto>();
        Itinerary = new ObservableCollection<GuideItineraryItemApiDto>();
        TourPlaces = new ObservableCollection<GuideTourPlaceApiDto>();
        OperationalNotes = new ObservableCollection<GuideOperationalNoteApiDto>();
        Passengers = new ObservableCollection<GuidePassengerItemApiDto>();

        SearchScheduleCommand = new AsyncRelayCommand(async () => { _schedulePage = 1; await LoadScheduleAsync(); });
        PrevSchedulePageCommand = new AsyncRelayCommand(async () => { if (_schedulePage > 1) { _schedulePage--; await LoadScheduleAsync(); } });
        NextSchedulePageCommand = new AsyncRelayCommand(async () => { if (_schedulePage < _scheduleTotalPages) { _schedulePage++; await LoadScheduleAsync(); } });

        SelectDetailTabCommand = new AsyncRelayCommand<string>(SelectDetailTabAsync);
        SearchPassengersCommand = new AsyncRelayCommand(async () => { _passengerPage = 1; await LoadPassengersAsync(); });
        PrevPassengersPageCommand = new AsyncRelayCommand(async () => { if (_passengerPage > 1) { _passengerPage--; await LoadPassengersAsync(); } });
        NextPassengersPageCommand = new AsyncRelayCommand(async () => { if (_passengerPage < _passengerTotalPages) { _passengerPage++; await LoadPassengersAsync(); } });

        SwitchRoleCommand = new RelayCommand(() => SwitchRoleRequested?.Invoke(this, EventArgs.Empty));
        SignOutCommand = new RelayCommand(() => SignOutRequested?.Invoke(this, EventArgs.Empty));
    }

    public event EventHandler? SwitchRoleRequested;
    public event EventHandler? SignOutRequested;
    public event EventHandler<string>? SessionExpired;

    public string CurrentUsername => _session.User.Username;
    public string CurrentEmail => _session.User.Email;
    public string ApiBaseUrl => _session.ApiBaseUrl;
    public bool CanSwitchRole => _session.User.Roles.Count > 1;

    public IReadOnlyList<string> ScopeFilterOptions { get; }
    public IReadOnlyList<string> GuideRoleFilterOptions { get; }
    public IReadOnlyList<string> PassengerTypeFilterOptions { get; }

    public ObservableCollection<GuideAssignedDepartureItemApiDto> Departures { get; }
    public ObservableCollection<GuideCoGuideApiDto> CoGuides { get; }
    public ObservableCollection<GuideDepartmentContactApiDto> DepartmentContacts { get; }
    public ObservableCollection<GuideItineraryItemApiDto> Itinerary { get; }
    public ObservableCollection<GuideTourPlaceApiDto> TourPlaces { get; }
    public ObservableCollection<GuideOperationalNoteApiDto> OperationalNotes { get; }
    public ObservableCollection<GuidePassengerItemApiDto> Passengers { get; }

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

    public bool HasStaffProfile
    {
        get => _hasStaffProfile;
        private set
        {
            if (SetProperty(ref _hasStaffProfile, value))
            {
                OnPropertyChanged(nameof(MissingStaffProfile));
                OnPropertyChanged(nameof(GuideProfileSummary));
            }
        }
    }

    public bool MissingStaffProfile => !HasStaffProfile;

    public GuideStaffProfileApiDto? GuideProfile
    {
        get => _guideProfile;
        private set
        {
            if (SetProperty(ref _guideProfile, value))
            {
                OnPropertyChanged(nameof(GuideProfileSummary));
            }
        }
    }

    public string GuideProfileSummary => GuideProfile is null
        ? "Chưa gắn hồ sơ nhân sự (HO_SO_NHAN_SU)"
        : $"{GuideProfile.FullName} • {GuideProfile.StaffCode} ({GuideProfile.Status})";

    public string ScopeFilter { get => _scopeFilter; set => SetProperty(ref _scopeFilter, value); }
    public string GuideRoleFilter { get => _guideRoleFilter; set => SetProperty(ref _guideRoleFilter, value); }
    public string ScheduleSearch { get => _scheduleSearch; set => SetProperty(ref _scheduleSearch, value); }
    public string SchedulePaginationText => $"Trang {_schedulePage}/{Math.Max(1, _scheduleTotalPages)} • Tổng {_scheduleTotalCount} đợt được phân công";

    public GuideAssignedDepartureItemApiDto? SelectedDeparture
    {
        get => _selectedDeparture;
        set
        {
            if (SetProperty(ref _selectedDeparture, value))
            {
                if (value is not null)
                {
                    _passengerPage = 1;
                    _ = LoadSelectedDepartureDataAsync(value.DepartureId);
                }
                else
                {
                    DepartureDetail = null;
                    Passengers.Clear();
                }
            }
        }
    }

    public string DetailTab
    {
        get => _detailTab;
        private set
        {
            if (SetProperty(ref _detailTab, value))
            {
                OnPropertyChanged(nameof(IsItineraryTab));
                OnPropertyChanged(nameof(IsPassengersTab));
            }
        }
    }

    public bool IsItineraryTab => DetailTab == "ITINERARY";
    public bool IsPassengersTab => DetailTab == "PASSENGERS";

    public GuideDepartureDetailApiResponse? DepartureDetail
    {
        get => _departureDetail;
        private set
        {
            if (SetProperty(ref _departureDetail, value))
            {
                OnPropertyChanged(nameof(HasDepartureDetail));
            }
        }
    }

    public bool HasDepartureDetail => DepartureDetail is not null;

    public GuideDeparturePassengersHeaderApiDto? PassengersHeader
    {
        get => _passengersHeader;
        private set
        {
            if (SetProperty(ref _passengersHeader, value))
            {
                OnPropertyChanged(nameof(PassengersHeaderSummary));
            }
        }
    }

    public string PassengersHeaderSummary => PassengersHeader is null
        ? string.Empty
        : $"{PassengersHeader.TotalConfirmedBookings} booking hợp lệ • {PassengersHeader.TotalPassengers} hành khách (đã ẩn giá & thanh toán)";

    public string PassengerSearch { get => _passengerSearch; set => SetProperty(ref _passengerSearch, value); }
    public string PassengerTypeFilter { get => _passengerTypeFilter; set => SetProperty(ref _passengerTypeFilter, value); }
    public string PassengerPaginationText => $"Trang {_passengerPage}/{Math.Max(1, _passengerTotalPages)} • Tổng {_passengerTotalCount} hành khách";

    public AsyncRelayCommand SearchScheduleCommand { get; }
    public AsyncRelayCommand PrevSchedulePageCommand { get; }
    public AsyncRelayCommand NextSchedulePageCommand { get; }

    public AsyncRelayCommand<string> SelectDetailTabCommand { get; }
    public AsyncRelayCommand SearchPassengersCommand { get; }
    public AsyncRelayCommand PrevPassengersPageCommand { get; }
    public AsyncRelayCommand NextPassengersPageCommand { get; }

    public RelayCommand SwitchRoleCommand { get; }
    public RelayCommand SignOutCommand { get; }

    public Task InitializeAsync() => LoadScheduleAsync();

    public async Task LoadScheduleAsync()
    {
        await RunSafeAsync(async () =>
        {
            var guideRole = GuideRoleFilter == "ALL" ? null : GuideRoleFilter;
            var paged = await _guideApi.GetMyDeparturesAsync(
                scope: ScopeFilter,
                departureStatus: null,
                guideRole: guideRole,
                search: ScheduleSearch,
                page: _schedulePage,
                pageSize: 20);

            HasStaffProfile = paged.HasStaffProfile;
            GuideProfile = paged.GuideProfile;
            _scheduleTotalCount = paged.TotalCount;
            _scheduleTotalPages = Math.Max(1, paged.TotalPages);
            OnPropertyChanged(nameof(SchedulePaginationText));

            Departures.Clear();
            foreach (var item in paged.Items)
            {
                Departures.Add(item);
            }

            if (!paged.HasStaffProfile)
            {
                SetBanner(
                    "Tài khoản HDV hiện chưa được liên kết với hồ sơ nhân sự (HO_SO_NHAN_SU) và phân công dẫn tour (PHAN_CONG_HDV). Khi có dữ liệu phân công, lịch dẫn tour sẽ hiển thị ngay tại đây.",
                    "INFO");
            }
        });
    }

    public async Task LoadSelectedDepartureDataAsync(string departureId)
    {
        await RunSafeAsync(async () =>
        {
            var detail = await _guideApi.GetDepartureDetailAsync(departureId);
            DepartureDetail = detail;

            CoGuides.Clear();
            foreach (var c in detail.CoGuides) CoGuides.Add(c);

            DepartmentContacts.Clear();
            foreach (var dc in detail.DepartmentContacts) DepartmentContacts.Add(dc);

            Itinerary.Clear();
            foreach (var it in detail.Itinerary) Itinerary.Add(it);

            TourPlaces.Clear();
            foreach (var tp in detail.TourPlaces) TourPlaces.Add(tp);

            OperationalNotes.Clear();
            foreach (var note in detail.OperationalNotes) OperationalNotes.Add(note);

            await LoadPassengersInternalAsync(departureId);
        });
    }

    public async Task SelectDetailTabAsync(string? tab)
    {
        if (string.IsNullOrWhiteSpace(tab))
        {
            return;
        }

        DetailTab = tab.Trim().ToUpperInvariant();
        if (DetailTab == "PASSENGERS" && SelectedDeparture is not null)
        {
            await LoadPassengersAsync();
        }
    }

    public async Task LoadPassengersAsync()
    {
        if (SelectedDeparture is null)
        {
            return;
        }

        await RunSafeAsync(() => LoadPassengersInternalAsync(SelectedDeparture.DepartureId));
    }

    private async Task LoadPassengersInternalAsync(string departureId)
    {
        var type = PassengerTypeFilter == "ALL" ? null : PassengerTypeFilter;
        var paged = await _guideApi.GetDeparturePassengersAsync(
            departureId: departureId,
            search: PassengerSearch,
            passengerType: type,
            page: _passengerPage,
            pageSize: 25);

        PassengersHeader = paged.Departure;
        _passengerTotalCount = paged.TotalCount;
        _passengerTotalPages = Math.Max(1, paged.TotalPages);
        OnPropertyChanged(nameof(PassengerPaginationText));

        Passengers.Clear();
        foreach (var p in paged.Items)
        {
            Passengers.Add(p);
        }
    }

    private async Task RunSafeAsync(Func<Task> action)
    {
        IsLoading = true;
        try
        {
            await action();
        }
        catch (DesktopApiException ex)
        {
            if (ex.StatusCode == 401)
            {
                SessionExpired?.Invoke(this, "Phiên đăng nhập HDV đã hết hạn. Vui lòng đăng nhập lại.");
                return;
            }

            SetBanner($"[{ex.ErrorCode}] {ex.ToUserMessage()}", "ERROR");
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

    private void SetBanner(string message, string tone)
    {
        BannerTone = tone;
        BannerMessage = message;
    }
}
