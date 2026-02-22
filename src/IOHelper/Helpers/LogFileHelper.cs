using System;
using System.IO;

namespace IOHelper.Helpers
{
    public class LogFileHelper : IIOHelper
    {
        private readonly string _logFilePath;
        private readonly object _lock = new object();

        public LogFileHelper(string logFilePath)
        {
            _logFilePath = logFilePath ?? throw new ArgumentNullException(nameof(logFilePath));
            EnsureDirectoryExists();
        }

        public string ReadValue(string section, string key, string defaultValue)
        {
            return defaultValue;
        }

        public void WriteValue(string section, string key, string value)
        {
            lock (_lock)
            {
                File.AppendAllText(_logFilePath, value + Environment.NewLine);
            }
        }

        private void EnsureDirectoryExists()
        {
            var directory = Path.GetDirectoryName(_logFilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }
    }
}
