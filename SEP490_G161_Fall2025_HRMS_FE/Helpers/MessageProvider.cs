using System.Text.Json;
namespace SEP490_G161_Fall2025_HRMS_FE.Helpers
{
    public class Message
    {
        public string Code { get; set; } = "";
        public string Content { get; set; } = "";
    }
    public static class MessageProvider
    {
        private static readonly List<Message> _messages;

        static MessageProvider()
        {
            var json = File.ReadAllText("Resources/messages.json");
            var root = JsonSerializer.Deserialize<Dictionary<string, List<Message>>>(json)!;
            _messages = root["Messages"];
        }

        public static string GetContent(string code, params object[] args)
        {
            var msg = _messages
                .FirstOrDefault(m => m.Code.Equals(code, StringComparison.OrdinalIgnoreCase))?.Content;

            if (string.IsNullOrEmpty(msg))
                return "Message not found.";

            // Nếu không có args thì xóa placeholder {0}, {1},...
            if (args == null || args.Length == 0)
                return System.Text.RegularExpressions.Regex.Replace(msg, @"\{\d+\}", "").Trim();

            return string.Format(msg, args);
        }

    }
}
