using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using NitroDock.Models;
using NitroDock.Services;
using SkiaSharp;

namespace NitroDockSkinEditor;

public partial class MainForm : Form
{
    private SKBitmap? _source;
    private SKBitmap? _skin;
    private bool _ready;
    private readonly string? _startSkinsFolder;

    public MainForm(string? startSkinsFolder = null)
    {
        InitializeComponent();
        _startSkinsFolder = startSkinsFolder;
    }

    // Reads "--skins <folder>"; anything that is not an existing folder is ignored.
    public static string? ParseSkinsFolderArgument(string[] args)
    {
        for (int i = 0; i + 1 < args.Length; i++)
        {
            if (string.Equals(args[i], "--skins", StringComparison.OrdinalIgnoreCase))
            {
                return Directory.Exists(args[i + 1]) ? Path.GetFullPath(args[i + 1]) : null;
            }
        }

        return null;
    }

    private bool IsNineSlice => modeComboBox.SelectedIndex == 1;

    private bool IsFullImage => modeComboBox.SelectedIndex == 2;

    private bool IsPreviewVertical => orientationComboBox.SelectedIndex == 0;

    private int PreviewIconCount => lengthComboBox.SelectedIndex == 0 ? 5 : 10;

    private void MainForm_Load(object? sender, EventArgs e)
    {
        modeComboBox.SelectedIndex = 0;
        tileSizeComboBox.SelectedIndex = 1;
        orientationComboBox.SelectedIndex = 0;
        cornersComboBox.SelectedIndex = 0;
        lengthComboBox.SelectedIndex = 0;
        skinsFolderTextBox.Text = _startSkinsFolder ?? DefaultSkinsFolder(AppContext.BaseDirectory) ?? string.Empty;
        _ready = true;
        UpdateModeControls();
    }

