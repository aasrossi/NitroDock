using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Text;
using NitroDock.Models;

namespace NitroDock.Services;

public enum DropAction
{
    DeleteToRecycleBin,
    CopyOrMoveToFolder,
    LaunchAppWithFiles,
    PinAtIndex
}

public sealed record ShortcutInfo(string TargetPath, string Arguments, string WorkingDirectory, string Label);

public static class ShellHelper
{
    private const int MaxShortcutText = 32767;
    private const uint FoMove = 1;
    private const uint FoCopy = 2;
    private const uint FoDelete = 3;
    private const ushort FofAllowUndo = 0x0040;
    private const ushort FofWantNukeWarning = 0x4000;
    private const int DeOperationCancelled = 0x75;
    private const int ErrorCancelled = 1223;
    private const int MaxShellItems = 256;
    private const uint SigdnNormalDisplay = 0;
    private const uint SigdnDesktopAbsoluteParsing = 0x80028000;

    public const string ShellIdListFormat = "Shell IDList Array";
    public const string ThisPcName = "::{20D04FE0-3AEA-1069-A2D8-08002B30309D}";
    public const string NetworkName = "::{F02C1A0D-BE21-4350-88B0-7367FC96EF3C}";
    public const string ControlPanelName = "::{26EE0668-A00A-44D7-9371-BEB064C98683}";
    public const string RecycleBinName = "::{645FF040-5081-101B-9F08-00AA002F954E}";
    private const string ControlPanelCategoryName = "::{5399E694-6CE5-4D6C-8FCE-1D8870FDCBA0}";
    private static readonly Guid DownloadsFolderId = new("374DE290-123F-4565-9164-39C4925E467B");

    public static DropAction ClassifyDrop(DockItemConfig? iconTarget)
    {
        return iconTarget?.Kind switch
        {
            DockItemKind.RecycleBin => DropAction.DeleteToRecycleBin,
            DockItemKind.Folder or DockItemKind.Drive when Directory.Exists(iconTarget.TargetPath) => DropAction.CopyOrMoveToFolder,
            DockItemKind.FileOrApp when ResolveAppTarget(iconTarget) != null => DropAction.LaunchAppWithFiles,
            _ => DropAction.PinAtIndex
        };
    }

    // Lock Items protects the dock's contents; acting on an existing icon changes nothing on the dock.
    public static bool CanDrop(DropAction action, bool lockItems)
    {
        return !lockItems || action != DropAction.PinAtIndex;
    }

    public static DragDropEffects ChooseEffect(DropAction action, DragDropEffects allowed, bool shift)
    {
        bool canMove = (allowed & DragDropEffects.Move) != 0;
        bool canCopy = (allowed & DragDropEffects.Copy) != 0;

        if (action == DropAction.DeleteToRecycleBin)
        {
            return canMove ? DragDropEffects.Move : DragDropEffects.None;
        }

        if (action == DropAction.CopyOrMoveToFolder && shift && canMove)
        {
            return DragDropEffects.Move;
        }

        if (canCopy)
        {
            return DragDropEffects.Copy;
        }

        bool canLink = (allowed & DragDropEffects.Link) != 0;
        return canLink && action != DropAction.CopyOrMoveToFolder ? DragDropEffects.Link : DragDropEffects.None;
    }

    public static ShortcutInfo? ResolveShortcut(string path)
    {
        if (!HasExtension(path, ".lnk") || !File.Exists(path))
        {
            return null;
        }

        object? link = null;
        try
        {
            link = new ShellLinkObject();
            ((IPersistFile)link).Load(path, 0);
            var shellLink = (IShellLinkW)link;

            var target = new StringBuilder(MaxShortcutText);
            shellLink.GetPath(target, target.Capacity, IntPtr.Zero, 0);
            if (!IsUsableTarget(target.ToString()))
            {
                return null;
            }

            var arguments = new StringBuilder(MaxShortcutText);
            shellLink.GetArguments(arguments, arguments.Capacity);
            var workingDirectory = new StringBuilder(MaxShortcutText);
            shellLink.GetWorkingDirectory(workingDirectory, workingDirectory.Capacity);

            return new ShortcutInfo(
                target.ToString(),
                arguments.ToString(),
                Environment.ExpandEnvironmentVariables(workingDirectory.ToString()),
                Path.GetFileNameWithoutExtension(path));
        }
        catch (Exception ex) when (ex is COMException or IOException or UnauthorizedAccessException or ArgumentException)
        {
            return null;
        }
        finally
        {
            if (link != null)
            {
                Marshal.FinalReleaseComObject(link);
            }
        }
    }

