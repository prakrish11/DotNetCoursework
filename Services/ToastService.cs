using System.Timers;

namespace Journal.Services
{
    public class ToastMessage
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; } = "";
        public string Message { get; set; } = "";
        public string Type { get; set; } = "info"; // success, error, info, warning
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }

    public class ToastService
    {
        public event Action<ToastMessage>? OnShow;
        public event Action<Guid>? OnHide;

        public void ShowSuccess(string message, string title = "Success") => Show(message, title, "success");
        public void ShowError(string message, string title = "Error") => Show(message, title, "error");
        public void ShowInfo(string message, string title = "Info") => Show(message, title, "info");

        private void Show(string message, string title, string type)
        {
            var toast = new ToastMessage { Title = title, Message = message, Type = type };
            OnShow?.Invoke(toast);

            var timer = new System.Timers.Timer(3000);
            timer.Elapsed += (s, e) => { OnHide?.Invoke(toast.Id); timer.Dispose(); };
            timer.AutoReset = false;
            timer.Start();
        }
    }
}
