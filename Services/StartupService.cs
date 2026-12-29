using Microsoft.Win32;

namespace NitroDock.Services;

// Current-user startup entry; it needs no administrator rights.
public static class StartupService
{
    public const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    public const string ValueName = "NitroDock";

    public static bool IsEnabled() => IsEnabled(RunKeyPath);

    public static bool IsEnabled(string keyPath)
    {
        using RegistryKey? key = Registry.CurrentUser.OpenSubKey(keyPath);
        return key?.GetValue(ValueName) is string command && command.Length > 0;
    }

    public static void SetEnabled(bool enabled, string exePath) => SetEnabled(enabled, exePath, RunKeyPath);

    public static void SetEnabled(bool enabled, string exePath, string keyPath)
    {
        if (!enabled)
        {
            using RegistryKey? existing = Registry.CurrentUser.OpenSubKey(keyPath, writable: true);
            existing?.DeleteValue(ValueName, throwOnMissingValue: false);
            return;
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(exePath);
        using RegistryKey key = Registry.CurrentUser.CreateSubKey(keyPath);
        key.SetValue(ValueName, $"\"{exePath}\"", RegistryValueKind.String);
    }
}
