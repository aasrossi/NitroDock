using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using NitroDock.Models;
using NitroDock.Services;
using SkiaSharp;

namespace NitroDock.UI;

public partial class ItemPropertiesForm : Form
{
    public const int MaxThumbnails = 500;
    private const int ThumbnailSize = 48;
    private static readonly string[] IconExtensions = [".png", ".ico", ".jpg", ".jpeg", ".bmp"];

    private readonly DockItemConfig _item;
    private readonly DockItemConfig _draft;
    private readonly IconService _icons = new();

    public ItemPropertiesForm(DockItemConfig item)
    {
        InitializeComponent();

        _item = item;
        _draft = CreateDraft(item);

        nameTextBox.Text = _draft.Label;
        targetTextBox.Text = _draft.TargetPath;
        startInTextBox.Text = _draft.WorkingDirectory;
        argumentsTextBox.Text = _draft.Arguments;
        // A hand-edited config can hold a number that is not a known style.
        runComboBox.SelectedIndex = Enum.IsDefined(_draft.RunWindowStyle) ? (int)_draft.RunWindowStyle : 0;

        bool editTarget = SupportsTargetEditing(item.Kind);
        targetTextBox.Enabled = editTarget;
        browseTargetButton.Enabled = editTarget;
        startInTextBox.Enabled = editTarget;
        browseStartInButton.Enabled = editTarget;
        argumentsTextBox.Enabled = editTarget;
        runComboBox.Enabled = editTarget;

        iconOpenFileDialog.InitialDirectory = AppPaths.IconsDir;

        // The image list copies each thumbnail only once its handle exists.
        _ = iconImageList.Handle;
        iconListView.BeginUpdate();
        foreach (string file in FindIconFiles(AppPaths.IconsDir))
        {
            using Bitmap? thumbnail = TryLoadThumbnail(file);
            if (thumbnail == null)
            {
                continue;
            }

            iconImageList.Images.Add(thumbnail);
            iconListView.Items.Add(new ListViewItem(Path.GetFileNameWithoutExtension(file), iconImageList.Images.Count - 1) { Tag = file });
        }
        iconListView.EndUpdate();

        UpdatePreview();
    }

    // True after OK when the icon or target differs, so cached icons must be dropped.
    public bool IconOrTargetChanged { get; private set; }

    public static bool SupportsTargetEditing(DockItemKind kind) =>
        kind is not (DockItemKind.RecycleBin or DockItemKind.ShellFolder or DockItemKind.Drive);

    public static ProcessWindowStyle ToProcessWindowStyle(DockRunWindowStyle style) => style switch
    {
        DockRunWindowStyle.Minimized => ProcessWindowStyle.Minimized,
        DockRunWindowStyle.Maximized => ProcessWindowStyle.Maximized,
        _ => ProcessWindowStyle.Normal
    };

    public static DockItemConfig CreateDraft(DockItemConfig source) => new()
    {
        Id = source.Id,
        Kind = source.Kind,
        Label = source.Label,
        TargetPath = source.TargetPath,
        Arguments = source.Arguments,
        WorkingDirectory = source.WorkingDirectory,
        RunWindowStyle = source.RunWindowStyle,
        CustomIconPath = source.CustomIconPath,
        ContainerBackColorArgb = source.ContainerBackColorArgb,
        ContainerTexturePath = source.ContainerTexturePath,
        ContainerOpacity = source.ContainerOpacity
    };

    // Copies the edited fields onto the item; returns true if the icon or target changed.
    public static bool ApplyDraft(DockItemConfig item, DockItemConfig draft)
    {
        bool changed = item.CustomIconPath != draft.CustomIconPath;
        item.Label = draft.Label;
        item.CustomIconPath = draft.CustomIconPath;

        if (SupportsTargetEditing(item.Kind))
        {
            changed |= item.TargetPath != draft.TargetPath;
            item.TargetPath = draft.TargetPath;
            item.WorkingDirectory = draft.WorkingDirectory;
            item.Arguments = draft.Arguments;
            item.RunWindowStyle = draft.RunWindowStyle;
        }

        return changed;
    }

    // Returns a square thumbnail that keeps the aspect ratio, or null if the file is not a readable image.
    public static Bitmap? TryLoadThumbnail(string path)
    {
        try
        {
            using Bitmap? source = LoadImage(path);
            if (source == null)
            {
                return null;
            }

            var thumbnail = new Bitmap(ThumbnailSize, ThumbnailSize);
            using Graphics graphics = Graphics.FromImage(thumbnail);
            graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            float scale = Math.Min((float)ThumbnailSize / source.Width, (float)ThumbnailSize / source.Height);
            float width = source.Width * scale;
            float height = source.Height * scale;
            graphics.DrawImage(source, (ThumbnailSize - width) / 2f, (ThumbnailSize - height) / 2f, width, height);
            return thumbnail;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or ArgumentException
            or ExternalException or Win32Exception or InvalidOperationException)
        {
            return null;
        }
    }

