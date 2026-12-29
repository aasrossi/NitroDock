namespace NitroDockSkinEditor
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            settingsPanel = new Panel();
            loadImageButton = new Button();
            sourceInfoLabel = new Label();
            skinNameLabel = new Label();
            skinNameTextBox = new TextBox();
            modeLabel = new Label();
            modeComboBox = new ComboBox();
            tileSizeLabel = new Label();
            tileSizeComboBox = new ComboBox();
            autoSeamlessCheckBox = new CheckBox();
            blendLabel = new Label();
            blendNumericUpDown = new NumericUpDown();
            brightnessLabel = new Label();
            brightnessTrackBar = new TrackBar();
            contrastLabel = new Label();
            contrastTrackBar = new TrackBar();
            marginsLabel = new Label();
            leftLabel = new Label();
            leftNumericUpDown = new NumericUpDown();
            topLabel = new Label();
            topNumericUpDown = new NumericUpDown();
            rightLabel = new Label();
            rightNumericUpDown = new NumericUpDown();
            bottomLabel = new Label();
            bottomNumericUpDown = new NumericUpDown();
            previewLabel = new Label();
            orientationLabel = new Label();
            orientationComboBox = new ComboBox();
            cornersLabel = new Label();
            cornersComboBox = new ComboBox();
            lengthLabel = new Label();
            lengthComboBox = new ComboBox();
            opacityLabel = new Label();
            opacityTrackBar = new TrackBar();
            skinsFolderLabel = new Label();
            skinsFolderTextBox = new TextBox();
            browseSkinsFolderButton = new Button();
            exportButton = new Button();
            statusLabel = new Label();
            previewPictureBox = new PictureBox();
            fullImagePanel = new Panel();
            zoomLabel = new Label();
            zoomTrackBar = new TrackBar();
            panXLabel = new Label();
            panXTrackBar = new TrackBar();
            panYLabel = new Label();
            panYTrackBar = new TrackBar();
            clarityLabel = new Label();
            openImageFileDialog = new OpenFileDialog();
            skinsFolderBrowserDialog = new FolderBrowserDialog();
            settingsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)blendNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)brightnessTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)contrastTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)leftNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)topNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)rightNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bottomNumericUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)opacityTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)previewPictureBox).BeginInit();
            fullImagePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)zoomTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)panXTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)panYTrackBar).BeginInit();
            SuspendLayout();
            // 
            // settingsPanel
            // 
            settingsPanel.AutoScroll = true;
            settingsPanel.Controls.Add(loadImageButton);
            settingsPanel.Controls.Add(sourceInfoLabel);
            settingsPanel.Controls.Add(skinNameLabel);
            settingsPanel.Controls.Add(skinNameTextBox);
            settingsPanel.Controls.Add(modeLabel);
            settingsPanel.Controls.Add(modeComboBox);
            settingsPanel.Controls.Add(tileSizeLabel);
            settingsPanel.Controls.Add(tileSizeComboBox);
            settingsPanel.Controls.Add(autoSeamlessCheckBox);
            settingsPanel.Controls.Add(blendLabel);
            settingsPanel.Controls.Add(blendNumericUpDown);
            settingsPanel.Controls.Add(brightnessLabel);
            settingsPanel.Controls.Add(brightnessTrackBar);
            settingsPanel.Controls.Add(contrastLabel);
            settingsPanel.Controls.Add(contrastTrackBar);
            settingsPanel.Controls.Add(marginsLabel);
            settingsPanel.Controls.Add(leftLabel);
            settingsPanel.Controls.Add(leftNumericUpDown);
            settingsPanel.Controls.Add(topLabel);
            settingsPanel.Controls.Add(topNumericUpDown);
            settingsPanel.Controls.Add(rightLabel);
            settingsPanel.Controls.Add(rightNumericUpDown);
            settingsPanel.Controls.Add(bottomLabel);
            settingsPanel.Controls.Add(bottomNumericUpDown);
            settingsPanel.Controls.Add(previewLabel);
            settingsPanel.Controls.Add(orientationLabel);
            settingsPanel.Controls.Add(orientationComboBox);
            settingsPanel.Controls.Add(cornersLabel);
            settingsPanel.Controls.Add(cornersComboBox);
            settingsPanel.Controls.Add(lengthLabel);
            settingsPanel.Controls.Add(lengthComboBox);
            settingsPanel.Controls.Add(opacityLabel);
            settingsPanel.Controls.Add(opacityTrackBar);
            settingsPanel.Controls.Add(skinsFolderLabel);
            settingsPanel.Controls.Add(skinsFolderTextBox);
            settingsPanel.Controls.Add(browseSkinsFolderButton);
            settingsPanel.Controls.Add(exportButton);
            settingsPanel.Controls.Add(statusLabel);
            settingsPanel.Dock = DockStyle.Left;
            settingsPanel.Location = new Point(0, 0);
            settingsPanel.Name = "settingsPanel";
            settingsPanel.Size = new Size(380, 690);
            settingsPanel.TabIndex = 0;
            // 
            // loadImageButton
            // 
            loadImageButton.FlatStyle = FlatStyle.Flat;
            loadImageButton.Location = new Point(12, 12);
            loadImageButton.Name = "loadImageButton";
            loadImageButton.Size = new Size(110, 28);
            loadImageButton.TabIndex = 0;
            loadImageButton.Text = "Load Image...";
            loadImageButton.UseVisualStyleBackColor = false;
            loadImageButton.Click += loadImageButton_Click;
            // 
            // sourceInfoLabel
            // 
            sourceInfoLabel.Location = new Point(130, 18);
            sourceInfoLabel.Name = "sourceInfoLabel";
            sourceInfoLabel.Size = new Size(220, 17);
            sourceInfoLabel.TabIndex = 1;
            sourceInfoLabel.Text = "No image loaded";
            // 
            // skinNameLabel
            // 
            skinNameLabel.AutoSize = true;
            skinNameLabel.Location = new Point(12, 55);
            skinNameLabel.Name = "skinNameLabel";
            skinNameLabel.Size = new Size(64, 15);
            skinNameLabel.TabIndex = 2;
            skinNameLabel.Text = "Skin Name";
            // 
            // skinNameTextBox
            // 
            skinNameTextBox.BackColor = Color.FromArgb(45, 45, 54);
            skinNameTextBox.ForeColor = Color.FromArgb(230, 230, 235);
            skinNameTextBox.Location = new Point(130, 52);
            skinNameTextBox.MaxLength = 64;
            skinNameTextBox.Name = "skinNameTextBox";
            skinNameTextBox.Size = new Size(220, 23);
            skinNameTextBox.TabIndex = 3;
            // 
            // modeLabel
            // 
            modeLabel.AutoSize = true;
            modeLabel.Location = new Point(12, 85);
            modeLabel.Name = "modeLabel";
            modeLabel.Size = new Size(38, 15);
            modeLabel.TabIndex = 4;
            modeLabel.Text = "Mode";
            // 
            // modeComboBox
            // 
            modeComboBox.BackColor = Color.FromArgb(45, 45, 54);
            modeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            modeComboBox.FlatStyle = FlatStyle.Flat;
            modeComboBox.ForeColor = Color.FromArgb(230, 230, 235);
            modeComboBox.FormattingEnabled = true;
            modeComboBox.Items.AddRange(new object[] { "Seamless Tile", "9-Slice Bar", "Full Image" });
            modeComboBox.Location = new Point(130, 82);
            modeComboBox.Name = "modeComboBox";
            modeComboBox.Size = new Size(220, 23);
            modeComboBox.TabIndex = 5;
            modeComboBox.SelectedIndexChanged += modeComboBox_SelectedIndexChanged;
            // 
            // tileSizeLabel
            // 
            tileSizeLabel.AutoSize = true;
            tileSizeLabel.Location = new Point(12, 115);
            tileSizeLabel.Name = "tileSizeLabel";
            tileSizeLabel.Size = new Size(49, 15);
            tileSizeLabel.TabIndex = 6;
            tileSizeLabel.Text = "Tile Size";
            // 
            // tileSizeComboBox
            // 
            tileSizeComboBox.BackColor = Color.FromArgb(45, 45, 54);
            tileSizeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            tileSizeComboBox.FlatStyle = FlatStyle.Flat;
            tileSizeComboBox.ForeColor = Color.FromArgb(230, 230, 235);
            tileSizeComboBox.FormattingEnabled = true;
            tileSizeComboBox.Items.AddRange(new object[] { "128", "256", "512" });
            tileSizeComboBox.Location = new Point(130, 112);
            tileSizeComboBox.Name = "tileSizeComboBox";
            tileSizeComboBox.Size = new Size(220, 23);
            tileSizeComboBox.TabIndex = 7;
            tileSizeComboBox.SelectedIndexChanged += tileSizeComboBox_SelectedIndexChanged;
            // 
            // autoSeamlessCheckBox
            // 
            autoSeamlessCheckBox.AutoSize = true;
            autoSeamlessCheckBox.Checked = true;
            autoSeamlessCheckBox.CheckState = CheckState.Checked;
            autoSeamlessCheckBox.Location = new Point(130, 143);
            autoSeamlessCheckBox.Name = "autoSeamlessCheckBox";
            autoSeamlessCheckBox.Size = new Size(105, 19);
            autoSeamlessCheckBox.TabIndex = 8;
            autoSeamlessCheckBox.Text = "Auto-Seamless";
            autoSeamlessCheckBox.CheckedChanged += autoSeamlessCheckBox_CheckedChanged;
            // 
            // blendLabel
            // 
            blendLabel.AutoSize = true;
            blendLabel.Location = new Point(12, 172);
            blendLabel.Name = "blendLabel";
            blendLabel.Size = new Size(50, 15);
            blendLabel.TabIndex = 9;
            blendLabel.Text = "Blend %";
            // 
            // blendNumericUpDown
            // 
            blendNumericUpDown.BackColor = Color.FromArgb(45, 45, 54);
            blendNumericUpDown.ForeColor = Color.FromArgb(230, 230, 235);
            blendNumericUpDown.Location = new Point(130, 170);
            blendNumericUpDown.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            blendNumericUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            blendNumericUpDown.Name = "blendNumericUpDown";
            blendNumericUpDown.Size = new Size(80, 23);
            blendNumericUpDown.TabIndex = 10;
            blendNumericUpDown.Value = new decimal(new int[] { 25, 0, 0, 0 });
            blendNumericUpDown.ValueChanged += blendNumericUpDown_ValueChanged;
            // 
            // brightnessLabel
            // 
            brightnessLabel.AutoSize = true;
            brightnessLabel.Location = new Point(12, 204);
            brightnessLabel.Name = "brightnessLabel";
            brightnessLabel.Size = new Size(62, 15);
            brightnessLabel.TabIndex = 11;
            brightnessLabel.Text = "Brightness";
            // 
            // brightnessTrackBar
            // 
            brightnessTrackBar.Location = new Point(122, 200);
            brightnessTrackBar.Maximum = 50;
            brightnessTrackBar.Minimum = -50;
            brightnessTrackBar.Name = "brightnessTrackBar";
            brightnessTrackBar.Size = new Size(236, 45);
            brightnessTrackBar.TabIndex = 12;
            brightnessTrackBar.TickFrequency = 25;
            brightnessTrackBar.ValueChanged += brightnessTrackBar_ValueChanged;
            // 
            // contrastLabel
            // 
            contrastLabel.AutoSize = true;
            contrastLabel.Location = new Point(12, 252);
            contrastLabel.Name = "contrastLabel";
            contrastLabel.Size = new Size(52, 15);
            contrastLabel.TabIndex = 13;
            contrastLabel.Text = "Contrast";
            // 
            // contrastTrackBar
            // 
            contrastTrackBar.Location = new Point(122, 248);
            contrastTrackBar.Maximum = 150;
            contrastTrackBar.Minimum = 50;
            contrastTrackBar.Name = "contrastTrackBar";
            contrastTrackBar.Size = new Size(236, 45);
            contrastTrackBar.TabIndex = 14;
            contrastTrackBar.TickFrequency = 25;
            contrastTrackBar.Value = 100;
            contrastTrackBar.ValueChanged += contrastTrackBar_ValueChanged;
            // 
            // marginsLabel
            // 
            marginsLabel.AutoSize = true;
            marginsLabel.Location = new Point(12, 298);
            marginsLabel.Name = "marginsLabel";
            marginsLabel.Size = new Size(111, 15);
            marginsLabel.TabIndex = 15;
            marginsLabel.Text = "9-Slice margins (px)";
            // 
            // leftLabel
            // 
            leftLabel.AutoSize = true;
            leftLabel.Location = new Point(12, 322);
            leftLabel.Name = "leftLabel";
            leftLabel.Size = new Size(27, 15);
            leftLabel.TabIndex = 16;
            leftLabel.Text = "Left";
            // 
            // leftNumericUpDown
            // 
            leftNumericUpDown.BackColor = Color.FromArgb(45, 45, 54);
            leftNumericUpDown.ForeColor = Color.FromArgb(230, 230, 235);
            leftNumericUpDown.Location = new Point(68, 320);
            leftNumericUpDown.Maximum = new decimal(new int[] { 4095, 0, 0, 0 });
            leftNumericUpDown.Name = "leftNumericUpDown";
            leftNumericUpDown.Size = new Size(80, 23);
            leftNumericUpDown.TabIndex = 17;
            leftNumericUpDown.Value = new decimal(new int[] { 8, 0, 0, 0 });
            leftNumericUpDown.ValueChanged += leftNumericUpDown_ValueChanged;
            // 
            // topLabel
            // 
            topLabel.AutoSize = true;
            topLabel.Location = new Point(182, 322);
            topLabel.Name = "topLabel";
            topLabel.Size = new Size(27, 15);
            topLabel.TabIndex = 18;
            topLabel.Text = "Top";
            // 
            // topNumericUpDown
            // 
            topNumericUpDown.BackColor = Color.FromArgb(45, 45, 54);
            topNumericUpDown.ForeColor = Color.FromArgb(230, 230, 235);
            topNumericUpDown.Location = new Point(242, 320);
            topNumericUpDown.Maximum = new decimal(new int[] { 4095, 0, 0, 0 });
            topNumericUpDown.Name = "topNumericUpDown";
            topNumericUpDown.Size = new Size(80, 23);
            topNumericUpDown.TabIndex = 19;
            topNumericUpDown.Value = new decimal(new int[] { 8, 0, 0, 0 });
            topNumericUpDown.ValueChanged += topNumericUpDown_ValueChanged;
            // 
            // rightLabel
            // 
            rightLabel.AutoSize = true;
            rightLabel.Location = new Point(12, 352);
            rightLabel.Name = "rightLabel";
            rightLabel.Size = new Size(35, 15);
            rightLabel.TabIndex = 20;
            rightLabel.Text = "Right";
            // 
            // rightNumericUpDown
            // 
            rightNumericUpDown.BackColor = Color.FromArgb(45, 45, 54);
            rightNumericUpDown.ForeColor = Color.FromArgb(230, 230, 235);
            rightNumericUpDown.Location = new Point(68, 350);
            rightNumericUpDown.Maximum = new decimal(new int[] { 4095, 0, 0, 0 });
            rightNumericUpDown.Name = "rightNumericUpDown";
            rightNumericUpDown.Size = new Size(80, 23);
            rightNumericUpDown.TabIndex = 21;
            rightNumericUpDown.Value = new decimal(new int[] { 8, 0, 0, 0 });
            rightNumericUpDown.ValueChanged += rightNumericUpDown_ValueChanged;
            // 
            // bottomLabel
            // 
            bottomLabel.AutoSize = true;
            bottomLabel.Location = new Point(182, 352);
            bottomLabel.Name = "bottomLabel";
            bottomLabel.Size = new Size(47, 15);
            bottomLabel.TabIndex = 22;
            bottomLabel.Text = "Bottom";
            // 
            // bottomNumericUpDown
            // 
            bottomNumericUpDown.BackColor = Color.FromArgb(45, 45, 54);
            bottomNumericUpDown.ForeColor = Color.FromArgb(230, 230, 235);
            bottomNumericUpDown.Location = new Point(242, 350);
            bottomNumericUpDown.Maximum = new decimal(new int[] { 4095, 0, 0, 0 });
            bottomNumericUpDown.Name = "bottomNumericUpDown";
            bottomNumericUpDown.Size = new Size(80, 23);
            bottomNumericUpDown.TabIndex = 23;
            bottomNumericUpDown.Value = new decimal(new int[] { 8, 0, 0, 0 });
            bottomNumericUpDown.ValueChanged += bottomNumericUpDown_ValueChanged;
            // 
            // previewLabel
            // 
            previewLabel.AutoSize = true;
            previewLabel.Location = new Point(12, 388);
            previewLabel.Name = "previewLabel";
            previewLabel.Size = new Size(91, 15);
            previewLabel.TabIndex = 24;
            previewLabel.Text = "Preview options";
            // 
            // orientationLabel
            // 
            orientationLabel.AutoSize = true;
            orientationLabel.Location = new Point(12, 413);
            orientationLabel.Name = "orientationLabel";
            orientationLabel.Size = new Size(67, 15);
            orientationLabel.TabIndex = 25;
            orientationLabel.Text = "Orientation";
            // 
            // orientationComboBox
            // 
            orientationComboBox.BackColor = Color.FromArgb(45, 45, 54);
            orientationComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            orientationComboBox.FlatStyle = FlatStyle.Flat;
            orientationComboBox.ForeColor = Color.FromArgb(230, 230, 235);
            orientationComboBox.FormattingEnabled = true;
            orientationComboBox.Items.AddRange(new object[] { "Vertical", "Horizontal" });
            orientationComboBox.Location = new Point(130, 410);
            orientationComboBox.Name = "orientationComboBox";
            orientationComboBox.Size = new Size(220, 23);
            orientationComboBox.TabIndex = 26;
            orientationComboBox.SelectedIndexChanged += orientationComboBox_SelectedIndexChanged;
            // 
            // cornersLabel
            // 
            cornersLabel.AutoSize = true;
            cornersLabel.Location = new Point(12, 443);
            cornersLabel.Name = "cornersLabel";
            cornersLabel.Size = new Size(48, 15);
            cornersLabel.TabIndex = 27;
            cornersLabel.Text = "Corners";
            // 
            // cornersComboBox
            // 
            cornersComboBox.BackColor = Color.FromArgb(45, 45, 54);
            cornersComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            cornersComboBox.FlatStyle = FlatStyle.Flat;
            cornersComboBox.ForeColor = Color.FromArgb(230, 230, 235);
            cornersComboBox.FormattingEnabled = true;
            cornersComboBox.Items.AddRange(new object[] { "Rounded", "Square", "Diagonal" });
            cornersComboBox.Location = new Point(130, 440);
            cornersComboBox.Name = "cornersComboBox";
            cornersComboBox.Size = new Size(220, 23);
            cornersComboBox.TabIndex = 28;
            cornersComboBox.SelectedIndexChanged += cornersComboBox_SelectedIndexChanged;
            // 
            // lengthLabel
            // 
            lengthLabel.AutoSize = true;
            lengthLabel.Location = new Point(12, 473);
            lengthLabel.Name = "lengthLabel";
            lengthLabel.Size = new Size(44, 15);
            lengthLabel.TabIndex = 29;
            lengthLabel.Text = "Length";
            // 
            // lengthComboBox
            // 
            lengthComboBox.BackColor = Color.FromArgb(45, 45, 54);
            lengthComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            lengthComboBox.FlatStyle = FlatStyle.Flat;
            lengthComboBox.ForeColor = Color.FromArgb(230, 230, 235);
            lengthComboBox.FormattingEnabled = true;
            lengthComboBox.Items.AddRange(new object[] { "Short (5 icons)", "Tall (10 icons)" });
            lengthComboBox.Location = new Point(130, 470);
            lengthComboBox.Name = "lengthComboBox";
            lengthComboBox.Size = new Size(220, 23);
            lengthComboBox.TabIndex = 30;
            lengthComboBox.SelectedIndexChanged += lengthComboBox_SelectedIndexChanged;
            // 
            // opacityLabel
            // 
            opacityLabel.AutoSize = true;
            opacityLabel.Location = new Point(12, 504);
            opacityLabel.Name = "opacityLabel";
            opacityLabel.Size = new Size(48, 15);
            opacityLabel.TabIndex = 31;
            opacityLabel.Text = "Opacity";
            // 
            // opacityTrackBar
            // 
            opacityTrackBar.Location = new Point(122, 500);
            opacityTrackBar.Maximum = 100;
            opacityTrackBar.Name = "opacityTrackBar";
            opacityTrackBar.Size = new Size(236, 45);
            opacityTrackBar.TabIndex = 32;
            opacityTrackBar.TickFrequency = 10;
            opacityTrackBar.Value = 88;
            opacityTrackBar.ValueChanged += opacityTrackBar_ValueChanged;
            // 
            // skinsFolderLabel
            // 
            skinsFolderLabel.AutoSize = true;
            skinsFolderLabel.Location = new Point(12, 548);
            skinsFolderLabel.Name = "skinsFolderLabel";
            skinsFolderLabel.Size = new Size(125, 15);
            skinsFolderLabel.TabIndex = 33;
            skinsFolderLabel.Text = "NitroDock Skins folder";
            // 
            // skinsFolderTextBox
            // 
            skinsFolderTextBox.BackColor = Color.FromArgb(45, 45, 54);
            skinsFolderTextBox.ForeColor = Color.FromArgb(230, 230, 235);
            skinsFolderTextBox.Location = new Point(12, 568);
            skinsFolderTextBox.Name = "skinsFolderTextBox";
            skinsFolderTextBox.Size = new Size(260, 23);
            skinsFolderTextBox.TabIndex = 34;
            // 
            // browseSkinsFolderButton
            // 
            browseSkinsFolderButton.FlatStyle = FlatStyle.Flat;
            browseSkinsFolderButton.Location = new Point(278, 566);
            browseSkinsFolderButton.Name = "browseSkinsFolderButton";
            browseSkinsFolderButton.Size = new Size(72, 27);
            browseSkinsFolderButton.TabIndex = 35;
            browseSkinsFolderButton.Text = "Browse...";
            browseSkinsFolderButton.UseVisualStyleBackColor = false;
            browseSkinsFolderButton.Click += browseSkinsFolderButton_Click;
            // 
            // exportButton
            // 
            exportButton.BackColor = Color.FromArgb(0, 110, 200);
            exportButton.FlatStyle = FlatStyle.Flat;
            exportButton.ForeColor = Color.White;
            exportButton.Location = new Point(12, 602);
            exportButton.Name = "exportButton";
            exportButton.Size = new Size(338, 32);
            exportButton.TabIndex = 36;
            exportButton.Text = "Export to NitroDock Skins";
            exportButton.UseVisualStyleBackColor = false;
            exportButton.Click += exportButton_Click;
            // 
            // statusLabel
            // 
            statusLabel.Location = new Point(12, 640);
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(338, 46);
            statusLabel.TabIndex = 37;
            // 
            // previewPictureBox
            // 
            previewPictureBox.BackColor = Color.FromArgb(22, 22, 27);
            previewPictureBox.Dock = DockStyle.Fill;
            previewPictureBox.Location = new Point(380, 0);
            previewPictureBox.Name = "previewPictureBox";
            previewPictureBox.Size = new Size(600, 500);
            previewPictureBox.SizeMode = PictureBoxSizeMode.CenterImage;
            previewPictureBox.TabIndex = 1;
            previewPictureBox.TabStop = false;
            previewPictureBox.SizeChanged += previewPictureBox_SizeChanged;
            // 
            // fullImagePanel
            // 
            fullImagePanel.Controls.Add(zoomLabel);
            fullImagePanel.Controls.Add(zoomTrackBar);
            fullImagePanel.Controls.Add(panXLabel);
            fullImagePanel.Controls.Add(panXTrackBar);
            fullImagePanel.Controls.Add(panYLabel);
            fullImagePanel.Controls.Add(panYTrackBar);
            fullImagePanel.Controls.Add(clarityLabel);
            fullImagePanel.Dock = DockStyle.Bottom;
            fullImagePanel.Location = new Point(380, 500);
            fullImagePanel.Name = "fullImagePanel";
            fullImagePanel.Size = new Size(600, 190);
            fullImagePanel.TabIndex = 2;
            // 
            // zoomLabel
            // 
            zoomLabel.AutoSize = true;
            zoomLabel.Location = new Point(12, 16);
            zoomLabel.Name = "zoomLabel";
            zoomLabel.Size = new Size(113, 15);
            zoomLabel.TabIndex = 0;
            zoomLabel.Text = "Zoom (100 to 300%)";
            // 
            // zoomTrackBar
            // 
            zoomTrackBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            zoomTrackBar.Location = new Point(150, 10);
            zoomTrackBar.Maximum = 300;
            zoomTrackBar.Minimum = 100;
            zoomTrackBar.Name = "zoomTrackBar";
            zoomTrackBar.Size = new Size(430, 45);
            zoomTrackBar.TabIndex = 1;
            zoomTrackBar.TickFrequency = 25;
            zoomTrackBar.Value = 100;
            zoomTrackBar.ValueChanged += zoomTrackBar_ValueChanged;
            // 
            // panXLabel
            // 
            panXLabel.AutoSize = true;
            panXLabel.Location = new Point(12, 61);
            panXLabel.Name = "panXLabel";
            panXLabel.Size = new Size(116, 15);
            panXLabel.TabIndex = 2;
            panXLabel.Text = "Pan X (-100 to 100%)";
            // 
            // panXTrackBar
            // 
            panXTrackBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panXTrackBar.Location = new Point(150, 55);
            panXTrackBar.Maximum = 100;
            panXTrackBar.Minimum = -100;
            panXTrackBar.Name = "panXTrackBar";
            panXTrackBar.Size = new Size(430, 45);
            panXTrackBar.TabIndex = 3;
            panXTrackBar.TickFrequency = 25;
            panXTrackBar.ValueChanged += panXTrackBar_ValueChanged;
            // 
            // panYLabel
            // 
            panYLabel.AutoSize = true;
            panYLabel.Location = new Point(12, 106);
            panYLabel.Name = "panYLabel";
            panYLabel.Size = new Size(116, 15);
            panYLabel.TabIndex = 4;
            panYLabel.Text = "Pan Y (-100 to 100%)";
            // 
            // panYTrackBar
            // 
            panYTrackBar.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panYTrackBar.Location = new Point(150, 100);
            panYTrackBar.Maximum = 100;
            panYTrackBar.Minimum = -100;
            panYTrackBar.Name = "panYTrackBar";
            panYTrackBar.Size = new Size(430, 45);
            panYTrackBar.TabIndex = 5;
            panYTrackBar.TickFrequency = 25;
            panYTrackBar.ValueChanged += panYTrackBar_ValueChanged;
            // 
            // clarityLabel
            // 
            clarityLabel.Location = new Point(12, 154);
            clarityLabel.Name = "clarityLabel";
            clarityLabel.Size = new Size(568, 20);
            clarityLabel.TabIndex = 6;
            clarityLabel.Text = "Clarity:";
            // 
            // openImageFileDialog
            // 
            openImageFileDialog.Filter = "Images (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp";
            openImageFileDialog.Title = "Load Image";
            // 
            // skinsFolderBrowserDialog
            // 
            skinsFolderBrowserDialog.Description = "Choose NitroDock's Skins folder";
            skinsFolderBrowserDialog.UseDescriptionForTitle = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(32, 32, 38);
            ClientSize = new Size(980, 690);
            Controls.Add(previewPictureBox);
            Controls.Add(fullImagePanel);
            Controls.Add(settingsPanel);
            ForeColor = Color.FromArgb(230, 230, 235);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimumSize = new Size(700, 480);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NitroDock Skin Editor";
            FormClosed += MainForm_FormClosed;
            Load += MainForm_Load;
            settingsPanel.ResumeLayout(false);
            settingsPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)blendNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)brightnessTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)contrastTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)leftNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)topNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)rightNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)bottomNumericUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)opacityTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)previewPictureBox).EndInit();
            fullImagePanel.ResumeLayout(false);
            fullImagePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)zoomTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)panXTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)panYTrackBar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel settingsPanel;
        private Button loadImageButton;
        private Label sourceInfoLabel;
        private Label skinNameLabel;
        private TextBox skinNameTextBox;
        private Label modeLabel;
        private ComboBox modeComboBox;
        private Label tileSizeLabel;
        private ComboBox tileSizeComboBox;
        private CheckBox autoSeamlessCheckBox;
        private Label blendLabel;
        private NumericUpDown blendNumericUpDown;
        private Label brightnessLabel;
        private TrackBar brightnessTrackBar;
        private Label contrastLabel;
        private TrackBar contrastTrackBar;
        private Label marginsLabel;
        private Label leftLabel;
        private NumericUpDown leftNumericUpDown;
        private Label topLabel;
        private NumericUpDown topNumericUpDown;
        private Label rightLabel;
        private NumericUpDown rightNumericUpDown;
        private Label bottomLabel;
        private NumericUpDown bottomNumericUpDown;
        private Label previewLabel;
        private Label orientationLabel;
        private ComboBox orientationComboBox;
        private Label cornersLabel;
        private ComboBox cornersComboBox;
        private Label lengthLabel;
        private ComboBox lengthComboBox;
        private Label opacityLabel;
        private TrackBar opacityTrackBar;
        private Label skinsFolderLabel;
        private TextBox skinsFolderTextBox;
        private Button browseSkinsFolderButton;
        private Button exportButton;
        private Label statusLabel;
        private PictureBox previewPictureBox;
        private Panel fullImagePanel;
        private Label zoomLabel;
        private TrackBar zoomTrackBar;
        private Label panXLabel;
        private TrackBar panXTrackBar;
        private Label panYLabel;
        private TrackBar panYTrackBar;
        private Label clarityLabel;
        private OpenFileDialog openImageFileDialog;
        private FolderBrowserDialog skinsFolderBrowserDialog;
    }
}
