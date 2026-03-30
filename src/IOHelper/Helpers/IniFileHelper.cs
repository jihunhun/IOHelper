using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace IOHelper.Helpers
{
    public class IniFileHelper : IIOHelper
    {
        private readonly string _iniFilePath;
        private readonly object _lock = new object();
        private readonly Encoding _encoding;

        public IniFileHelper(string iniFilePath, Encoding encoding = null)
        {
            _iniFilePath = iniFilePath ?? throw new ArgumentNullException(nameof(iniFilePath));
            _encoding = encoding ?? new UTF8Encoding(false);
            EnsureDirectoryExists(iniFilePath);
        }

        public string ReadValue(string section, string key, string defaultValue)
        {
            lock (_lock)
            {
                if (!File.Exists(_iniFilePath))
                    return defaultValue;

                try
                {
                    var lines = File.ReadAllLines(_iniFilePath, _encoding);
                    string currentSection = null;

                    foreach (var line in lines)
                    {
                        var trimmedLine = line.Trim();

                        if (string.IsNullOrWhiteSpace(trimmedLine) || trimmedLine.StartsWith(";") || trimmedLine.StartsWith("#"))
                            continue;

                        if (trimmedLine.StartsWith("[") && trimmedLine.EndsWith("]"))
                        {
                            currentSection = trimmedLine.Substring(1, trimmedLine.Length - 2).Trim();
                            continue;
                        }

                        var equalIndex = trimmedLine.IndexOf('=');
                        if (equalIndex > 0)
                        {
                            var lineKey = trimmedLine.Substring(0, equalIndex).Trim();
                            var lineValue = trimmedLine.Substring(equalIndex + 1).Trim();

                            if (string.Equals(currentSection, section, StringComparison.OrdinalIgnoreCase) &&
                                string.Equals(lineKey, key, StringComparison.OrdinalIgnoreCase))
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
                EnsureDirectoryExists(_iniFilePath);

                var lines = new List<string>();
                var sectionFound = false;
                var keyUpdated = false;

                if (File.Exists(_iniFilePath))
                {
                    lines = File.ReadAllLines(_iniFilePath, _encoding).ToList();
                    string currentSection = null;
                    int sectionStartIndex = -1;

                    for (int i = 0; i < lines.Count; i++)
                    {
                        var trimmedLine = lines[i].Trim();

                        if (trimmedLine.StartsWith("[") && trimmedLine.EndsWith("]"))
                        {
                            var sectionName = trimmedLine.Substring(1, trimmedLine.Length - 2).Trim();

                            if (sectionFound && !keyUpdated)
                            {
                                lines.Insert(i, $"{key}={value}");
                                keyUpdated = true;
                                break;
                            }

                            if (string.Equals(sectionName, section, StringComparison.OrdinalIgnoreCase))
                            {
                                sectionFound = true;
                                sectionStartIndex = i;
                            }

                            currentSection = sectionName;
                            continue;
                        }

                        if (sectionFound && !string.IsNullOrWhiteSpace(trimmedLine) && !trimmedLine.StartsWith(";") && !trimmedLine.StartsWith("#"))
                        {
                            var equalIndex = trimmedLine.IndexOf('=');
                            if (equalIndex > 0)
                            {
                                var lineKey = trimmedLine.Substring(0, equalIndex).Trim();

                                if (string.Equals(lineKey, key, StringComparison.OrdinalIgnoreCase))
                                {
                                    lines[i] = $"{key}={value}";
                                    keyUpdated = true;
                                    break;
                                }
                            }
                        }
                    }

                    if (sectionFound && !keyUpdated)
                    {
                        lines.Add($"{key}={value}");
                        keyUpdated = true;
                    }
                }

                if (!sectionFound)
                {
                    if (lines.Count > 0 && !string.IsNullOrWhiteSpace(lines[lines.Count - 1]))
                        lines.Add(string.Empty);

                    lines.Add($"[{section}]");
                    lines.Add($"{key}={value}");
                    keyUpdated = true;
                }

                File.WriteAllLines(_iniFilePath, lines, _encoding);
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