    public static ShortcutInfo? ResolveAppTarget(DockItemConfig item)
    {
        if (item.Kind != DockItemKind.FileOrApp || string.IsNullOrWhiteSpace(item.TargetPath))
        {
            return null;
        }

        var app = new ShortcutInfo(item.TargetPath, item.Arguments ?? string.Empty, item.WorkingDirectory ?? string.Empty, item.Label);
        if (HasExtension(item.TargetPath, ".lnk"))
        {
            ShortcutInfo? link = ResolveShortcut(item.TargetPath);
            if (link == null)
            {
                return null;
            }

            app = app with
            {
                TargetPath = link.TargetPath,
                Arguments = $"{link.Arguments} {app.Arguments}".Trim(),
                WorkingDirectory = string.IsNullOrWhiteSpace(app.WorkingDirectory) ? link.WorkingDirectory : app.WorkingDirectory
            };
        }

        return HasExtension(app.TargetPath, ".exe") ? app : null;
    }

    public static string BuildArguments(string existing, IEnumerable<string> paths)
    {
        var parts = new List<string>();
        if (!string.IsNullOrWhiteSpace(existing))
        {
            parts.Add(existing.Trim());
        }

        foreach (string path in paths)
        {
            // A trailing backslash would otherwise escape the closing quote.
            parts.Add(path.EndsWith('\\') ? $"\"{path}\\\"" : $"\"{path}\"");
        }

        return string.Join(' ', parts);
    }

    public static DockItemConfig CreatePinnedItem(string path)
    {
        if (IsDriveRoot(path))
        {
            return CreateDriveItem(path);
        }

        ShortcutInfo? link = ResolveShortcut(path);
        string target = link?.TargetPath ?? path;
        string label = Path.GetFileNameWithoutExtension(path);
        if (string.IsNullOrWhiteSpace(label))
        {
            label = path;
        }

        return new DockItemConfig
        {
            Kind = Directory.Exists(target) ? DockItemKind.Folder : DockItemKind.FileOrApp,
            Label = label,
            TargetPath = target,
            Arguments = link?.Arguments ?? string.Empty,
            WorkingDirectory = link?.WorkingDirectory ?? string.Empty
        };
    }

    public static bool IsDriveRoot(string path)
    {
        return path.Length == 3 && char.IsAsciiLetter(path[0]) && path[1] == ':' && path[2] == '\\';
    }

    public static DockItemConfig CreateDriveItem(string root)
    {
        string volume = string.Empty;
        try
        {
            volume = new DriveInfo(root).VolumeLabel;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // An empty or locked drive has no readable label; the drive letter still identifies it.
        }

        string letter = root.TrimEnd('\\');
        string label = string.IsNullOrWhiteSpace(volume) ? $"Drive ({letter})" : $"{volume} ({letter})";
        return CreateSystemItem(label, DockItemKind.Drive, root);
    }

    public static List<DockItemConfig> GetReadyDrives()
    {
        return DriveInfo.GetDrives().Where(drive => drive.IsReady).Select(drive => CreateDriveItem(drive.Name)).ToList();
    }

