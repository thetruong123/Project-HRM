using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace SEP490_G161_Fall2025_HRMS.Helpers
{
    public class Message
    {
        public string Code { get; set; } = "";
        public string Content { get; set; } = "";
    }

    // Lazy-initialize messages to avoid throwing during type initialization.
    public static class MessageProvider
    {
        private static readonly Lazy<List<Message>> _messages = new Lazy<List<Message>>(() =>
        {
            // 1) Try file in output folder
            var path = Path.Combine(AppContext.BaseDirectory, "Resources", "messages.json");
            if (File.Exists(path))
            {
                try
                {
                    var json = File.ReadAllText(path);
                    var root = JsonSerializer.Deserialize<Dictionary<string, List<Message>>>(json);
                    if (root != null && root.TryGetValue("Messages", out var msgs) && msgs != null)
                        return msgs;
                    throw new Exception("Invalid messages.json structure: missing 'Messages' array.");
                }
                catch (JsonException ex)
                {
                    throw new Exception($"Failed to parse messages.json at '{path}': {ex.Message}", ex);
                }
            }

            // 2) Try embedded resource fallback (if messages.json was embedded)
            var asm = Assembly.GetExecutingAssembly();
            var resourceName = asm.GetManifestResourceNames()
                                  .FirstOrDefault(n => n.EndsWith("messages.json", StringComparison.OrdinalIgnoreCase));
            if (resourceName != null)
            {
                using var stream = asm.GetManifestResourceStream(resourceName);
                if (stream != null)
                {
                    using var sr = new StreamReader(stream);
                    var json = sr.ReadToEnd();
                    var root = JsonSerializer.Deserialize<Dictionary<string, List<Message>>>(json);
                    if (root != null && root.TryGetValue("Messages", out var msgs) && msgs != null)
                        return msgs;
                    throw new Exception("Invalid embedded messages.json structure: missing 'Messages' array.");
                }
            }

            // 3) Final safe fallback: return empty list (avoid crashing the app)
            return new List<Message>();
        }, isThreadSafe: true);

        public static string GetContent(string code, params object[] args)
        {
            var messages = _messages.Value; // will initialize on first access (and throw clear errors from above)

            var msg = messages
                .FirstOrDefault(m => m.Code.Equals(code, StringComparison.OrdinalIgnoreCase))?.Content;

            if (string.IsNullOrEmpty(msg))
                return "Message not found.";

            if (args == null || args.Length == 0)
                return Regex.Replace(msg, @"\{\d+\}", "").Trim();

            return string.Format(msg, args);
        }
    }
}
