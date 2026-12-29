using SkiaSharp;

namespace NitroDockIconEditor;

public partial class MainForm : Form
{
    private static readonly Color DefaultRimColor = Color.FromArgb(0, 229, 255);

    private SKBitmap? _source;
    private SKBitmap? _prepared;
    private (bool, int, int, bool, bool, int) _preparedKey;
    private SKBitmap? _icon;
    private Color _customRimColor = DefaultRimColor;
    private bool _flipped;
    private int _rotation;
    private bool _ready;
    private readonly string _iconsFolder;

    public MainForm(string? startIconsFolder = null)
    {
        InitializeComponent();
        _iconsFolder = startIconsFolder ?? DefaultIconsFolder(AppContext.BaseDirectory);
    }

    // Reads "--icons <folder>"; anything that is not an existing folder is ignored.
    public static string? ParseIconsFolderArgument(string[] args)
    {
        for (int i = 0; i + 1 < args.Length; i++)
        {
            if (string.Equals(args[i], "--icons", StringComparison.OrdinalIgnoreCase))
            {
                return Directory.Exists(args[i + 1]) ? Path.GetFullPath(args[i + 1]) : null;
            }
        }

        return null;
    }

    // From its own build output (<project>\Editors\Icon\bin\<configuration>) the editor points at
    // the newest dock build; anywhere else the Icons folder sits beside it.
    public static string DefaultIconsFolder(string appBaseDir)
    {
        string baseDir = Path.TrimEndingDirectorySeparator(Path.GetFullPath(appBaseDir));
        DirectoryInfo? icon = new DirectoryInfo(baseDir).Parent?.Parent;
        DirectoryInfo? project = icon?.Parent?.Parent;
        if (string.Equals(icon?.Name, "Icon", StringComparison.OrdinalIgnoreCase) &&
            project != null && File.Exists(Path.Combine(project.FullName, "NitroDock.csproj")))
        {
            string? newest = new[] { "Debug", "Release" }
                .Select(configuration => Path.Combine(project.FullName, "bin", configuration))
                .Where(build => File.Exists(Path.Combine(build, "NitroDock.exe")))
                .OrderByDescending(build => File.GetLastWriteTimeUtc(Path.Combine(build, "NitroDock.exe")))
                .FirstOrDefault();
            if (newest != null)
            {
                return Path.Combine(newest, "Icons");
            }
        }

        return Path.Combine(baseDir, "Icons");
    }

    private void MainForm_Load(object? sender, EventArgs e)
    {
        Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        shapeComboBox.SelectedIndex = 0;
        rimComboBox.SelectedIndex = 0;
        saveFolderLabel.Text = "Saves to: " + _iconsFolder;
        toolTip.SetToolTip(saveFolderLabel, _iconsFolder);
        _ready = true;
        UpdateValueLabels();
        RebuildIcon();
    }

    private void MainForm_FormClosed(object? sender, FormClosedEventArgs e)
    {
        previewPictureBox.Image?.Dispose();
        previewPictureBox.Image = null;
        _icon?.Dispose();
        _icon = null;
        _prepared?.Dispose();
        _prepared = null;
        _source?.Dispose();
        _source = null;
    }

    private void loadImageButton_Click(object? sender, EventArgs e)
    {
        if (openImageFileDialog.ShowDialog(this) == DialogResult.OK)
        {
            LoadSource(openImageFileDialog.FileName);
        }
    }

    private void extractButton_Click(object? sender, EventArgs e)
    {
        if (openProgramFileDialog.ShowDialog(this) == DialogResult.OK)
        {
            LoadSource(openProgramFileDialog.FileName);
        }
    }

