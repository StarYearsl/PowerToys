#pragma once

#include "../utils/timeutil.h"

namespace notifications
{
    const inline wchar_t ElevatedDontShowAgainRegistryPath[] = LR"(SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\DontShowMeThisDialogAgain\{87a4c84b-0864-59a3-900e-174cdbc51b46})";
    const inline int64_t ElevatedDisableIntervalInDays = 30;

    const inline wchar_t PreviewModulesDontShowAgainRegistryPath[] = LR"(SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\DontShowMeThisDialogAgain\{ad1ebf06-3480-5e76-9c53-bb6773e2a181})";
    const inline int64_t PreviewModulesDisableIntervalInDays = 30;

    bool disable_toast(const wchar_t* registry_path);
    bool is_toast_disabled(const wchar_t* registry_path, const int64_t disable_interval_in_days);
}
