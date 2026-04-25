using System;

namespace LoyaltyPointSystem.Frontend.Services
{
    public enum ToastLevel
    {
        Info,
        Success,
        Warning,
        Error
    }

    public class ToastMessage
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public ToastLevel Level { get; set; } = ToastLevel.Info;
        public DateTime Timestamp { get; set; } = DateTime.Now;
    }

    public class ToastService
    {
        public event Action<ToastMessage>? OnShow;
        public event Action<Guid>? OnHide;

        public void ShowToast(string title, string message, ToastLevel level = ToastLevel.Info)
        {
            var toast = new ToastMessage
            {
                Title = title,
                Message = message,
                Level = level
            };
            OnShow?.Invoke(toast);
        }

        public void ShowSuccess(string title, string message) => ShowToast(title, message, ToastLevel.Success);
        public void ShowError(string title, string message) => ShowToast(title, message, ToastLevel.Error);
        public void ShowInfo(string title, string message) => ShowToast(title, message, ToastLevel.Info);
        public void ShowWarning(string title, string message) => ShowToast(title, message, ToastLevel.Warning);

        public void HideToast(Guid id)
        {
            OnHide?.Invoke(id);
        }
    }
}
