// Copyright (c) OptiMouse contributors. Licensed under the MIT license.
// Replacement for the parts of PowerToys Settings.UI.Library that Mouse Without Borders uses.

using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

namespace Microsoft.PowerToys.Settings.UI.Library
{
    /// <summary>
    /// Reads and writes %LOCALAPPDATA%\OptiMouse\settings.json. On first run it imports the
    /// existing PowerToys Mouse Without Borders settings (machines, layout, security key) if found.
    /// </summary>
    public class SettingsUtils
    {
        public const string SettingsFileName = "settings.json";

        private static readonly JsonSerializerOptions ReadOptions = new() { IncludeFields = true };

        public static SettingsUtils Default { get; } = new SettingsUtils();

        public virtual string GetSettingsFilePath(string moduleName = "") => Path.Combine(OptiMouse.AppPaths.DataDirectory, SettingsFileName);

        public virtual bool SettingsExists(string moduleName = "")
        {
            string path = GetSettingsFilePath(moduleName);
            if (File.Exists(path))
            {
                return true;
            }

            return TryImportPowerToysSettings(path);
        }

        public virtual T GetSettingsOrDefault<T>(string moduleName = "")
            where T : class, new()
        {
            try
            {
                string path = GetSettingsFilePath(moduleName);
                if (File.Exists(path))
                {
                    string json = ReadWithRetry(path);
                    T value = JsonSerializer.Deserialize<T>(json, ReadOptions);
                    if (value != null)
                    {
                        return value;
                    }
                }
            }
            catch (JsonException)
            {
                // Corrupt file: fall back to defaults instead of refusing to start.
            }

            return new T();
        }

        public virtual void SaveSettings(string jsonSettings, string moduleName = "", string fileName = SettingsFileName)
        {
            string path = GetSettingsFilePath(moduleName);
            Directory.CreateDirectory(Path.GetDirectoryName(path));

            // Write to a temp file and swap it in, so a crash never leaves a half-written file.
            string temp = path + ".tmp";
            File.WriteAllText(temp, jsonSettings, Encoding.UTF8);
            File.Move(temp, path, overwrite: true);
        }

        private static bool TryImportPowerToysSettings(string destination)
        {
            try
            {
                string source = Path.Combine(OptiMouse.AppPaths.PowerToysSettingsDirectory, SettingsFileName);
                if (!File.Exists(source))
                {
                    return false;
                }

                Directory.CreateDirectory(Path.GetDirectoryName(destination));
                File.Copy(source, destination, overwrite: false);
                return true;
            }
            catch (IOException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
        }

        private static string ReadWithRetry(string path)
        {
            // The file watcher fires while the writer may still hold the file.
            for (int attempt = 0; ; attempt++)
            {
                try
                {
                    using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
                    using var reader = new StreamReader(stream);
                    return reader.ReadToEnd();
                }
                catch (IOException) when (attempt < 5)
                {
                    System.Threading.Thread.Sleep(50);
                }
            }
        }
    }
}

namespace Microsoft.PowerToys.Settings.UI.Library.Utilities
{
    public static class Helper
    {
        public static string UserLocalAppDataPath
        {
            get => OptiMouse.AppPaths.UserLocalAppDataPath;
            set => OptiMouse.AppPaths.UserLocalAppDataPath = value ?? string.Empty;
        }

        public static string LocalApplicationDataFolder() => OptiMouse.AppPaths.LocalAppData;

        /// <summary>Watches the OptiMouse settings file. The module name is ignored.</summary>
        public static FileSystemWatcher GetFileWatcher(string moduleName, string fileName, Action onChangedCallback)
        {
            string path = OptiMouse.AppPaths.DataDirectory;
            Directory.CreateDirectory(path);

            var watcher = new FileSystemWatcher(path, fileName)
            {
                NotifyFilter = NotifyFilters.LastWrite | NotifyFilters.FileName,
                IncludeSubdirectories = false,
            };
            watcher.Changed += (o, e) => onChangedCallback();
            watcher.Renamed += (o, e) => onChangedCallback();
            watcher.EnableRaisingEvents = true;
            return watcher;
        }

        public static string GetKeyName(uint key)
        {
            uint scanCode = MapVirtualKey(key, 0 /* MAPVK_VK_TO_VSC */);
            int lParam = (int)(scanCode << 16);
            if (IsExtendedKey(key))
            {
                lParam |= 1 << 24;
            }

            var buffer = new StringBuilder(64);
            return GetKeyNameText(lParam, buffer, buffer.Capacity) > 0
                ? buffer.ToString()
                : ((System.Windows.Forms.Keys)key).ToString();
        }

        public static uint GetKeyValue(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return 0;
            }

            for (uint vk = 1; vk < 256; vk++)
            {
                if (string.Equals(GetKeyName(vk), key, StringComparison.OrdinalIgnoreCase))
                {
                    return vk;
                }
            }

            return Enum.TryParse(key, true, out System.Windows.Forms.Keys parsed) ? (uint)parsed : 0;
        }

        private static bool IsExtendedKey(uint vk) => vk is
            0x21 or 0x22 or 0x23 or 0x24 or 0x25 or 0x26 or 0x27 or 0x28 or 0x2D or 0x2E // PgUp..Down, Ins, Del
            or 0x5B or 0x5C or 0x5D or 0x6F or 0x90 or 0xA3 or 0xA5; // Win, Apps, Divide, NumLock, RCtrl, RAlt

        [DllImport("user32.dll")]
        private static extern uint MapVirtualKey(uint uCode, uint uMapType);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetKeyNameText(int lParam, StringBuilder lpString, int cchSize);
    }
}
