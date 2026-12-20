// Copyright (c) OptiMouse contributors. Licensed under the MIT license.
// Managed stand-ins for the native PowerToys GPOWrapper and Interop libraries.

namespace PowerToys.GPOWrapper
{
    public enum GpoRuleConfigured
    {
        WrongValue = -3,
        Unavailable = -2,
        NotConfigured = -1,
        Disabled = 0,
        Enabled = 1,
    }

    /// <summary>
    /// PowerToys reads enterprise group policies here. OptiMouse is a personal tool, so every
    /// policy reports "not configured" and the user's own settings apply.
    /// </summary>
    public static class GPOWrapper
    {
        public static GpoRuleConfigured GetConfiguredMouseWithoutBordersEnabledValue() => GpoRuleConfigured.NotConfigured;

        public static GpoRuleConfigured GetConfiguredMwbClipboardSharingEnabledValue() => GpoRuleConfigured.NotConfigured;

        public static GpoRuleConfigured GetConfiguredMwbFileTransferEnabledValue() => GpoRuleConfigured.NotConfigured;

        public static GpoRuleConfigured GetConfiguredMwbUseOriginalUserInterfaceValue() => GpoRuleConfigured.NotConfigured;

        public static GpoRuleConfigured GetConfiguredMwbDisallowBlockingScreensaverValue() => GpoRuleConfigured.NotConfigured;

        public static GpoRuleConfigured GetConfiguredMwbAllowServiceModeValue() => GpoRuleConfigured.NotConfigured;

        public static GpoRuleConfigured GetConfiguredMwbSameSubnetOnlyValue() => GpoRuleConfigured.NotConfigured;

        public static GpoRuleConfigured GetConfiguredMwbValidateRemoteIpValue() => GpoRuleConfigured.NotConfigured;

        public static GpoRuleConfigured GetConfiguredMwbDisableUserDefinedIpMappingRulesValue() => GpoRuleConfigured.NotConfigured;

        public static string GetConfiguredMwbPolicyDefinedIpMappingRules() => string.Empty;
    }
}

namespace PowerToys.Interop
{
    public static class Constants
    {
        // In PowerToys the runner signals these events when its global hotkeys fire. OptiMouse
        // keeps the listeners so other tools can still trigger the actions.
        public static string MWBToggleEasyMouseEvent() => "Local\\OptiMouse-ToggleEasyMouseEvent";

        public static string MWBReconnectEvent() => "Local\\OptiMouse-ReconnectEvent";
    }
}
