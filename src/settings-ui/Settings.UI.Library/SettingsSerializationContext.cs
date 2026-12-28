// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System.Text.Json.Serialization;
using SettingsUILibrary = Settings.UI.Library;
using SettingsUILibraryHelpers = Settings.UI.Library.Helpers;

namespace Microsoft.PowerToys.Settings.UI.Library
{
    /// <summary>
    /// JSON serialization context for Native AOT compatibility.
    /// This context provides source-generated serialization for all PowerToys settings types.
    /// </summary>
    /// <remarks>
    /// <para><strong>⚠️ CRITICAL REQUIREMENT FOR ALL NEW SETTINGS CLASSES ⚠️</strong></para>
    /// <para>
    /// When adding a new PowerToys module or any class that inherits from <see cref="BasePTModuleSettings"/>,
    /// you <strong>MUST</strong> add a <c>[JsonSerializable(typeof(YourNewSettingsClass))]</c> attribute
    /// to this class. This is a MANDATORY step for Native AOT compatibility.
    /// </para>
    /// <para><strong>Steps to add a new settings class:</strong></para>
    /// <list type="number">
    /// <item><description>Create your new settings class (e.g., <c>MyNewModuleSettings</c>) that inherits from <see cref="BasePTModuleSettings"/></description></item>
    /// <item><description>Add <c>[JsonSerializable(typeof(MyNewModuleSettings))]</c> attribute to this <see cref="SettingsSerializationContext"/> class</description></item>
    /// <item><description>If you have a corresponding Properties class, also add <c>[JsonSerializable(typeof(MyNewModuleProperties))]</c></description></item>
    /// <item><description>Rebuild the project - source generator will create serialization code at compile time</description></item>
    /// </list>
    /// <para><strong>⚠️ Failure to register types will cause runtime errors:</strong></para>
    /// <para>
    /// If you forget to add the <c>[JsonSerializable]</c> attribute, calling <c>ToJsonString()</c> or
    /// deserialization methods will throw <see cref="InvalidOperationException"/> at runtime with a clear
    /// error message indicating which type is missing registration.
    /// </para>
    /// </remarks>
    [JsonSourceGenerationOptions(
        WriteIndented = false,
        DefaultIgnoreCondition = JsonIgnoreCondition.Never,
        IncludeFields = true)]

    // Main Settings Classes
    [JsonSerializable(typeof(GeneralSettings))]
    [JsonSerializable(typeof(OutGoingGeneralSettings))]
    [JsonSerializable(typeof(LightSwitchSettings))]

    // Properties Classes
    [JsonSerializable(typeof(LightSwitchProperties))]
    [JsonSerializable(typeof(ShortcutConflictProperties))]

    // Base Property Types (used throughout settings)
    [JsonSerializable(typeof(BoolProperty))]
    [JsonSerializable(typeof(StringProperty))]
    [JsonSerializable(typeof(IntProperty))]
    [JsonSerializable(typeof(DoubleProperty))]

    // Helper and Utility Types
    [JsonSerializable(typeof(HotkeySettings))]
    [JsonSerializable(typeof(KeyboardKeysProperty))]
    [JsonSerializable(typeof(ColorFormatModel))]
    [JsonSerializable(typeof(EnabledModules))]
    [JsonSerializable(typeof(GeneralSettingsCustomAction))]
    [JsonSerializable(typeof(OutGoingGeneralSettings))]
    [JsonSerializable(typeof(OutGoingLanguageSettings))]
    [JsonSerializable(typeof(List<string>))]
    [JsonSerializable(typeof(SettingsUILibraryHelpers.SearchLocation))]

    // AdvancedPaste AI Provider Types (for AOT compatibility)

    // IPC Send Message Wrapper Classes (Snd*)
    [JsonSerializable(typeof(SndLightSwitchSettings))]

    // IPC Message Generic Wrapper Types (SndModuleSettings<T>)
    [JsonSerializable(typeof(SndModuleSettings<SndLightSwitchSettings>))]

    public partial class SettingsSerializationContext : JsonSerializerContext
    {
    }
}
