using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace IOHelper.Helpers
{
    public class TextFileHelper : IIOHelper
    {
        private readonly string _textFilePath;
        private readonly object _lock = new object();
        private readonly Encoding _encoding;
        private readonly string _separator;

        public TextFileHelper(string textFilePath, string separator = "=", Encoding encoding = null)
        {
            _textFilePath = textFilePath ?? throw new ArgumentNullException(nameof(textFilePath));
            _separator = separator ?? "=";
            _encoding = encoding ?? new UTF8Encoding(false);
            EnsureDirectoryExists(textFilePath);
        }

        public string ReadValue(string section, string key, string defaultValue)
        {
            lock (_lock)
            {
                if (!File.Exists(_textFilePath))
                    return defaultValue;

                try
                {
                    var lines = File.ReadAllLines(_textFilePath, _encoding);
                    var searchKey = string.IsNullOrEmpty(section) ? key : $"{section}.{key}";

                    foreach (var line in lines)
                    {
                        var trimmedLine = line.Trim();

                        if (string.IsNullOrWhiteSpace(trimmedLine) || trimmedLine.StartsWith("#"))
                            continue;

                        var separatorIndex = trimmedLine.IndexOf(_separator);
                        if (separatorIndex > 0)
                        {
                            var lineKey = trimmedLine.Substring(0, separatorIndex).Trim();
                            var lineValue = trimmedLine.Substring(separatorIndex + _separator.Length).Trim();

                            if (string.Equals(lineKey, searchKey, StringComparison.OrdinalIgnoreCase))
                            {
                                return lineValue;
                            }
                        }
                    }
                }
                catch (IOException)
                {
                    return defaultValue;
                }

                return defaultValue;
            }
        }

        public void WriteValue(string section, string key, string value)
        {
            lock (_lock)
            {
                EnsureDirectoryExists(_textFilePath);

                var lines = new List<string>();
                var keyUpdated = false;
                var searchKey = string.IsNullOrEmpty(section) ? key : $"{section}.{key}";

                if (File.Exists(_textFilePath))
                {
                    lines = File.ReadAllLines(_textFilePath, _encoding).ToList();

                    for (int i = 0; i < lines.Count; i++)
                    {
                        var trimmedLine = lines[i].Trim();

                        if (string.IsNullOrWhiteSpace(trimmedLine) || trimmedLine.StartsWith("#"))
                            continue;

                        var separatorIndex = trimmedLine.IndexOf(_separator);
                        if (separatorIndex > 0)
                        {
                            var lineKey = trimmedLine.Substring(0, separatorIndex).Trim();

                            if (string.Equals(lineKey, searchKey, StringComparison.OrdinalIgnoreCase))
                            {
                                lines[i] = $"{searchKey}{_separator}{value}";
                                keyUpdated = true;
                                break;
                            }
                        }
                    }
                }

                if (!keyUpdated)
                {
                    lines.Add($"{searchKey}{_separator}{value}");
                }

                File.WriteAllLines(_textFilePath, lines, _encoding);
            }
        }

        private void EnsureDirectoryExists(string filePath)
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }
    }
}
