using NitroDock.Services;

namespace NitroDock;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var manager = new DockManager();
        Application.Run(manager);
    }
}
