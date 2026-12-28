
#include "WinHookEventIDs.h"
#include <wtypes.h>
#include <mutex>

UINT WM_PRIV_SETTINGS_CHANGED = 0;

std::once_flag init_flag;

void InitializeWinhookEventIds()
{
    std::call_once(init_flag, [&] {
        WM_PRIV_SETTINGS_CHANGED = RegisterWindowMessage(L"{10B89AA5-5DF7-5CE2-BE0C-4893E7395637}");
    });
}