    // Real folders become Folder items, so files can still be dropped onto them.
    public static List<DockItemConfig> GetSystemItems()
    {
        var items = new List<DockItemConfig>
        {
            CreateSystemItem("This PC", DockItemKind.ShellFolder, ThisPcName),
            CreateSystemItem("Network", DockItemKind.ShellFolder, NetworkName),
            CreateSystemItem("Recycle Bin", DockItemKind.RecycleBin, "shell:RecycleBinFolder", "Recycle Bin.png"),
            CreateSystemItem("Control Panel", DockItemKind.ShellFolder, ControlPanelName),
            CreateFolderItem("User Profile", Environment.SpecialFolder.UserProfile),
            CreateFolderItem("Documents", Environment.SpecialFolder.MyDocuments, "My Documents.png"),
            CreateSystemItem("Downloads", DockItemKind.Folder, GetDownloadsPath()),
            CreateFolderItem("Desktop", Environment.SpecialFolder.DesktopDirectory),
            CreateFolderItem("Pictures", Environment.SpecialFolder.MyPictures),
            CreateFolderItem("Music", Environment.SpecialFolder.MyMusic),
            CreateFolderItem("Videos", Environment.SpecialFolder.MyVideos),
            CreateFolderItem("Windows", Environment.SpecialFolder.Windows),
            CreateFolderItem("Program Files", Environment.SpecialFolder.ProgramFiles)
        };

        // GetFolderPath returns an empty string for a folder this account does not have.
        items.RemoveAll(item => string.IsNullOrEmpty(item.TargetPath));
        return items;
    }

    // Virtual items such as This PC are dragged as ID lists rather than file paths.
    public static List<DockItemConfig> ReadShellIdList(object? data)
    {
        byte[]? bytes = data is MemoryStream stream ? stream.ToArray() : data as byte[];
        var items = new List<DockItemConfig>();
        foreach (byte[] idList in SplitShellIdList(bytes))
        {
            DockItemConfig? item = CreateShellItem(
                GetShellName(idList, SigdnDesktopAbsoluteParsing),
                GetShellName(idList, SigdnNormalDisplay));
            if (item != null)
            {
                items.Add(item);
            }
        }

        return items;
    }

    // Layout: item count, count + 1 offsets (parent folder first), then the ID lists. The data is untrusted.
    public static List<byte[]> SplitShellIdList(byte[]? data)
    {
        var lists = new List<byte[]>();
        if (data == null || data.Length < 8)
        {
            return lists;
        }

        uint count = BitConverter.ToUInt32(data, 0);
        if (count == 0 || count > MaxShellItems || data.Length < 4 * (count + 2))
        {
            return lists;
        }

        int parentOffset = (int)Math.Min(BitConverter.ToUInt32(data, 4), int.MaxValue);
        int parentLength = MeasureIdList(data, parentOffset);
        if (parentLength < 0)
        {
            return lists;
        }

        for (int i = 1; i <= count; i++)
        {
            int offset = (int)Math.Min(BitConverter.ToUInt32(data, 4 + (4 * i)), int.MaxValue);
            int length = MeasureIdList(data, offset);
            if (length <= 0)
            {
                continue;
            }

            // Absolute ID list: the parent's entries, the child's entries, then a two-byte terminator.
            var absolute = new byte[parentLength + length + 2];
            Array.Copy(data, parentOffset, absolute, 0, parentLength);
            Array.Copy(data, offset, absolute, parentLength, length);
            lists.Add(absolute);
        }

        return lists;
    }

    public static DockItemConfig? CreateShellItem(string? parsingName, string? displayName)
    {
        if (string.IsNullOrWhiteSpace(parsingName))
        {
            return null;
        }

        DockItemKind kind;
        if (parsingName.Equals(RecycleBinName, StringComparison.OrdinalIgnoreCase))
        {
            kind = DockItemKind.RecycleBin;
        }
        else if (parsingName.StartsWith("::{", StringComparison.Ordinal))
        {
            kind = DockItemKind.ShellFolder;
        }
        else if (IsDriveRoot(parsingName))
        {
            kind = DockItemKind.Drive;
        }
        else if (Directory.Exists(parsingName))
        {
            kind = DockItemKind.Folder;
        }
        else
        {
            return File.Exists(parsingName) ? CreatePinnedItem(parsingName) : null;
        }

        return CreateSystemItem(string.IsNullOrWhiteSpace(displayName) ? parsingName : displayName, kind, parsingName);
    }

