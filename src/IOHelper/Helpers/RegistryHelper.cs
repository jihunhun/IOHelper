using System;
using Microsoft.Win32;

namespace IOHelper.Helpers
{
    public class RegistryHelper : IIOHelper
    {
        private readonly string _basePath;
        private readonly RegistryHive _hive;

        public RegistryHelper(string basePath, RegistryHive hive)
        {
            _basePath = basePath?.TrimStart('\\') ?? throw new ArgumentNullException(nameof(basePath));
            _hive = hive;
        }

        public string ReadValue(string section, string key, string defaultValue)
        {
            var fullPath = string.IsNullOrEmpty(section) ? _basePath : $"{_basePath}\\{section}";

            using (var baseKey = RegistryKey.OpenBaseKey(_hive, RegistryView.Default))
            using (var subKey = baseKey.OpenSubKey(fullPath))
            {
                if (subKey == null)
                    return defaultValue;

                var value = subKey.GetValue(key);
                return value?.ToString() ?? defaultValue;
            }
        }

        public void WriteValue(string section, string key, string value)
        {
            var fullPath = string.IsNullOrEmpty(section) ? _basePath : $"{_basePath}\\{section}";

            using (var baseKey = RegistryKey.OpenBaseKey(_hive, RegistryView.Default))
            using (var subKey = baseKey.CreateSubKey(fullPath, true))
            {
                subKey?.SetValue(key, value ?? string.Empty, RegistryValueKind.String);
            }
        }
    }
}
