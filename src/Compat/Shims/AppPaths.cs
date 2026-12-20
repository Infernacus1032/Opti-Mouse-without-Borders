// Copyright (c) OptiMouse contributors. Licensed under the MIT license.

using System;
using System.IO;
using System.Security.Principal;

namespace OptiMouse
{
    /// <summary>
    /// Where OptiMouse keeps its own files. It does not share folders with PowerToys, so both can
    /// be installed side by side (only one should run at a time: they use the same TCP ports).
    /// </summary>
    public static class AppPaths
    {
        public const string AppFolderName = "OptiMouse";

        /// <summary>Set when running as SYSTEM so we still use the logged-on user's profile.</summary>
        public static string UserLocalAppDataPath { get; set; } = string.Empty;

        public static string LocalAppData
        {
            get
            {
                using WindowsIdentity currentUser = WindowsIdentity.GetCurrent();
                var localSystemSid = new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null);
                return currentUser.User != null && currentUser.User.Equals(localSystemSid) && UserLocalAppDataPath.Length > 0
                    ? UserLocalAppDataPath
                    : Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            }
        }

        public static string DataDirectory => Path.Combine(LocalAppData, AppFolderName);

        public static string LogDirectory => Path.Combine(DataDirectory, "Logs");

        /// <summary>The PowerToys Mouse Without Borders settings folder, used for a one-time import.</summary>
        public static string PowerToysSettingsDirectory => Path.Combine(LocalAppData, "Microsoft", "PowerToys", "MouseWithoutBorders");
    }
}
