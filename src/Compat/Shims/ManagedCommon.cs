// Copyright (c) OptiMouse contributors. Licensed under the MIT license.
// Minimal replacement for the PowerToys ManagedCommon library: only what Mouse Without Borders uses.

using System;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;

namespace ManagedCommon
{
    /// <summary>
    /// Small file logger. One file per day, old files are pruned, and each file is capped so a
    /// long-running session can't fill the disk.
    /// </summary>
    public static class Logger
    {
        private const long MaxFileBytes = 5L * 1024 * 1024;
        private const int KeepDays = 7;
        private static readonly Lock WriteLock = new();
        private static string _directory;

        public static void InitializeLogger(string subFolder)
        {
            try
            {
                _directory = OptiMouse.AppPaths.LogDirectory;
                Directory.CreateDirectory(_directory);
                foreach (string file in Directory.GetFiles(_directory, "log_*.txt"))
                {
                    if (File.GetLastWriteTimeUtc(file) < DateTime.UtcNow.AddDays(-KeepDays))
                    {
                        File.Delete(file);
                    }
                }
            }
            catch (Exception)
            {
                _directory = null;
            }
        }

        public static void LogInfo(string message, [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
            => Write("Info", message, memberName, sourceFilePath, sourceLineNumber);

        public static void LogWarning(string message, [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
            => Write("Warning", message, memberName, sourceFilePath, sourceLineNumber);

        public static void LogError(string message, [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
            => Write("Error", message, memberName, sourceFilePath, sourceLineNumber);

        public static void LogError(string message, Exception ex, [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
            => Write("Error", message + Environment.NewLine + ex, memberName, sourceFilePath, sourceLineNumber);

        public static void LogDebug(string message, [CallerMemberName] string memberName = "", [CallerFilePath] string sourceFilePath = "", [CallerLineNumber] int sourceLineNumber = 0)
        {
#if DEBUG
            Write("Debug", message, memberName, sourceFilePath, sourceLineNumber);
#endif
        }

        private static void Write(string level, string message, string memberName, string sourceFilePath, int sourceLineNumber)
        {
            string directory = _directory;
            if (directory == null)
            {
                return;
            }

            try
            {
                string path = Path.Combine(directory, "log_" + DateTime.Now.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".txt");
                string line = string.Format(
                    CultureInfo.InvariantCulture,
                    "[{0:HH:mm:ss.fff}] [{1}] {2}::{3}:{4} {5}{6}",
                    DateTime.Now,
                    level,
                    Path.GetFileNameWithoutExtension(sourceFilePath),
                    memberName,
                    sourceLineNumber,
                    message,
                    Environment.NewLine);

                lock (WriteLock)
                {
                    var info = new FileInfo(path);
                    if (info.Exists && info.Length > MaxFileBytes)
                    {
                        return;
                    }

                    File.AppendAllText(path, line);
                }
            }
            catch (Exception)
            {
                // Logging must never take the app down.
            }
        }
    }

    /// <summary>PowerToys used ETW tracing; OptiMouse does not, this is a no-op.</summary>
    public sealed class ETWTrace : IDisposable
    {
        public void Dispose()
        {
        }
    }

    /// <summary>
    /// PowerToys stops modules when its runner exits. OptiMouse has no runner, so there is nothing
    /// to wait for.
    /// </summary>
    public static class RunnerHelper
    {
        public static void WaitForPowerToysRunnerExitFallback(Action act)
        {
        }
    }
}
