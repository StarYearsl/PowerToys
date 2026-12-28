// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Diagnostics;
using System.IO;
using System.IO.Abstractions;
using System.Linq;
using System.Security.Principal;

using Microsoft.PowerToys.Settings.UI.Library.CustomAction;

namespace Microsoft.PowerToys.Settings.UI.Library.Utilities
{
    public static class Helper
    {
        public static readonly IFileSystem FileSystem = new FileSystem();

        private static class ProcessQuery
        {
            [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
            internal static extern IntPtr OpenProcess(uint access, bool inheritHandle, int processId);

            [System.Runtime.InteropServices.DllImport("kernel32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode, SetLastError = true)]
            [return: System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)]
            internal static extern bool QueryFullProcessImageName(IntPtr process, uint flags, System.Text.StringBuilder fileName, ref int size);

            [System.Runtime.InteropServices.DllImport("kernel32.dll", SetLastError = true)]
            [return: System.Runtime.InteropServices.MarshalAs(System.Runtime.InteropServices.UnmanagedType.Bool)]
            internal static extern bool CloseHandle(IntPtr handle);
        }

        public static string UserLocalAppDataPath { get; set; } = string.Empty;

        public static bool AllowRunnerToForeground()
        {
            var result = false;
            var processes = Process.GetProcessesByName("PowerToys");
            var installPath = ManagedCommon.PowerToysPathResolver.GetPowerToysInstallPath();
            foreach (var process in processes)
            {
                using (process)
                {
                    if (installPath == null)
                    {
                        continue;
                    }

                    try
                    {
                        var expectedPath = Path.Combine(installPath, "PowerToys.exe");
                        var handle = ProcessQuery.OpenProcess(0x1000, false, process.Id);
                        if (handle != IntPtr.Zero)
                        {
                            try
                            {
                                var buffer = new System.Text.StringBuilder(32768);
                                var size = buffer.Capacity;
                                if (ProcessQuery.QueryFullProcessImageName(handle, 0, buffer, ref size) &&
                                    string.Equals(buffer.ToString(), expectedPath, StringComparison.OrdinalIgnoreCase))
                                {
                                    result = NativeMethods.AllowSetForegroundWindow(process.Id);
                                }
                            }
                            finally
                            {
                                ProcessQuery.CloseHandle(handle);
                            }
                        }
                    }
                    catch (System.ComponentModel.Win32Exception)
                    {
                        // The process may belong to an elevated instance or have exited.
                    }
                    catch (InvalidOperationException)
                    {
                        // The process has exited.
                    }
                }
            }

            return result;
        }

        public static string GetSerializedCustomAction(string moduleName, string actionName, string actionValue)
        {
            var customAction = new CustomActionDataModel
            {
                Name = actionName,
                Value = actionValue,
            };

            var moduleCustomAction = new ModuleCustomAction
            {
                ModuleAction = customAction,
            };

            var sendCustomAction = new SendCustomAction(moduleName)
            {
                Action = moduleCustomAction,
            };

            return sendCustomAction.ToJsonString();
        }

        public static IFileSystemWatcher GetFileWatcher(string path, Action onChangedCallback, IFileSystem fileSystem = null)
        {
            fileSystem ??= FileSystem;

            var dirPath = Path.GetDirectoryName(path);
            if (!fileSystem.Directory.Exists(dirPath))
            {
                return null;
            }

            var watcher = fileSystem.FileSystemWatcher.New();
            watcher.Path = dirPath;
            watcher.Filter = Path.GetFileName(path);
            watcher.NotifyFilter = NotifyFilters.LastWrite;
            watcher.EnableRaisingEvents = true;

            watcher.Changed += (o, e) => onChangedCallback();

            return watcher;
        }

        public static IFileSystemWatcher GetFileWatcher(string moduleName, string fileName, Action onChangedCallback, IFileSystem fileSystem = null)
        {
            fileSystem ??= FileSystem;

            var path = fileSystem.Path.Combine(LocalApplicationDataFolder(), $"Microsoft\\PowerToysLightSwitch\\{moduleName}");

            if (!fileSystem.Directory.Exists(path))
            {
                fileSystem.Directory.CreateDirectory(path);
            }

            var watcher = fileSystem.FileSystemWatcher.New();
            watcher.Path = path;
            watcher.Filter = fileName;
            watcher.NotifyFilter = NotifyFilters.LastWrite;
            watcher.EnableRaisingEvents = true;

            watcher.Changed += (o, e) => onChangedCallback();

            return watcher;
        }

        public static string LocalApplicationDataFolder()
        {
            WindowsIdentity currentUser = WindowsIdentity.GetCurrent();
            SecurityIdentifier currentUserSID = currentUser.User;

            SecurityIdentifier localSystemSID = new SecurityIdentifier(WellKnownSidType.LocalSystemSid, null);
            if (currentUserSID.Equals(localSystemSID) && UserLocalAppDataPath != string.Empty)
            {
                return UserLocalAppDataPath;
            }
            else
            {
                return Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            }
        }

        public static string GetPowerToysInstallationFolder()
        {
            // PowerToys.exe is in the parent folder relative to Settings.
            var settingsPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
            return Directory.GetParent(settingsPath).FullName;
        }

        public static string GetPowerToysInstallationWinUI3AppsAssetsFolder()
        {
            // return .\PowerToys\WinUI3Apps\Assets
            return Path.Combine(GetPowerToysInstallationFolder(), "WinUI3Apps", "Assets");
        }

        private static readonly global::PowerToys.Interop.LayoutMapManaged LayoutMap = new global::PowerToys.Interop.LayoutMapManaged();

        public static string GetKeyName(uint key)
        {
            return LayoutMap.GetKeyName(key);
        }

        public static uint GetKeyValue(string key)
        {
            return LayoutMap.GetKeyValue(key);
        }

        public static string GetProductVersion()
        {
            return global::PowerToys.Interop.CommonManaged.GetProductVersion();
        }

        public static int CompareVersions(string version1, string version2)
        {
            try
            {
                // Split up the version strings into int[]
                // Example: v10.0.2 -> {10, 0, 2};
                ArgumentNullException.ThrowIfNull(version1);
                ArgumentNullException.ThrowIfNull(version2);

                var v1 = version1.Substring(1).Split('.').Select(int.Parse).ToArray();
                var v2 = version2.Substring(1).Split('.').Select(int.Parse).ToArray();

                if (v1.Length != 3 || v2.Length != 3)
                {
                    throw new FormatException();
                }

                if (v1[0] - v2[0] != 0)
                {
                    return v1[0] - v2[0];
                }

                if (v1[1] - v2[1] != 0)
                {
                    return v1[1] - v2[1];
                }

                return v1[2] - v2[2];
            }
            catch (Exception)
            {
                throw new FormatException("Bad product version format");
            }
        }

        public static void CopyDirectory(string source_directory, string destination_directory, bool copy_recursively)
        {
            var current_directory_info = new DirectoryInfo(source_directory);

            DirectoryInfo[] source_subdirectories = current_directory_info.GetDirectories();

            Directory.CreateDirectory(destination_directory);

            foreach (FileInfo file in current_directory_info.GetFiles())
            {
                string destination_file_path = Path.Combine(destination_directory, file.Name);
                file.CopyTo(destination_file_path, true);
            }

            if (copy_recursively)
            {
                foreach (DirectoryInfo subdirectory in source_subdirectories)
                {
                    string newDestinationDir = Path.Combine(destination_directory, subdirectory.Name);
                    CopyDirectory(subdirectory.FullName, newDestinationDir, true);
                }
            }
        }

        public static readonly uint VirtualKeyWindows = global::PowerToys.Interop.Constants.VK_WIN_BOTH;
    }
}
