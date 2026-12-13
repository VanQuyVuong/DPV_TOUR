using System.Collections.ObjectModel;
using DPV_DESKTOP.Models;

namespace DPV_DESKTOP.Services;

public interface INotificationService
{
    ObservableCollection<ToastNotificationItem> Toasts { get; }
    ObservableCollection<RecentAuditItem> HeaderNotifications { get; }
    int UnreadCount { get; }
    event EventHandler? UnreadCountChanged;
    void Show(string title, string message, string tone = "INFO");
    void Dismiss(Guid id);
    void MarkAllRead();
}

public sealed class NotificationService : INotificationService
{
    public ObservableCollection<ToastNotificationItem> Toasts { get; } = new();
    public ObservableCollection<RecentAuditItem> HeaderNotifications { get; } = new()
    {
        new("14:20", "Phê duyệt", "WARNING", "QUAN_LY_TONG gửi duyệt Tour Đà Nẵng 3N4Đ", "Cần ADMIN xem xét trước 17:00"),
        new("11:45", "Phòng ban", "INFO", "Đề xuất thành lập Ban Tour Đà Nẵng", "Người đề xuất: Lê Thị Lan Anh (QUAN_LY_TONG)"),
        new("09:30", "Bảo mật", "ERROR", "Tài khoản tam_spammer99 đang bị khóa", "Trạng thái khóa theo chính sách bảo mật (Demo)")
    };

    public int UnreadCount { get; private set; } = 3;
    public event EventHandler? UnreadCountChanged;

    public void Show(string title, string message, string tone = "INFO")
    {
        while (Toasts.Count >= 3)
            Toasts.RemoveAt(0);

        Toasts.Add(new ToastNotificationItem(Guid.NewGuid(), title, message, tone));
    }

    public void Dismiss(Guid id)
    {
        var existing = Toasts.FirstOrDefault(x => x.Id == id);
        if (existing is not null)
            Toasts.Remove(existing);
    }

    public void MarkAllRead()
    {
        UnreadCount = 0;
        UnreadCountChanged?.Invoke(this, EventArgs.Empty);
    }
}

public interface IDialogService
{
    DialogRequest? CurrentDialog { get; }
    event EventHandler? DialogChanged;
    void ShowInfo(string title, string subtitle, string body, string tone = "INFO");
    void ShowConfirm(string title, string subtitle, string body, string confirmText, Action onConfirm, string tone = "WARNING");
    void Close();
}

public sealed class DialogService : IDialogService
{
    public DialogRequest? CurrentDialog { get; private set; }
    public event EventHandler? DialogChanged;

    public void ShowInfo(string title, string subtitle, string body, string tone = "INFO")
    {
        CurrentDialog = new DialogRequest(title, subtitle, body, "Đóng", null, tone, null);
        DialogChanged?.Invoke(this, EventArgs.Empty);
    }

    public void ShowConfirm(string title, string subtitle, string body, string confirmText, Action onConfirm, string tone = "WARNING")
    {
        CurrentDialog = new DialogRequest(title, subtitle, body, confirmText, "Hủy bỏ", tone, onConfirm);
        DialogChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Close()
    {
        CurrentDialog = null;
        DialogChanged?.Invoke(this, EventArgs.Empty);
    }
}