    private void autoTrimCheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        RebuildIcon();
    }

    private void zoomTrackBar_ValueChanged(object? sender, EventArgs e)
    {
        UpdateValueLabels();
        RebuildIcon();
    }

    private void panXTrackBar_ValueChanged(object? sender, EventArgs e)
    {
        UpdateValueLabels();
        RebuildIcon();
    }

    private void panYTrackBar_ValueChanged(object? sender, EventArgs e)
    {
        UpdateValueLabels();
        RebuildIcon();
    }

    private void paddingTrackBar_ValueChanged(object? sender, EventArgs e)
    {
        UpdateValueLabels();
        RebuildIcon();
    }

    private void shapeComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        var shape = (ShapeMask)shapeComboBox.SelectedIndex;
        cornerRadiusNumericUpDown.Enabled = shape is ShapeMask.RoundedSquare or ShapeMask.DiagonalChamfer;
        RebuildIcon();
    }

    private void cornerRadiusNumericUpDown_ValueChanged(object? sender, EventArgs e)
    {
        RebuildIcon();
    }

    // The picture is mirrored before it is turned, so the turn is reversed to mirror what is on screen.
    private void flipHorizontalButton_Click(object? sender, EventArgs e)
    {
        _flipped = !_flipped;
        _rotation = (360 - _rotation) % 360;
        RebuildIcon();
    }

    private void rotateButton_Click(object? sender, EventArgs e)
    {
        _rotation = (_rotation + 90) % 360;
        RebuildIcon();
    }

    private void removeBackgroundCheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        toleranceTrackBar.Enabled = removeBackgroundCheckBox.Checked;
        featherNumericUpDown.Enabled = removeBackgroundCheckBox.Checked;
        RebuildIcon();
    }

    private void toleranceTrackBar_ValueChanged(object? sender, EventArgs e)
    {
        UpdateValueLabels();
        RebuildIcon();
    }

    private void featherNumericUpDown_ValueChanged(object? sender, EventArgs e)
    {
        RebuildIcon();
    }

    private void glassCheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        RebuildIcon();
    }

    private void dropShadowCheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        RebuildIcon();
    }

    private void outerGlowCheckBox_CheckedChanged(object? sender, EventArgs e)
    {
        RebuildIcon();
    }

    private void rimComboBox_SelectedIndexChanged(object? sender, EventArgs e)
    {
        var rim = (RimPreset)rimComboBox.SelectedIndex;
        customRimColorButton.Enabled = rim == RimPreset.Custom;
        rimThicknessNumericUpDown.Enabled = rim != RimPreset.None;
        RebuildIcon();
    }

    private void customRimColorButton_Click(object? sender, EventArgs e)
    {
        rimColorDialog.Color = _customRimColor;
        if (rimColorDialog.ShowDialog(this) == DialogResult.OK)
        {
            _customRimColor = rimColorDialog.Color;
            RebuildIcon();
        }
    }

    private void rimThicknessNumericUpDown_ValueChanged(object? sender, EventArgs e)
    {
        RebuildIcon();
    }

    private void hueTrackBar_ValueChanged(object? sender, EventArgs e)
    {
        UpdateValueLabels();
        RebuildIcon();
    }

    private void saturationTrackBar_ValueChanged(object? sender, EventArgs e)
    {
        UpdateValueLabels();
        RebuildIcon();
    }

    private void brightnessTrackBar_ValueChanged(object? sender, EventArgs e)
    {
        UpdateValueLabels();
        RebuildIcon();
    }

    private void contrastTrackBar_ValueChanged(object? sender, EventArgs e)
    {
        UpdateValueLabels();
        RebuildIcon();
    }

    private void resetEffectsButton_Click(object? sender, EventArgs e)
    {
        // The icon is rebuilt once at the end, not once for every control.
        _ready = false;
        removeBackgroundCheckBox.Checked = false;
        toleranceTrackBar.Value = 28;
        featherNumericUpDown.Value = 1;
        glassCheckBox.Checked = false;
        dropShadowCheckBox.Checked = false;
        outerGlowCheckBox.Checked = false;
        rimComboBox.SelectedIndex = 0;
        rimThicknessNumericUpDown.Value = 4;
        hueTrackBar.Value = 0;
        saturationTrackBar.Value = 0;
        brightnessTrackBar.Value = 0;
        contrastTrackBar.Value = 0;
        _customRimColor = DefaultRimColor;
        _flipped = false;
        _rotation = 0;
        _ready = true;
        UpdateValueLabels();
        RebuildIcon();
    }

    private void exportButton_Click(object? sender, EventArgs e)
    {
        if (_icon == null)
        {
            ShowProblem("Load an image or extract an icon first.");
            return;
        }

        string name = iconNameTextBox.Text.Trim();
        bool alsoIco = alsoIcoCheckBox.Checked;
        if (IconProcessor.ValidateName(name) == null)
        {
            IReadOnlyList<string> existing = IconProcessor.ExistingTargets(_iconsFolder, name, alsoIco);
            if (existing.Count > 0 && MessageBox.Show(this,
                    $"Replace {string.Join(" and ", existing.Select(Path.GetFileName))}?", Text,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }
        }

        string? error = IconProcessor.Export(_icon, _iconsFolder, name, alsoIco, overwrite: true);
        if (error != null)
        {
            ShowProblem(error);
            return;
        }

        statusLabel.Text = alsoIco ? $"Exported {name}.png and {name}.ico" : $"Exported {name}.png";
    }

    private void LoadSource(string path)
    {
        SKBitmap? loaded = IconProcessor.LoadSource(path, out string? error);
        if (loaded == null)
        {
            ShowProblem(error ?? "The file could not be loaded.");
            return;
        }

        _source?.Dispose();
        _source = loaded;
        _prepared?.Dispose();
        _prepared = null;
        sourceInfoLabel.Text = $"{Path.GetFileName(path)} - {loaded.Width} x {loaded.Height} px";
        statusLabel.Text = string.Empty;
        RebuildIcon();
    }

    private IconSettings CurrentSettings()
    {
        return new IconSettings(
            autoTrimCheckBox.Checked,
            zoomTrackBar.Value,
            panXTrackBar.Value,
            panYTrackBar.Value,
            paddingTrackBar.Value,
            (ShapeMask)shapeComboBox.SelectedIndex,
            (int)cornerRadiusNumericUpDown.Value,
            removeBackgroundCheckBox.Checked,
            toleranceTrackBar.Value,
            (int)featherNumericUpDown.Value,
            glassCheckBox.Checked,
            (RimPreset)rimComboBox.SelectedIndex,
            (uint)_customRimColor.ToArgb(),
            (int)rimThicknessNumericUpDown.Value,
            dropShadowCheckBox.Checked,
            outerGlowCheckBox.Checked,
            hueTrackBar.Value,
            saturationTrackBar.Value,
            brightnessTrackBar.Value,
            contrastTrackBar.Value,
            _flipped,
            _rotation);
    }

    private void UpdateValueLabels()
    {
        zoomLabel.Text = $"Zoom {zoomTrackBar.Value}%";
        panXLabel.Text = $"Pan X {panXTrackBar.Value}%";
        panYLabel.Text = $"Pan Y {panYTrackBar.Value}%";
        paddingLabel.Text = $"Padding {paddingTrackBar.Value}%";
        toleranceLabel.Text = $"Tolerance {toleranceTrackBar.Value}";
        hueLabel.Text = $"Hue {hueTrackBar.Value}";
        saturationLabel.Text = $"Saturation {saturationTrackBar.Value}";
        brightnessLabel.Text = $"Brightness {brightnessTrackBar.Value}";
        contrastLabel.Text = $"Contrast {contrastTrackBar.Value}";
    }

    private void RebuildIcon()
    {
        if (!_ready)
        {
            return;
        }

        _icon?.Dispose();
        _icon = null;
        clarityLabel.Text = "Clarity: -";
        if (_source != null)
        {
            IconSettings settings = CurrentSettings();
            var key = (settings.RemoveBackground, settings.BackgroundTolerance, settings.EdgeFeather,
                settings.AutoTrim, settings.FlipHorizontal, settings.RotationDegrees);
            if (_prepared == null || key != _preparedKey)
            {
                _prepared?.Dispose();
                _prepared = IconProcessor.Prepare(_source, settings);
                _preparedKey = key;
            }

            _icon = IconProcessor.Compose(_prepared, settings);
            clarityLabel.Text = $"Clarity: {IconProcessor.GetPreparedClarity(_prepared, settings)}";
        }

        using SKBitmap preview = IconProcessor.RenderPreview(_icon);
        using var stream = new MemoryStream(IconProcessor.EncodePng(preview));
        using var decoded = new Bitmap(stream);
        Image? previous = previewPictureBox.Image;
        previewPictureBox.Image = new Bitmap(decoded);
        previous?.Dispose();
    }

    private void ShowProblem(string message)
    {
        MessageBox.Show(this, message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }
}