    public static bool IsControlPanel(string path)
    {
        string name = path.EndsWith(@"\0", StringComparison.Ordinal) ? path[..^2] : path;
        return name.Equals(ControlPanelName, StringComparison.OrdinalIgnoreCase) ||
               name.Equals(ControlPanelCategoryName, StringComparison.OrdinalIgnoreCase);
    }

    // explorer.exe runs whatever it is handed, so only places may be passed to it.
    public static bool IsExplorerTarget(string path)
    {
        if (path.StartsWith("::{", StringComparison.Ordinal))
        {
            return path.Split('\\').All(IsShellSegment);
        }

        return Path.IsPathFullyQualified(path) && Directory.Exists(path);
    }

    private static bool IsShellSegment(string segment)
    {
        return (segment.StartsWith("::", StringComparison.Ordinal) && Guid.TryParse(segment.AsSpan(2), out _)) ||
               (segment.Length > 0 && segment.All(char.IsAsciiDigit)) ||
               segment.EndsWith(".library-ms", StringComparison.OrdinalIgnoreCase);
    }

    // Returns the length without the two-byte terminator, or -1 if the list runs outside the buffer.
    private static int MeasureIdList(byte[] data, int offset)
    {
        long position = offset;
        while (position + 2 <= data.Length)
        {
            int size = BitConverter.ToUInt16(data, (int)position);
            if (size == 0)
            {
                return (int)(position - offset);
            }

            if (size < 2)
            {
                return -1;
            }

            position += size;
        }

        return -1;
    }

    private static string? GetShellName(byte[] idList, uint nameType)
    {
        GCHandle pinned = GCHandle.Alloc(idList, GCHandleType.Pinned);
        try
        {
            if (SHGetNameFromIDList(pinned.AddrOfPinnedObject(), nameType, out IntPtr name) != 0)
            {
                return null;
            }

            try
            {
                return Marshal.PtrToStringUni(name);
            }
            finally
            {
                Marshal.FreeCoTaskMem(name);
            }
        }
        finally
        {
            pinned.Free();
        }
    }

    private static DockItemConfig CreateFolderItem(string label, Environment.SpecialFolder folder, string? icon = null)
    {
        return CreateSystemItem(label, DockItemKind.Folder, Environment.GetFolderPath(folder), icon);
    }

    private static DockItemConfig CreateSystemItem(string label, DockItemKind kind, string target, string? icon = null)
    {
        return new DockItemConfig { Kind = kind, Label = label, TargetPath = target, CustomIconPath = icon };
    }

    private static string GetDownloadsPath()
    {
        int result = SHGetKnownFolderPath(in DownloadsFolderId, 0, IntPtr.Zero, out IntPtr path);
        try
        {
            return result == 0 ? Marshal.PtrToStringUni(path) ?? string.Empty : string.Empty;
        }
        finally
        {
            Marshal.FreeCoTaskMem(path);
        }
    }

    public static string? FindUnsafePathReason(string path, bool requireRecycleBin)
    {
        if (string.IsNullOrWhiteSpace(path) || path.IndexOfAny(['*', '?', '\0']) >= 0)
        {
            return "the path is empty or contains a wildcard";
        }

        if (!Path.IsPathFullyQualified(path))
        {
            return "it is not a full path";
        }

        string fullPath = Path.GetFullPath(path);
        if (Path.GetDirectoryName(fullPath) == null)
        {
            return "a whole drive or share cannot be used";
        }

        if (requireRecycleBin &&
            (fullPath.StartsWith(@"\\", StringComparison.Ordinal) || new DriveInfo(fullPath[..1]).DriveType != DriveType.Fixed))
        {
            return "network and removable drives have no Recycle Bin";
        }

        return null;
    }

    public static string? SendToRecycleBin(IntPtr hwnd, string[] paths)
    {
        return RunFileOperation(hwnd, FoDelete, paths, null, FofAllowUndo | FofWantNukeWarning);
    }

    public static string? CopyOrMoveToFolder(IntPtr hwnd, string[] paths, string destFolder, bool move)
    {
        if (!Path.IsPathFullyQualified(destFolder) || destFolder.IndexOfAny(['*', '?', '\0']) >= 0 || !Directory.Exists(destFolder))
        {
            return $"The destination folder '{destFolder}' is not available.";
        }

        return RunFileOperation(hwnd, move ? FoMove : FoCopy, paths, Path.GetFullPath(destFolder), FofAllowUndo);
    }

