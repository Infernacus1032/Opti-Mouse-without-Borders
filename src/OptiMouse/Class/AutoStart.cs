// Copyright (c) OptiMouse contributors. Licensed under the MIT license.

using System;
using System.Windows.Forms;

using Microsoft.Win32;

namespace OptiMouse
{
    /// <summary>
    /// Starts OptiMouse when the user signs in to Windows (PowerToys used to start it).
    /// Uses the per-user Run key, so no administrator rights are needed.
    /// </summary>
    internal static class AutoStart
    {
        private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string AppKeyPath = @"Software\OptiMouse";
        private const string ValueName = "OptiMouse";
        private const string ConfiguredValueName = "AutoStartConfigured";

        private static string Command => "\"" + Application.ExecutablePath + "\"";

        internal static bool IsEnabled
        {
            get
            {
                using RegistryKey run = Registry.CurrentUser.OpenSubKey(RunKeyPath, false);
                return run?.GetValue(ValueName) is string;
            }
        }

        /// <summary>
        /// Turns auto-start on the first time the app runs, and keeps the saved path current if
        /// the folder was moved. Once the user turns it off, it stays off.
        /// </summary>
        internal static void EnsureConfigured()
        {
            try
            {
                using RegistryKey app = Registry.CurrentUser.CreateSubKey(AppKeyPath);
                bool configured = app.GetValue(ConfiguredValueName) is int;

                if (!configured)
                {
                    SetEnabled(true);
                }
                else if (IsEnabled)
                {
                    SetEnabled(true); // Refresh the path in case the folder moved.
                }
            }
            catch (Exception e)
            {
                MouseWithoutBorders.Core.Logger.Log(e);
            }
        }

        internal static void SetEnabled(bool enabled)
        {
            using (RegistryKey run = Registry.CurrentUser.CreateSubKey(RunKeyPath))
            {
                if (enabled)
                {
                    run.SetValue(ValueName, Command, RegistryValueKind.String);
                }
                else
                {
                    run.DeleteValue(ValueName, false);
                }
            }

            using RegistryKey app = Registry.CurrentUser.CreateSubKey(AppKeyPath);
            app.SetValue(ConfiguredValueName, 1, RegistryValueKind.DWord);
        }

        /// <summary>Adds a "Start with Windows" check item at the top of the tray menu.</summary>
        internal static void AddMenuItem(ContextMenuStrip menu)
        {
            var item = new ToolStripMenuItem("Start with &Windows")
            {
                CheckOnClick = true,
                ToolTipText = "Start OptiMouse automatically when you sign in to Windows.",
            };

            item.Click += (sender, e) =>
            {
                try
                {
                    SetEnabled(item.Checked);
                }
                catch (Exception ex)
                {
                    MouseWithoutBorders.Core.Logger.Log(ex);
                    item.Checked = IsEnabled;
                }
            };

            menu.Opening += (sender, e) => item.Checked = IsEnabled;
            menu.Items.Insert(0, item);
            menu.Items.Insert(1, new ToolStripSeparator());
        }
    }
}