    private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        previewPictureBox.Image?.Dispose();
        previewPictureBox.Image = null;
        _skin?.Dispose();
        _skin = null;
        _source?.Dispose();
        _source = null;
    }

    private void loadImageButton_Click(object? sender, EventArgs e)
    {
        if (openImageFileDialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        SKBitmap? loaded = SkinProcessor.LoadImage(openImageFileDialog.FileName, out string? error);
        if (loaded == null)
        {
            ShowProblem(error ?? "The image could not be loaded.");
            return;
        }

        // The old skin is dropped first, so changing the margin limits cannot draw it.
        _skin?.Dispose();
        _skin = null;
        _source?.Dispose();
        // Marked read-only so framing it on every slider step does not copy the whole picture.
        loaded.SetImmutable();
        _source = loaded;

        sourceInfoLabel.Text = $"{loaded.Width} x {loaded.Height} px";
        leftNumericUpDown.Maximum = SkinProcessor.MaxMargin(loaded.Width);
        rightNumericUpDown.Maximum = SkinProcessor.MaxMargin(loaded.Width);
        topNumericUpDown.Maximum = SkinProcessor.MaxMargin(loaded.Height);
        bottomNumericUpDown.Maximum = SkinProcessor.MaxMargin(loaded.Height);
        RebuildSkin();
    }

    private void modeComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        UpdateModeControls();
        RebuildSkin();
    }

    private void tileSizeComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        RebuildSkin();
    }

    private void autoSeamlessCheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        UpdateModeControls();
        RebuildSkin();
    }

    private void blendNumericUpDown_ValueChanged(object? sender, EventArgs e)
    {
        RebuildSkin();
    }

    private void brightnessTrackBar_ValueChanged(object? sender, EventArgs e)
    {
        RebuildSkin();
    }

    private void contrastTrackBar_ValueChanged(object? sender, EventArgs e)
    {
        RebuildSkin();
    }

    private void leftNumericUpDown_ValueChanged(object? sender, EventArgs e)
    {
        RenderPreview();
    }

    private void topNumericUpDown_ValueChanged(object? sender, EventArgs e)
    {
        RenderPreview();
    }

    private void rightNumericUpDown_ValueChanged(object? sender, EventArgs e)
    {
        RenderPreview();
    }

    private void bottomNumericUpDown_ValueChanged(object? sender, EventArgs e)
    {
        RenderPreview();
    }

    private void orientationComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        RebuildSkin();
    }

    private void cornersComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        RenderPreview();
    }

    private void lengthComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        RebuildSkin();
    }

    private void opacityTrackBar_ValueChanged(object? sender, EventArgs e)
    {
        RenderPreview();
    }

    private void zoomTrackBar_ValueChanged(object? sender, EventArgs e)
    {
        RebuildSkin();
    }

    private void panXTrackBar_ValueChanged(object? sender, EventArgs e)
    {
        RebuildSkin();
    }

    private void panYTrackBar_ValueChanged(object? sender, EventArgs e)
    {
        RebuildSkin();
    }

    private void previewPictureBox_SizeChanged(object? sender, EventArgs e)
    {
        FitPreview();
    }

    private void browseSkinsFolderButton_Click(object? sender, EventArgs e)
    {
        skinsFolderBrowserDialog.SelectedPath = skinsFolderTextBox.Text;
        if (skinsFolderBrowserDialog.ShowDialog(this) == DialogResult.OK)
        {
            skinsFolderTextBox.Text = skinsFolderBrowserDialog.SelectedPath;
        }
    }

    private void exportButton_Click(object? sender, EventArgs e)
    {
        if (_skin == null)
        {
            ShowProblem("Load an image first.");
            return;
        }

        string name = skinNameTextBox.Text.Trim();
        string skinsRoot = skinsFolderTextBox.Text.Trim();
        string? error = modeComboBox.SelectedIndex switch
        {
            1 => SkinProcessor.ExportNineSliceSkin(
                _skin,
                (int)leftNumericUpDown.Value,
                (int)topNumericUpDown.Value,
                (int)rightNumericUpDown.Value,
                (int)bottomNumericUpDown.Value,
                skinsRoot,
                name),
            2 => SkinProcessor.ExportFullImageSkin(_skin, skinsRoot, name),
            _ => SkinProcessor.ExportSeamlessSkin(_skin, skinsRoot, name)
        };

        if (error != null)
        {
            ShowProblem(error);
            return;
        }

        statusLabel.Text = $"Exported to {Path.Combine(skinsRoot, name)}";
    }

    private void ShowProblem(string message)
    {
        statusLabel.Text = message;
        MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void UpdateModeControls()
    {
        bool nineSlice = IsNineSlice;
        bool fullImage = IsFullImage;
        bool tile = !nineSlice && !fullImage;
        tileSizeComboBox.Enabled = tile;
        autoSeamlessCheckBox.Enabled = tile;
        blendNumericUpDown.Enabled = tile && autoSeamlessCheckBox.Checked;
        leftNumericUpDown.Enabled = nineSlice;
        topNumericUpDown.Enabled = nineSlice;
        rightNumericUpDown.Enabled = nineSlice;
        bottomNumericUpDown.Enabled = nineSlice;
        fullImagePanel.Enabled = fullImage;
        if (!fullImage)
        {
            clarityLabel.Text = "Clarity:";
        }
    }

    // For changes to the skin image itself.
    private void RebuildSkin()
    {
        if (!_ready || _source == null)
        {
            return;
        }

        float brightness = brightnessTrackBar.Value / 100f;
        float contrast = contrastTrackBar.Value / 100f;
        SKBitmap skin;
        if (IsNineSlice)
        {
            skin = SkinProcessor.AdjustTone(_source, brightness, contrast);
        }
        else if (IsFullImage)
        {
            Size size = SkinProcessor.PreviewSize(IsPreviewVertical, PreviewIconCount);
            float zoom = zoomTrackBar.Value / 100f;
            using SKBitmap strip = SkinProcessor.CreateFullImageStrip(
                _source, size.Width, size.Height, zoom, panXTrackBar.Value / 100f, panYTrackBar.Value / 100f);
            skin = SkinProcessor.AdjustTone(strip, brightness, contrast);

            float scale = SkinProcessor.FullImageScale(_source.Width, _source.Height, size.Width, size.Height, zoom);
            string rating = SkinProcessor.RateClarity(scale) switch
            {
                SkinClarity.Sharp => "Sharp",
                SkinClarity.SlightlySoft => "Slightly soft",
                _ => "Blurry"
            };
            clarityLabel.Text = $"Clarity: {rating} ({scale:0.00}x) at {size.Width} x {size.Height} px";
        }
        else
        {
            int tileSize = int.Parse((string)tileSizeComboBox.SelectedItem!);
            using SKBitmap tile = autoSeamlessCheckBox.Checked
                ? SkinProcessor.MakeSeamless(_source, tileSize, (float)blendNumericUpDown.Value / 100f)
                : SkinProcessor.ScaleToTile(_source, tileSize);
            skin = SkinProcessor.AdjustTone(tile, brightness, contrast);
        }

        _skin?.Dispose();
        _skin = skin;
        RenderPreview();
    }

    // For changes that only affect how the preview shows the skin.
    private void RenderPreview()
    {
        if (!_ready || _skin == null)
        {
            return;
        }

        SliceMargins? margins = IsNineSlice
            ? new SliceMargins(
                (int)leftNumericUpDown.Value,
                (int)topNumericUpDown.Value,
                (int)rightNumericUpDown.Value,
                (int)bottomNumericUpDown.Value)
            : null;

        using SKBitmap preview = SkinProcessor.RenderDockPreview(
            _skin,
            margins,
            IsPreviewVertical,
            (CornerStyle)Enum.Parse(typeof(CornerStyle), (string)cornersComboBox.SelectedItem!),
            PreviewIconCount,
            opacityTrackBar.Value / 100f,
            IsFullImage);

        Image? previous = previewPictureBox.Image;
        previewPictureBox.Image = ToBitmap(preview);
        previous?.Dispose();
        FitPreview();
    }

    // Shown at real size when it fits, shrunk only when it does not.
    private void FitPreview()
    {
        Image? image = previewPictureBox.Image;
        if (image == null)
        {
            return;
        }

        bool fits = image.Width <= previewPictureBox.ClientSize.Width
            && image.Height <= previewPictureBox.ClientSize.Height;
        previewPictureBox.SizeMode = fits ? PictureBoxSizeMode.CenterImage : PictureBoxSizeMode.Zoom;
    }

    private static Bitmap ToBitmap(SKBitmap source)
    {
        var bitmap = new Bitmap(source.Width, source.Height, PixelFormat.Format32bppPArgb);
        BitmapData data = bitmap.LockBits(
            new Rectangle(0, 0, source.Width, source.Height),
            ImageLockMode.WriteOnly,
            PixelFormat.Format32bppPArgb);
        try
        {
            var row = new byte[source.Width * 4];
            for (int y = 0; y < source.Height; y++)
            {
                Marshal.Copy(source.GetPixels() + (y * source.RowBytes), row, 0, row.Length);
                Marshal.Copy(row, 0, data.Scan0 + (y * data.Stride), row.Length);
            }
        }
        finally
        {
            bitmap.UnlockBits(data);
        }

        return bitmap;
    }

    // The Skins folder beside the editor wins. Without one, an editor built inside the source
    // tree uses the Skins folder of the newest dock build.
    public static string? DefaultSkinsFolder(string appBaseDir)
    {
        string baseDir = Path.TrimEndingDirectorySeparator(Path.GetFullPath(appBaseDir));
        string beside = Path.Combine(baseDir, "Skins");
        if (Directory.Exists(beside))
        {
            return beside;
        }

        var folder = new DirectoryInfo(baseDir);
        while (folder != null && !File.Exists(Path.Combine(folder.FullName, "NitroDock.csproj")))
        {
            folder = folder.Parent;
        }

        if (folder == null)
        {
            return null;
        }

        string? newest = new[] { "Debug", "Release" }
            .Select(configuration => Path.Combine(folder.FullName, "bin", configuration))
            .Where(build => File.Exists(Path.Combine(build, "NitroDock.exe")) && Directory.Exists(Path.Combine(build, "Skins")))
            .OrderByDescending(build => File.GetLastWriteTimeUtc(Path.Combine(build, "NitroDock.exe")))
            .FirstOrDefault();

        return newest == null ? null : Path.Combine(newest, "Skins");
    }
}