    // Returns null on success or when the user cancels, otherwise the message to show.
    private static string? RunFileOperation(IntPtr hwnd, uint function, string[] paths, string? destination, ushort flags)
    {
        if (paths.Length == 0)
        {
            return null;
        }

        // shellapi.h packs this structure differently for 32-bit processes.
        if (!Environment.Is64BitProcess)
        {
            return "File operations need the 64-bit build of NitroDock.";
        }

        var fullPaths = new string[paths.Length];
        for (int i = 0; i < paths.Length; i++)
        {
            string? reason = FindUnsafePathReason(paths[i], function == FoDelete);
            if (reason != null)
            {
                return $"'{paths[i]}' was refused: {reason}. No files were changed.";
            }

            fullPaths[i] = Path.TrimEndingDirectorySeparator(Path.GetFullPath(paths[i]));
        }

        // Both lists must end with two null characters; the marshaller adds the second one.
        IntPtr from = Marshal.StringToHGlobalUni(string.Join('\0', fullPaths) + '\0');
        IntPtr to = destination == null ? IntPtr.Zero : Marshal.StringToHGlobalUni(destination + '\0');
        try
        {
            var operation = new SHFILEOPSTRUCTW { hwnd = hwnd, wFunc = function, pFrom = from, pTo = to, fFlags = flags };
            int result = SHFileOperationW(ref operation);
            if (result == 0 || operation.fAnyOperationsAborted || result == DeOperationCancelled || result == ErrorCancelled)
            {
                return null;
            }

            return $"Windows reported error 0x{result:X} for the file operation.";
        }
        finally
        {
            Marshal.FreeHGlobal(from);
            Marshal.FreeHGlobal(to);
        }
    }

    private static bool IsUsableTarget(string target)
    {
        // Advertised (Windows Installer) shortcuts point at a cached icon stub, so keep the .lnk for those.
        string installerCache = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Installer");
        return !target.StartsWith(installerCache, StringComparison.OrdinalIgnoreCase) &&
               (File.Exists(target) || Directory.Exists(target));
    }

    private static bool HasExtension(string path, string extension)
    {
        return string.Equals(Path.GetExtension(path), extension, StringComparison.OrdinalIgnoreCase);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct SHFILEOPSTRUCTW
    {
        public IntPtr hwnd;
        public uint wFunc;
        public IntPtr pFrom;
        public IntPtr pTo;
        public ushort fFlags;
        [MarshalAs(UnmanagedType.Bool)]
        public bool fAnyOperationsAborted;
        public IntPtr hNameMappings;
        public IntPtr lpszProgressTitle;
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern int SHFileOperationW(ref SHFILEOPSTRUCTW lpFileOp);

    [DllImport("shell32.dll")]
    private static extern int SHGetNameFromIDList(IntPtr idList, uint nameType, out IntPtr name);

    [DllImport("shell32.dll")]
    private static extern int SHGetKnownFolderPath(in Guid folderId, uint flags, IntPtr token, out IntPtr path);

    [ComImport]
    [Guid("00021401-0000-0000-C000-000000000046")]
    private class ShellLinkObject
    {
    }

    // Declared in vtable order; only the getters up to GetArguments are used.
    [ComImport]
    [Guid("000214F9-0000-0000-C000-000000000046")]
    [InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    private interface IShellLinkW
    {
        void GetPath([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder file, int maxPath, IntPtr findData, uint flags);
        void GetIDList(out IntPtr idList);
        void SetIDList(IntPtr idList);
        void GetDescription([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder name, int maxName);
        void SetDescription([MarshalAs(UnmanagedType.LPWStr)] string name);
        void GetWorkingDirectory([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder directory, int maxPath);
        void SetWorkingDirectory([MarshalAs(UnmanagedType.LPWStr)] string directory);
        void GetArguments([Out, MarshalAs(UnmanagedType.LPWStr)] StringBuilder arguments, int maxPath);
    }
}