    private static Bitmap? LoadImage(string path)
    {
        if (path.EndsWith(".ico", StringComparison.OrdinalIgnoreCase))
        {
            using var icon = new Icon(path, new Size(64, 64));
            return icon.ToBitmap();
        }

        using SKBitmap? decoded = SKBitmap.Decode(File.ReadAllBytes(path));
        if (decoded == null)
        {
            return null;
        }

        using SKImage image = SKImage.FromBitmap(decoded);
        return ToBitmap(image);
    }

    private static Bitmap ToBitmap(SKImage image)
    {
        using SKData data = image.Encode(SKEncodedImageFormat.Png, 100);
        using var stream = new MemoryStream(data.ToArray());
        using var streamBound = new Bitmap(stream);
        return new Bitmap(streamBound);
    }

    private static List<string> FindIconFiles(string folder)
    {
        if (!Directory.Exists(folder))
        {
            return [];
        }

        var options = new EnumerationOptions
        {
            RecurseSubdirectories = true,
            IgnoreInaccessible = true,
            MaxRecursionDepth = 8
        };

        try
        {
            return Directory.EnumerateFiles(folder, "*", options)
                .Where(file => IconExtensions.Contains(Path.GetExtension(file), StringComparer.OrdinalIgnoreCase))
                .Take(MaxThumbnails)
                .OrderBy(file => Path.GetFileName(file), StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            return [];
        }
    }

    private void UpdatePreview()
    {
        Image? previous = iconPreviewPictureBox.Image;
        iconPreviewPictureBox.Image = ToBitmap(_icons.GetItemIcon(_draft));
        previous?.Dispose();
    }

    private void iconListView_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (iconListView.SelectedItems.Count == 0 || iconListView.SelectedItems[0].Tag is not string file)
        {
            return;
        }

        _draft.CustomIconPath = AppPaths.MakeRelativeIfInside(file, AppPaths.IconsDir);
        UpdatePreview();
    }

    private void browseIconButton_Click(object? sender, EventArgs e)
    {
        if (iconOpenFileDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        using Bitmap? thumbnail = TryLoadThumbnail(iconOpenFileDialog.FileName);
        if (thumbnail == null)
        {
            MessageBox.Show(this, "That file could not be read as an image.", "Icon Settings", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        iconListView.SelectedItems.Clear();
        _draft.CustomIconPath = AppPaths.MakeRelativeIfInside(iconOpenFileDialog.FileName, AppPaths.IconsDir);
        UpdatePreview();
    }

    private void resetIconButton_Click(object? sender, EventArgs e)
    {
        iconListView.SelectedItems.Clear();
        _draft.CustomIconPath = null;
        UpdatePreview();
    }

    private void browseTargetButton_Click(object? sender, EventArgs e)
    {
        string selected;
        if (_item.Kind == DockItemKind.Folder)
        {
            if (Directory.Exists(targetTextBox.Text))
            {
                targetFolderBrowserDialog.SelectedPath = targetTextBox.Text;
            }
            if (targetFolderBrowserDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }
            selected = targetFolderBrowserDialog.SelectedPath;
        }
        else
        {
            string? folder = Path.GetDirectoryName(targetTextBox.Text);
            if (Directory.Exists(folder))
            {
                targetOpenFileDialog.InitialDirectory = folder;
            }
            if (targetOpenFileDialog.ShowDialog(this) != DialogResult.OK)
            {
                return;
            }
            selected = targetOpenFileDialog.FileName;
        }

        targetTextBox.Text = selected;
        _draft.TargetPath = selected;
        UpdatePreview();
    }

    private void browseStartInButton_Click(object? sender, EventArgs e)
    {
        if (Directory.Exists(startInTextBox.Text))
        {
            startInFolderBrowserDialog.SelectedPath = startInTextBox.Text;
        }

        if (startInFolderBrowserDialog.ShowDialog(this) == DialogResult.OK)
        {
            startInTextBox.Text = startInFolderBrowserDialog.SelectedPath;
        }
    }

    private void okButton_Click(object? sender, EventArgs e)
    {
        _draft.Label = nameTextBox.Text.Trim();
        _draft.TargetPath = targetTextBox.Text.Trim().Trim('"');
        _draft.WorkingDirectory = startInTextBox.Text.Trim().Trim('"');
        _draft.Arguments = argumentsTextBox.Text;
        _draft.RunWindowStyle = (DockRunWindowStyle)runComboBox.SelectedIndex;

        IconOrTargetChanged = ApplyDraft(_item, _draft);
        DialogResult = DialogResult.OK;
    }

    private void ItemPropertiesForm_Disposed(object? sender, EventArgs e)
    {
        iconPreviewPictureBox.Image?.Dispose();
        _icons.Dispose();
    }
}
