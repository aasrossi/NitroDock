namespace NitroDockIconEditor
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            previewPanel = new Panel();
            previewPictureBox = new PictureBox();
            clarityLabel = new Label();
            settingsPanel = new Panel();
            loadImageButton = new Button();
            extractButton = new Button();
            sourceInfoLabel = new Label();
            iconNameLabel = new Label();
            iconNameTextBox = new TextBox();
            settingsTabControl = new NitroDock.UI.DarkTabControl();
            frameTabPage = new TabPage();
            autoTrimCheckBox = new CheckBox();
            zoomLabel = new Label();
            zoomTrackBar = new TrackBar();
            panXLabel = new Label();
            panXTrackBar = new TrackBar();
            panYLabel = new Label();
            panYTrackBar = new TrackBar();
            paddingLabel = new Label();
            paddingTrackBar = new TrackBar();
            shapeLabel = new Label();
            shapeComboBox = new ComboBox();
            cornerRadiusLabel = new Label();
            cornerRadiusNumericUpDown = new NumericUpDown();
            flipHorizontalButton = new Button();
            rotateButton = new Button();
            effectsTabPage = new TabPage();
            removeBackgroundCheckBox = new CheckBox();
            toleranceLabel = new Label();
            toleranceTrackBar = new TrackBar();
            featherLabel = new Label();
            featherNumericUpDown = new NumericUpDown();
            glassCheckBox = new CheckBox();
            dropShadowCheckBox = new CheckBox();
            outerGlowCheckBox = new CheckBox();
            rimLabel = new Label();
            rimComboBox = new ComboBox();
            customRimColorButton = new Button();
            rimThicknessLabel = new Label();
            rimThicknessNumericUpDown = new NumericUpDown();
            hueLabel = new Label();
            hueTrackBar = new TrackBar();
            saturationLabel = new Label();
            saturationTrackBar = new TrackBar();
            brightnessLabel = new Label();
            brightnessTrackBar = new TrackBar();
            contrastLabel = new Label();
            contrastTrackBar = new TrackBar();
            resetEffectsButton = new Button();
            alsoIcoCheckBox = new CheckBox();
            saveFolderLabel = new Label();
            exportButton = new Button();
            statusLabel = new Label();
            openImageFileDialog = new OpenFileDialog();
            openProgramFileDialog = new OpenFileDialog();
            toolTip = new ToolTip(components);
            rimColorDialog = new ColorDialog();
            previewPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)previewPictureBox).BeginInit();
            settingsPanel.SuspendLayout();
            settingsTabControl.SuspendLayout();
            frameTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)zoomTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)panXTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)panYTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)paddingTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cornerRadiusNumericUpDown).BeginInit();
            effectsTabPage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)toleranceTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)featherNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)rimThicknessNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)hueTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)saturationTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)brightnessTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)contrastTrackBar).BeginInit();
            SuspendLayout();
            // 
            // previewPanel
            // 
            previewPanel.Controls.Add(previewPictureBox);
            previewPanel.Controls.Add(clarityLabel);
            previewPanel.Dock = DockStyle.Left;
            previewPanel.Location = new Point(0, 0);
            previewPanel.Name = "previewPanel";
            previewPanel.Size = new Size(340, 690);
            previewPanel.TabIndex = 0;
            // 
            // previewPictureBox
            // 
            previewPictureBox.Location = new Point(20, 16);
            previewPictureBox.Name = "previewPictureBox";
            previewPictureBox.Size = new Size(300, 480);
            previewPictureBox.TabIndex = 0;
            previewPictureBox.TabStop = false;
            // 
            // clarityLabel
            // 
            clarityLabel.Location = new Point(20, 508);
            clarityLabel.Name = "clarityLabel";
            clarityLabel.Size = new Size(300, 20);
            clarityLabel.TabIndex = 1;
            clarityLabel.Text = "Clarity: -";
            // 
            // settingsPanel
            // 
            settingsPanel.AutoScroll = true;
            settingsPanel.Controls.Add(loadImageButton);
            settingsPanel.Controls.Add(extractButton);
            settingsPanel.Controls.Add(sourceInfoLabel);
            settingsPanel.Controls.Add(iconNameLabel);
            settingsPanel.Controls.Add(iconNameTextBox);
            settingsPanel.Controls.Add(settingsTabControl);
            settingsPanel.Controls.Add(alsoIcoCheckBox);
            settingsPanel.Controls.Add(saveFolderLabel);
            settingsPanel.Controls.Add(exportButton);
            settingsPanel.Controls.Add(statusLabel);
            settingsPanel.Dock = DockStyle.Fill;
            settingsPanel.Location = new Point(340, 0);
            settingsPanel.Name = "settingsPanel";
            settingsPanel.Size = new Size(440, 690);
            settingsPanel.TabIndex = 1;
            // 
            // loadImageButton
            // 
            loadImageButton.FlatStyle = FlatStyle.Flat;
            loadImageButton.Location = new Point(12, 16);
            loadImageButton.Name = "loadImageButton";
            loadImageButton.Size = new Size(130, 28);
            loadImageButton.TabIndex = 0;
            loadImageButton.Text = "Load Image...";
            loadImageButton.UseVisualStyleBackColor = false;
            loadImageButton.Click += loadImageButton_Click;
            // 
            // extractButton
            // 
            extractButton.FlatStyle = FlatStyle.Flat;
            extractButton.Location = new Point(152, 16);
            extractButton.Name = "extractButton";
            extractButton.Size = new Size(150, 28);
            extractButton.TabIndex = 1;
            extractButton.Text = "Extract from EXE...";
            extractButton.UseVisualStyleBackColor = false;
            extractButton.Click += extractButton_Click;
            // 
            // sourceInfoLabel
            // 
            sourceInfoLabel.AutoEllipsis = true;
            sourceInfoLabel.Location = new Point(12, 52);
            sourceInfoLabel.Name = "sourceInfoLabel";
            sourceInfoLabel.Size = new Size(410, 17);
            sourceInfoLabel.TabIndex = 2;
            sourceInfoLabel.Text = "No image loaded";
            // 
            // iconNameLabel
            // 
            iconNameLabel.AutoSize = true;
            iconNameLabel.Location = new Point(12, 85);
            iconNameLabel.Name = "iconNameLabel";
            iconNameLabel.Size = new Size(65, 15);
            iconNameLabel.TabIndex = 3;
            iconNameLabel.Text = "Icon Name";
            // 
            // iconNameTextBox
            // 
            iconNameTextBox.BackColor = Color.FromArgb(45, 45, 54);
            iconNameTextBox.ForeColor = Color.FromArgb(230, 230, 235);
            iconNameTextBox.Location = new Point(130, 82);
            iconNameTextBox.MaxLength = 64;
            iconNameTextBox.Name = "iconNameTextBox";
            iconNameTextBox.Size = new Size(280, 23);
            iconNameTextBox.TabIndex = 4;
            // 
            // settingsTabControl
            // 
            settingsTabControl.Controls.Add(frameTabPage);
            settingsTabControl.Controls.Add(effectsTabPage);
            settingsTabControl.ItemSize = new Size(150, 28);
            settingsTabControl.Location = new Point(12, 114);
            settingsTabControl.Name = "settingsTabControl";
            settingsTabControl.SelectedIndex = 0;
            settingsTabControl.Size = new Size(416, 420);
            settingsTabControl.SizeMode = TabSizeMode.Fixed;
            settingsTabControl.TabIndex = 5;
            // 
            // frameTabPage
            // 
            frameTabPage.AutoScroll = true;
            frameTabPage.BackColor = Color.FromArgb(32, 32, 38);
            frameTabPage.Controls.Add(autoTrimCheckBox);
            frameTabPage.Controls.Add(zoomLabel);
            frameTabPage.Controls.Add(zoomTrackBar);
            frameTabPage.Controls.Add(panXLabel);
            frameTabPage.Controls.Add(panXTrackBar);
            frameTabPage.Controls.Add(panYLabel);
            frameTabPage.Controls.Add(panYTrackBar);
            frameTabPage.Controls.Add(paddingLabel);
            frameTabPage.Controls.Add(paddingTrackBar);
            frameTabPage.Controls.Add(shapeLabel);
            frameTabPage.Controls.Add(shapeComboBox);
            frameTabPage.Controls.Add(cornerRadiusLabel);
            frameTabPage.Controls.Add(cornerRadiusNumericUpDown);
            frameTabPage.Controls.Add(flipHorizontalButton);
            frameTabPage.Controls.Add(rotateButton);
            frameTabPage.Location = new Point(4, 32);
            frameTabPage.Name = "frameTabPage";
            frameTabPage.Size = new Size(408, 384);
            frameTabPage.TabIndex = 0;
            frameTabPage.Text = "Frame";
            // 
            // autoTrimCheckBox
            // 
            autoTrimCheckBox.AutoSize = true;
            autoTrimCheckBox.Location = new Point(118, 14);
            autoTrimCheckBox.Name = "autoTrimCheckBox";
            autoTrimCheckBox.Size = new Size(81, 19);
            autoTrimCheckBox.TabIndex = 0;
            autoTrimCheckBox.Text = "Auto-Trim";
            autoTrimCheckBox.UseVisualStyleBackColor = true;
            autoTrimCheckBox.CheckedChanged += autoTrimCheckBox_CheckedChanged;
            // 
            // zoomLabel
            // 
            zoomLabel.AutoSize = true;
            zoomLabel.Location = new Point(10, 48);
            zoomLabel.Name = "zoomLabel";
            zoomLabel.Size = new Size(70, 15);
            zoomLabel.TabIndex = 1;
            zoomLabel.Text = "Zoom 100%";
            // 
            // zoomTrackBar
            // 
            zoomTrackBar.Location = new Point(112, 40);
            zoomTrackBar.Maximum = 300;
            zoomTrackBar.Minimum = 100;
            zoomTrackBar.Name = "zoomTrackBar";
            zoomTrackBar.Size = new Size(286, 45);
            zoomTrackBar.TabIndex = 2;
            zoomTrackBar.TickFrequency = 25;
            zoomTrackBar.Value = 100;
            zoomTrackBar.ValueChanged += zoomTrackBar_ValueChanged;
            // 
            // panXLabel
            // 
            panXLabel.AutoSize = true;
            panXLabel.Location = new Point(10, 94);
            panXLabel.Name = "panXLabel";
            panXLabel.Size = new Size(56, 15);
            panXLabel.TabIndex = 3;
            panXLabel.Text = "Pan X 0%";
            // 
            // panXTrackBar
            // 
            panXTrackBar.Location = new Point(112, 86);
            panXTrackBar.Maximum = 100;
            panXTrackBar.Minimum = -100;
            panXTrackBar.Name = "panXTrackBar";
            panXTrackBar.Size = new Size(286, 45);
            panXTrackBar.TabIndex = 4;
            panXTrackBar.TickFrequency = 25;
            panXTrackBar.ValueChanged += panXTrackBar_ValueChanged;
            // 
            // panYLabel
            // 
            panYLabel.AutoSize = true;
            panYLabel.Location = new Point(10, 140);
            panYLabel.Name = "panYLabel";
            panYLabel.Size = new Size(56, 15);
            panYLabel.TabIndex = 5;
            panYLabel.Text = "Pan Y 0%";
            // 
            // panYTrackBar
            // 
            panYTrackBar.Location = new Point(112, 132);
            panYTrackBar.Maximum = 100;
            panYTrackBar.Minimum = -100;
            panYTrackBar.Name = "panYTrackBar";
            panYTrackBar.Size = new Size(286, 45);
            panYTrackBar.TabIndex = 6;
            panYTrackBar.TickFrequency = 25;
            panYTrackBar.ValueChanged += panYTrackBar_ValueChanged;
            // 
            // paddingLabel
            // 
            paddingLabel.AutoSize = true;
            paddingLabel.Location = new Point(10, 186);
            paddingLabel.Name = "paddingLabel";
            paddingLabel.Size = new Size(70, 15);
            paddingLabel.TabIndex = 7;
            paddingLabel.Text = "Padding 0%";
            // 
            // paddingTrackBar
            // 
            paddingTrackBar.Location = new Point(112, 178);
            paddingTrackBar.Maximum = 30;
            paddingTrackBar.Name = "paddingTrackBar";
            paddingTrackBar.Size = new Size(286, 45);
            paddingTrackBar.TabIndex = 8;
            paddingTrackBar.TickFrequency = 5;
            paddingTrackBar.ValueChanged += paddingTrackBar_ValueChanged;
            // 
            // shapeLabel
            // 
            shapeLabel.AutoSize = true;
            shapeLabel.Location = new Point(10, 236);
            shapeLabel.Name = "shapeLabel";
            shapeLabel.Size = new Size(70, 15);
            shapeLabel.TabIndex = 9;
            shapeLabel.Text = "Shape Mask";
            // 
            // shapeComboBox
            // 
            shapeComboBox.BackColor = Color.FromArgb(45, 45, 54);
            shapeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            shapeComboBox.FlatStyle = FlatStyle.Flat;
            shapeComboBox.ForeColor = Color.FromArgb(230, 230, 235);
            shapeComboBox.Items.AddRange(new object[] { "Original", "Rounded Square", "Circle", "Diagonal Chamfer" });
            shapeComboBox.Location = new Point(118, 232);
            shapeComboBox.Name = "shapeComboBox";
            shapeComboBox.Size = new Size(200, 23);
            shapeComboBox.TabIndex = 10;
            shapeComboBox.SelectedIndexChanged += shapeComboBox_SelectedIndexChanged;
            // 
            // cornerRadiusLabel
            // 
            cornerRadiusLabel.AutoSize = true;
            cornerRadiusLabel.Location = new Point(10, 270);
            cornerRadiusLabel.Name = "cornerRadiusLabel";
            cornerRadiusLabel.Size = new Size(81, 15);
            cornerRadiusLabel.TabIndex = 11;
            cornerRadiusLabel.Text = "Corner Radius";
            // 
            // cornerRadiusNumericUpDown
            // 
            cornerRadiusNumericUpDown.BackColor = Color.FromArgb(45, 45, 54);
            cornerRadiusNumericUpDown.ForeColor = Color.FromArgb(230, 230, 235);
            cornerRadiusNumericUpDown.Location = new Point(118, 268);
            cornerRadiusNumericUpDown.Maximum = new decimal(new int[] { 64, 0, 0, 0 });
            cornerRadiusNumericUpDown.Minimum = new decimal(new int[] { 4, 0, 0, 0 });
            cornerRadiusNumericUpDown.Name = "cornerRadiusNumericUpDown";
            cornerRadiusNumericUpDown.Size = new Size(80, 23);
            cornerRadiusNumericUpDown.TabIndex = 12;
            cornerRadiusNumericUpDown.Value = new decimal(new int[] { 32, 0, 0, 0 });
            cornerRadiusNumericUpDown.ValueChanged += cornerRadiusNumericUpDown_ValueChanged;
            // 
            // flipHorizontalButton
            // 
            flipHorizontalButton.FlatStyle = FlatStyle.Flat;
            flipHorizontalButton.Location = new Point(118, 306);
            flipHorizontalButton.Name = "flipHorizontalButton";
            flipHorizontalButton.Size = new Size(90, 28);
            flipHorizontalButton.TabIndex = 13;
            flipHorizontalButton.Text = "Flip H";
            flipHorizontalButton.UseVisualStyleBackColor = false;
            flipHorizontalButton.Click += flipHorizontalButton_Click;
            // 
            // rotateButton
            // 
            rotateButton.FlatStyle = FlatStyle.Flat;
            rotateButton.Location = new Point(218, 306);
            rotateButton.Name = "rotateButton";
            rotateButton.Size = new Size(100, 28);
            rotateButton.TabIndex = 14;
            rotateButton.Text = "Rotate 90";
            rotateButton.UseVisualStyleBackColor = false;
            rotateButton.Click += rotateButton_Click;
            // 
            // effectsTabPage
            // 
            effectsTabPage.AutoScroll = true;
            effectsTabPage.BackColor = Color.FromArgb(32, 32, 38);
            effectsTabPage.Controls.Add(removeBackgroundCheckBox);
            effectsTabPage.Controls.Add(toleranceLabel);
            effectsTabPage.Controls.Add(toleranceTrackBar);
            effectsTabPage.Controls.Add(featherLabel);
            effectsTabPage.Controls.Add(featherNumericUpDown);
            effectsTabPage.Controls.Add(glassCheckBox);
            effectsTabPage.Controls.Add(dropShadowCheckBox);
            effectsTabPage.Controls.Add(outerGlowCheckBox);
            effectsTabPage.Controls.Add(rimLabel);
            effectsTabPage.Controls.Add(rimComboBox);
            effectsTabPage.Controls.Add(customRimColorButton);
            effectsTabPage.Controls.Add(rimThicknessLabel);
            effectsTabPage.Controls.Add(rimThicknessNumericUpDown);
            effectsTabPage.Controls.Add(hueLabel);
            effectsTabPage.Controls.Add(hueTrackBar);
            effectsTabPage.Controls.Add(saturationLabel);
            effectsTabPage.Controls.Add(saturationTrackBar);
            effectsTabPage.Controls.Add(brightnessLabel);
            effectsTabPage.Controls.Add(brightnessTrackBar);
            effectsTabPage.Controls.Add(contrastLabel);
            effectsTabPage.Controls.Add(contrastTrackBar);
            effectsTabPage.Controls.Add(resetEffectsButton);
            effectsTabPage.Location = new Point(4, 32);
            effectsTabPage.Name = "effectsTabPage";
            effectsTabPage.Size = new Size(408, 384);
            effectsTabPage.TabIndex = 1;
            effectsTabPage.Text = "Effects & Color";
            // 
            // removeBackgroundCheckBox
            // 
            removeBackgroundCheckBox.AutoSize = true;
            removeBackgroundCheckBox.Location = new Point(118, 8);
            removeBackgroundCheckBox.Name = "removeBackgroundCheckBox";
            removeBackgroundCheckBox.Size = new Size(136, 19);
            removeBackgroundCheckBox.TabIndex = 0;
            removeBackgroundCheckBox.Text = "Remove Background";
            removeBackgroundCheckBox.UseVisualStyleBackColor = true;
            removeBackgroundCheckBox.CheckedChanged += removeBackgroundCheckBox_CheckedChanged;
            // 
            // toleranceLabel
            // 
            toleranceLabel.AutoSize = true;
            toleranceLabel.Location = new Point(10, 34);
            toleranceLabel.Name = "toleranceLabel";
            toleranceLabel.Size = new Size(73, 15);
            toleranceLabel.TabIndex = 1;
            toleranceLabel.Text = "Tolerance 28";
            // 
            // toleranceTrackBar
            // 
            toleranceTrackBar.AutoSize = false;
            toleranceTrackBar.Enabled = false;
            toleranceTrackBar.Location = new Point(112, 30);
            toleranceTrackBar.Maximum = 100;
            toleranceTrackBar.Name = "toleranceTrackBar";
            toleranceTrackBar.Size = new Size(286, 28);
            toleranceTrackBar.TabIndex = 2;
            toleranceTrackBar.TickStyle = TickStyle.None;
            toleranceTrackBar.Value = 28;
            toleranceTrackBar.ValueChanged += toleranceTrackBar_ValueChanged;
            // 
            // featherLabel
            // 
            featherLabel.AutoSize = true;
            featherLabel.Location = new Point(10, 64);
            featherLabel.Name = "featherLabel";
            featherLabel.Size = new Size(75, 15);
            featherLabel.TabIndex = 3;
            featherLabel.Text = "Edge Feather";
            // 
            // featherNumericUpDown
            // 
            featherNumericUpDown.BackColor = Color.FromArgb(45, 45, 54);
            featherNumericUpDown.Enabled = false;
            featherNumericUpDown.ForeColor = Color.FromArgb(230, 230, 235);
            featherNumericUpDown.Location = new Point(118, 62);
            featherNumericUpDown.Maximum = new decimal(new int[] { 5, 0, 0, 0 });
            featherNumericUpDown.Name = "featherNumericUpDown";
            featherNumericUpDown.Size = new Size(80, 23);
            featherNumericUpDown.TabIndex = 4;
            featherNumericUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            featherNumericUpDown.ValueChanged += featherNumericUpDown_ValueChanged;
            // 
            // glassCheckBox
            // 
            glassCheckBox.AutoSize = true;
            glassCheckBox.Location = new Point(10, 96);
            glassCheckBox.Name = "glassCheckBox";
            glassCheckBox.Size = new Size(109, 19);
            glassCheckBox.TabIndex = 5;
            glassCheckBox.Text = "Glass Reflection";
            glassCheckBox.UseVisualStyleBackColor = true;
            glassCheckBox.CheckedChanged += glassCheckBox_CheckedChanged;
            // 
            // dropShadowCheckBox
            // 
            dropShadowCheckBox.AutoSize = true;
            dropShadowCheckBox.Location = new Point(150, 96);
            dropShadowCheckBox.Name = "dropShadowCheckBox";
            dropShadowCheckBox.Size = new Size(97, 19);
            dropShadowCheckBox.TabIndex = 6;
            dropShadowCheckBox.Text = "Drop Shadow";
            dropShadowCheckBox.UseVisualStyleBackColor = true;
            dropShadowCheckBox.CheckedChanged += dropShadowCheckBox_CheckedChanged;
            // 
            // outerGlowCheckBox
            // 
            outerGlowCheckBox.AutoSize = true;
            outerGlowCheckBox.Location = new Point(276, 96);
            outerGlowCheckBox.Name = "outerGlowCheckBox";
            outerGlowCheckBox.Size = new Size(86, 19);
            outerGlowCheckBox.TabIndex = 7;
            outerGlowCheckBox.Text = "Outer Glow";
            outerGlowCheckBox.UseVisualStyleBackColor = true;
            outerGlowCheckBox.CheckedChanged += outerGlowCheckBox_CheckedChanged;
            // 
            // rimLabel
            // 
            rimLabel.AutoSize = true;
            rimLabel.Location = new Point(10, 130);
            rimLabel.Name = "rimLabel";
            rimLabel.Size = new Size(28, 15);
            rimLabel.TabIndex = 8;
            rimLabel.Text = "Rim";
            // 
            // rimComboBox
            // 
            rimComboBox.BackColor = Color.FromArgb(45, 45, 54);
            rimComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            rimComboBox.FlatStyle = FlatStyle.Flat;
            rimComboBox.ForeColor = Color.FromArgb(230, 230, 235);
            rimComboBox.Items.AddRange(new object[] { "None", "Cyan", "Silver", "Gold", "Black", "Custom" });
            rimComboBox.Location = new Point(118, 127);
            rimComboBox.Name = "rimComboBox";
            rimComboBox.Size = new Size(140, 23);
            rimComboBox.TabIndex = 9;
            rimComboBox.SelectedIndexChanged += rimComboBox_SelectedIndexChanged;
            // 
            // customRimColorButton
            // 
            customRimColorButton.Enabled = false;
            customRimColorButton.FlatStyle = FlatStyle.Flat;
            customRimColorButton.Location = new Point(268, 125);
            customRimColorButton.Name = "customRimColorButton";
            customRimColorButton.Size = new Size(128, 27);
            customRimColorButton.TabIndex = 10;
            customRimColorButton.Text = "Custom Color...";
            customRimColorButton.UseVisualStyleBackColor = false;
            customRimColorButton.Click += customRimColorButton_Click;
            // 
            // rimThicknessLabel
            // 
            rimThicknessLabel.AutoSize = true;
            rimThicknessLabel.Location = new Point(10, 162);
            rimThicknessLabel.Name = "rimThicknessLabel";
            rimThicknessLabel.Size = new Size(83, 15);
            rimThicknessLabel.TabIndex = 11;
            rimThicknessLabel.Text = "Rim Thickness";
            // 
            // rimThicknessNumericUpDown
            // 
            rimThicknessNumericUpDown.BackColor = Color.FromArgb(45, 45, 54);
            rimThicknessNumericUpDown.Enabled = false;
            rimThicknessNumericUpDown.ForeColor = Color.FromArgb(230, 230, 235);
            rimThicknessNumericUpDown.Location = new Point(118, 160);
            rimThicknessNumericUpDown.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            rimThicknessNumericUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            rimThicknessNumericUpDown.Name = "rimThicknessNumericUpDown";
            rimThicknessNumericUpDown.Size = new Size(80, 23);
            rimThicknessNumericUpDown.TabIndex = 12;
            rimThicknessNumericUpDown.Value = new decimal(new int[] { 4, 0, 0, 0 });
            rimThicknessNumericUpDown.ValueChanged += rimThicknessNumericUpDown_ValueChanged;
            // 
            // hueLabel
            // 
            hueLabel.AutoSize = true;
            hueLabel.Location = new Point(10, 194);
            hueLabel.Name = "hueLabel";
            hueLabel.Size = new Size(38, 15);
            hueLabel.TabIndex = 13;
            hueLabel.Text = "Hue 0";
            // 
            // hueTrackBar
            // 
            hueTrackBar.AutoSize = false;
            hueTrackBar.Location = new Point(112, 190);
            hueTrackBar.Maximum = 180;
            hueTrackBar.Minimum = -180;
            hueTrackBar.Name = "hueTrackBar";
            hueTrackBar.Size = new Size(286, 28);
            hueTrackBar.TabIndex = 14;
            hueTrackBar.TickStyle = TickStyle.None;
            hueTrackBar.ValueChanged += hueTrackBar_ValueChanged;
            // 
            // saturationLabel
            // 
            saturationLabel.AutoSize = true;
            saturationLabel.Location = new Point(10, 226);
            saturationLabel.Name = "saturationLabel";
            saturationLabel.Size = new Size(70, 15);
            saturationLabel.TabIndex = 15;
            saturationLabel.Text = "Saturation 0";
            // 
            // saturationTrackBar
            // 
            saturationTrackBar.AutoSize = false;
            saturationTrackBar.Location = new Point(112, 222);
            saturationTrackBar.Maximum = 100;
            saturationTrackBar.Minimum = -100;
            saturationTrackBar.Name = "saturationTrackBar";
            saturationTrackBar.Size = new Size(286, 28);
            saturationTrackBar.TabIndex = 16;
            saturationTrackBar.TickStyle = TickStyle.None;
            saturationTrackBar.ValueChanged += saturationTrackBar_ValueChanged;
            // 
            // brightnessLabel
            // 
            brightnessLabel.AutoSize = true;
            brightnessLabel.Location = new Point(10, 258);
            brightnessLabel.Name = "brightnessLabel";
            brightnessLabel.Size = new Size(71, 15);
            brightnessLabel.TabIndex = 17;
            brightnessLabel.Text = "Brightness 0";
            // 
            // brightnessTrackBar
            // 
            brightnessTrackBar.AutoSize = false;
            brightnessTrackBar.Location = new Point(112, 254);
            brightnessTrackBar.Maximum = 100;
            brightnessTrackBar.Minimum = -100;
            brightnessTrackBar.Name = "brightnessTrackBar";
            brightnessTrackBar.Size = new Size(286, 28);
            brightnessTrackBar.TabIndex = 18;
            brightnessTrackBar.TickStyle = TickStyle.None;
            brightnessTrackBar.ValueChanged += brightnessTrackBar_ValueChanged;
            // 
            // contrastLabel
            // 
            contrastLabel.AutoSize = true;
            contrastLabel.Location = new Point(10, 290);
            contrastLabel.Name = "contrastLabel";
            contrastLabel.Size = new Size(61, 15);
            contrastLabel.TabIndex = 19;
            contrastLabel.Text = "Contrast 0";
            // 
            // contrastTrackBar
            // 
            contrastTrackBar.AutoSize = false;
            contrastTrackBar.Location = new Point(112, 286);
            contrastTrackBar.Maximum = 100;
            contrastTrackBar.Minimum = -100;
            contrastTrackBar.Name = "contrastTrackBar";
            contrastTrackBar.Size = new Size(286, 28);
            contrastTrackBar.TabIndex = 20;
            contrastTrackBar.TickStyle = TickStyle.None;
            contrastTrackBar.ValueChanged += contrastTrackBar_ValueChanged;
            // 
            // resetEffectsButton
            // 
            resetEffectsButton.FlatStyle = FlatStyle.Flat;
            resetEffectsButton.Location = new Point(118, 326);
            resetEffectsButton.Name = "resetEffectsButton";
            resetEffectsButton.Size = new Size(140, 28);
            resetEffectsButton.TabIndex = 21;
            resetEffectsButton.Text = "Reset Effects";
            resetEffectsButton.UseVisualStyleBackColor = false;
            resetEffectsButton.Click += resetEffectsButton_Click;
            // 
            // alsoIcoCheckBox
            // 
            alsoIcoCheckBox.AutoSize = true;
            alsoIcoCheckBox.Location = new Point(130, 544);
            alsoIcoCheckBox.Name = "alsoIcoCheckBox";
            alsoIcoCheckBox.Size = new Size(107, 19);
            alsoIcoCheckBox.TabIndex = 6;
            alsoIcoCheckBox.Text = "Also export .ico";
            alsoIcoCheckBox.UseVisualStyleBackColor = true;
            // 
            // saveFolderLabel
            // 
            saveFolderLabel.AutoEllipsis = true;
            saveFolderLabel.Location = new Point(12, 572);
            saveFolderLabel.Name = "saveFolderLabel";
            saveFolderLabel.Size = new Size(410, 34);
            saveFolderLabel.TabIndex = 7;
            saveFolderLabel.Text = "Saves to:";
            // 
            // exportButton
            // 
            exportButton.FlatStyle = FlatStyle.Flat;
            exportButton.Location = new Point(130, 610);
            exportButton.Name = "exportButton";
            exportButton.Size = new Size(220, 32);
            exportButton.TabIndex = 8;
            exportButton.Text = "Export to NitroDock Icons";
            exportButton.UseVisualStyleBackColor = false;
            exportButton.Click += exportButton_Click;
            // 
            // statusLabel
            // 
            statusLabel.AutoEllipsis = true;
            statusLabel.Location = new Point(12, 648);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(410, 28);
            statusLabel.TabIndex = 9;
            // 
            // openImageFileDialog
            // 
            openImageFileDialog.Filter = "Images (*.png;*.jpg;*.jpeg;*.bmp;*.webp;*.ico)|*.png;*.jpg;*.jpeg;*.bmp;*.webp;*.ico";
            openImageFileDialog.Title = "Load Image";
            // 
            // openProgramFileDialog
            // 
            openProgramFileDialog.Filter = "Programs (*.exe;*.dll)|*.exe;*.dll";
            openProgramFileDialog.Title = "Extract Icon from Program";
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 38);
            ClientSize = new Size(780, 690);
            Controls.Add(settingsPanel);
            Controls.Add(previewPanel);
            ForeColor = Color.FromArgb(230, 230, 235);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimumSize = new Size(760, 600);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NitroDock Icon Editor";
            FormClosed += MainForm_FormClosed;
            Load += MainForm_Load;
            previewPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)previewPictureBox).EndInit();
            settingsPanel.ResumeLayout(false);
            settingsPanel.PerformLayout();
            settingsTabControl.ResumeLayout(false);
            frameTabPage.ResumeLayout(false);
            frameTabPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)zoomTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)panXTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)panYTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)paddingTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)cornerRadiusNumericUpDown).EndInit();
            effectsTabPage.ResumeLayout(false);
            effectsTabPage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)toleranceTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)featherNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)rimThicknessNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)hueTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)saturationTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)brightnessTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)contrastTrackBar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel previewPanel;
        private PictureBox previewPictureBox;
        private Label clarityLabel;
        private Panel settingsPanel;
        private Button loadImageButton;
        private Button extractButton;
        private Label sourceInfoLabel;
        private Label iconNameLabel;
        private TextBox iconNameTextBox;
        private CheckBox autoTrimCheckBox;
        private Label zoomLabel;
        private TrackBar zoomTrackBar;
        private Label panXLabel;
        private TrackBar panXTrackBar;
        private Label panYLabel;
        private TrackBar panYTrackBar;
        private Label paddingLabel;
        private TrackBar paddingTrackBar;
        private Label shapeLabel;
        private ComboBox shapeComboBox;
        private Label cornerRadiusLabel;
        private NumericUpDown cornerRadiusNumericUpDown;
        private CheckBox alsoIcoCheckBox;
        private Label saveFolderLabel;
        private Button exportButton;
        private Label statusLabel;
        private OpenFileDialog openImageFileDialog;
        private OpenFileDialog openProgramFileDialog;
        private ToolTip toolTip;
        private NitroDock.UI.DarkTabControl settingsTabControl;
        private TabPage frameTabPage;
        private TabPage effectsTabPage;
        private Button flipHorizontalButton;
        private Button rotateButton;
        private CheckBox removeBackgroundCheckBox;
        private Label toleranceLabel;
        private TrackBar toleranceTrackBar;
        private Label featherLabel;
        private NumericUpDown featherNumericUpDown;
        private CheckBox glassCheckBox;
        private CheckBox dropShadowCheckBox;
        private CheckBox outerGlowCheckBox;
        private Label rimLabel;
        private ComboBox rimComboBox;
        private Button customRimColorButton;
        private Label rimThicknessLabel;
        private NumericUpDown rimThicknessNumericUpDown;
        private Label hueLabel;
        private TrackBar hueTrackBar;
        private Label saturationLabel;
        private TrackBar saturationTrackBar;
        private Label brightnessLabel;
        private TrackBar brightnessTrackBar;
        private Label contrastLabel;
        private TrackBar contrastTrackBar;
        private Button resetEffectsButton;
        private ColorDialog rimColorDialog;
    }
}
