// Copyright (c) Microsoft Corporation
// The Microsoft Corporation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.
// OptiMouse: trimmed to the members the setting types implement.

namespace Microsoft.PowerToys.Settings.UI.Library;

public interface ICmdLineRepresentable
{
    public static abstract bool TryParseFromCmd(string cmd, out object result);

    public abstract bool TryToCmdRepresentable(out string result);
}
