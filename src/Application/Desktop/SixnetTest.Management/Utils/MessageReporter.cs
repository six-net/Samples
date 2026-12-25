// "Company © 2025. All rights reserved."

namespace SixnetTest.Management.Utils
{
    public class ReportingMessage
    {
        public ReportingMessageType Type { get; set; }

        public string Message { get; set; }

        public Action<object> Action { get; set; }

        public object Parameter { get; set; }
    }

    public enum ReportingMessageType
    {
        Info = 1,
        Success = 2,
        Warning = 3,
        Error = 4,
    }

    public static class MessageReporter
    {
        public static Action<ReportingMessage> SendMessageAction { get; set; }

        public static void ReportInfo(string message)
        {
            SendMessageAction?.Invoke(new ReportingMessage()
            {
                Type = ReportingMessageType.Info,
                Message = message
            });
        }

        public static void ReportSuccess(string message)
        {
            SendMessageAction?.Invoke(new ReportingMessage()
            {
                Type = ReportingMessageType.Success,
                Message = message
            });
        }

        public static void ReportWarning(string message)
        {
            SendMessageAction?.Invoke(new ReportingMessage()
            {
                Type = ReportingMessageType.Warning,
                Message = message
            });
        }

        public static void ReportError(string message)
        {
            SendMessageAction?.Invoke(new ReportingMessage()
            {
                Type = ReportingMessageType.Error,
                Message = message
            });
        }

        public static void ReportException(Exception ex)
        {
            SendMessageAction?.Invoke(new ReportingMessage()
            {
                Type = ReportingMessageType.Error,
                Message = $"{ex.Message}{Environment.NewLine}{ex.StackTrace}"
            });
        }

        public static void ReportAction(Action<object> action, object parameter = null)
        {
            SendMessageAction?.Invoke(new ReportingMessage()
            {
                Type = ReportingMessageType.Info,
                Action = action,
                Parameter = parameter
            });
        }
    }
}
