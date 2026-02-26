using System;
using System.IO;

namespace IOHelper.Helpers
{
    public class LogFileHelper : IIOHelper
    {
        private readonly Func<string> _logFilePathFactory;
        private readonly object _lock = new object();

        public LogFileHelper(string logFilePath)
        {
            if (logFilePath == null)
                throw new ArgumentNullException(nameof(logFilePath));

            _logFilePathFactory = () => logFilePath;
            EnsureDirectoryExists(logFilePath);
        }

        public LogFileHelper(Func<string> logFilePathFactory)
        {
            _logFilePathFactory = logFilePathFactory
                ?? throw new ArgumentNullException(nameof(logFilePathFactory));
        }

        public string ReadValue(string section, string key, string defaultValue)
        {
            return defaultValue;
        }

        public void WriteValue(string section, string key, string value)
        {
            lock (_lock)
            {
                var logFilePath = _logFilePathFactory();
                EnsureDirectoryExists(logFilePath);
                File.AppendAllText(logFilePath, value + Environment.NewLine);
            }
        }

        private void EnsureDirectoryExists(string logFilePath)
        {
            var directory = Path.GetDirectoryName(logFilePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }
    }
}
