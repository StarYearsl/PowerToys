// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using ManagedCommon;

namespace Microsoft.PowerToys.Settings.UI.Library.Helpers
{
    public static class ModuleHelper
    {
        public static string GetModuleLabelResourceName(ModuleType moduleType)
        {
            return moduleType switch
            {
                ModuleType.Workspaces => "Workspaces/ModuleTitle",
                ModuleType.PowerAccent => "QuickAccent/ModuleTitle",
                ModuleType.PowerOCR => "TextExtractor/ModuleTitle",
                ModuleType.AutoHideCursor => "MouseUtils_AutoHideCursor/Header",
                ModuleType.FindMyMouse => "MouseUtils_FindMyMouse/Header",
                ModuleType.MouseHighlighter => "MouseUtils_MouseHighlighter/Header",
                ModuleType.MouseJump => "MouseUtils_MouseJump/Header",
                ModuleType.MousePointerCrosshairs => "MouseUtils_MousePointerCrosshairs/Header",
                ModuleType.CursorWrap => "MouseUtils_CursorWrap/Header",
                ModuleType.MouseButtonLock => "MouseUtils_MouseButtonLock/Header",
                ModuleType.GeneralSettings => "QuickAccessTitle/Title",
                _ => $"{moduleType}/ModuleTitle",
            };
        }

        public static string GetModuleTypeFluentIconName(ModuleType moduleType)
        {
            return moduleType switch
            {
                ModuleType.AdvancedPaste => "ms-appx:///Assets/Settings/Icons/AdvancedPaste.png",
                ModuleType.AltWindowCycle => "ms-appx:///Assets/Settings/Icons/WindowHopper.png",
                ModuleType.AutoHideCursor => "ms-appx:///Assets/Settings/Icons/CursorHide.png",
                ModuleType.Workspaces => "ms-appx:///Assets/Settings/Icons/Workspaces.png",
                ModuleType.PowerOCR => "ms-appx:///Assets/Settings/Icons/TextExtractor.png",
                ModuleType.PowerAccent => "ms-appx:///Assets/Settings/Icons/QuickAccent.png",
                ModuleType.MousePointerCrosshairs => "ms-appx:///Assets/Settings/Icons/MouseCrosshairs.png",
                ModuleType.MeasureTool => "ms-appx:///Assets/Settings/Icons/ScreenRuler.png",
                ModuleType.PowerLauncher => "ms-appx:///Assets/Settings/Icons/PowerToysRun.png",
                ModuleType.GeneralSettings => "ms-appx:///Assets/Settings/Icons/PowerToys.png",
                _ => $"ms-appx:///Assets/Settings/Icons/{moduleType}.png",
            };
        }

        public static bool GetIsModuleEnabled(GeneralSettings generalSettingsConfig, ModuleType moduleType)
        {
            return moduleType == ModuleType.LightSwitch && generalSettingsConfig.Enabled.LightSwitch;
        }

        public static void SetIsModuleEnabled(GeneralSettings generalSettingsConfig, ModuleType moduleType, bool isEnabled)
        {
            if (moduleType == ModuleType.LightSwitch)
            {
                generalSettingsConfig.Enabled.LightSwitch = isEnabled;
            }
        }

        /// <summary>
        /// Gets the module key name used in IPC messages and settings JSON.
        /// These names match the JsonPropertyName attributes in EnabledModules class.
        /// </summary>
        public static string GetModuleKey(ModuleType moduleType)
        {
            return moduleType == ModuleType.LightSwitch ? LightSwitchSettings.ModuleName : moduleType.ToString();
        }

    }
}
