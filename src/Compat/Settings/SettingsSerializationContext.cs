// Copyright (c) OptiMouse contributors. Licensed under the MIT license.

using System.Text.Json.Serialization;

namespace Microsoft.PowerToys.Settings.UI.Library
{
    /// <summary>Source-generated JSON metadata for the small property wrapper types.</summary>
    [JsonSerializable(typeof(BoolProperty))]
    [JsonSerializable(typeof(IntProperty))]
    [JsonSerializable(typeof(StringProperty))]
    internal sealed partial class SettingsSerializationContext : JsonSerializerContext
    {
    }
}
