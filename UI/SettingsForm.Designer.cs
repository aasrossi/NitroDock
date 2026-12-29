namespace NitroDock.UI;

partial class SettingsForm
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
        settingsTabControl = new NitroDock.UI.DarkTabControl();
        positionTabPage = new System.Windows.Forms.TabPage();
        dockNameLabel = new System.Windows.Forms.Label();
        dockNameTextBox = new System.Windows.Forms.TextBox();
        isDefaultCheckBox = new System.Windows.Forms.CheckBox();
        edgeLabel = new System.Windows.Forms.Label();
        edgeComboBox = new System.Windows.Forms.ComboBox();
        monitorLabel = new System.Windows.Forms.Label();
        monitorComboBox = new System.Windows.Forms.ComboBox();
        edgeOffsetLabel = new System.Windows.Forms.Label();
        edgeOffsetTrackBar = new System.Windows.Forms.TrackBar();
        edgeOffsetValueLabel = new System.Windows.Forms.Label();
        centerOffsetLabel = new System.Windows.Forms.Label();
        centerOffsetTrackBar = new System.Windows.Forms.TrackBar();
        centerOffsetValueLabel = new System.Windows.Forms.Label();
        resetCenterOffsetButton = new System.Windows.Forms.Button();
        iconSizeLabel = new System.Windows.Forms.Label();
        iconSizeTrackBar = new System.Windows.Forms.TrackBar();
        iconSizeValueLabel = new System.Windows.Forms.Label();
        containerSizeLabel = new System.Windows.Forms.Label();
        containerSizeTrackBar = new System.Windows.Forms.TrackBar();
        containerSizeValueLabel = new System.Windows.Forms.Label();
        iconSpacingLabel = new System.Windows.Forms.Label();
        iconSpacingTrackBar = new System.Windows.Forms.TrackBar();
        iconSpacingValueLabel = new System.Windows.Forms.Label();
        cornerRadiusLabel = new System.Windows.Forms.Label();
        cornerRadiusTrackBar = new System.Windows.Forms.TrackBar();
        cornerRadiusValueLabel = new System.Windows.Forms.Label();
        styleTabPage = new System.Windows.Forms.TabPage();
        skinLabel = new System.Windows.Forms.Label();
        skinComboBox = new System.Windows.Forms.ComboBox();
        skinInfoLabel = new System.Windows.Forms.Label();
        skinFitModeLabel = new System.Windows.Forms.Label();
        skinFitModeComboBox = new System.Windows.Forms.ComboBox();
        importAsLabel = new System.Windows.Forms.Label();
        importAsTextBox = new System.Windows.Forms.TextBox();
        importSkinButton = new System.Windows.Forms.Button();
        cornerStyleLabel = new System.Windows.Forms.Label();
        cornerStyleComboBox = new System.Windows.Forms.ComboBox();
        backgroundOpacityLabel = new System.Windows.Forms.Label();
        backgroundOpacityTrackBar = new System.Windows.Forms.TrackBar();
        backgroundOpacityValueLabel = new System.Windows.Forms.Label();
        iconOpacityLabel = new System.Windows.Forms.Label();
        iconOpacityTrackBar = new System.Windows.Forms.TrackBar();
        iconOpacityValueLabel = new System.Windows.Forms.Label();
        hoverGlowCheckBox = new System.Windows.Forms.CheckBox();
        hoverGlowColorButton = new System.Windows.Forms.Button();
        hoverZoomCheckBox = new System.Windows.Forms.CheckBox();
        slotDividersCheckBox = new System.Windows.Forms.CheckBox();
        slotContainersCheckBox = new System.Windows.Forms.CheckBox();
        behaviorTabPage = new System.Windows.Forms.TabPage();
        autoHideCheckBox = new System.Windows.Forms.CheckBox();
        autoHideDelayLabel = new System.Windows.Forms.Label();
        autoHideDelayNumericUpDown = new System.Windows.Forms.NumericUpDown();
        layeringLabel = new System.Windows.Forms.Label();
        layeringComboBox = new System.Windows.Forms.ComboBox();
        popupOnMouseoverCheckBox = new System.Windows.Forms.CheckBox();
        minimizeWindowsCheckBox = new System.Windows.Forms.CheckBox();
        runningIndicatorsCheckBox = new System.Windows.Forms.CheckBox();
        lockItemsCheckBox = new System.Windows.Forms.CheckBox();
        showConfigButtonCheckBox = new System.Windows.Forms.CheckBox();
        portableModeCheckBox = new System.Windows.Forms.CheckBox();
        portableModeNoteLabel = new System.Windows.Forms.Label();
        startWithWindowsCheckBox = new System.Windows.Forms.CheckBox();
        saveButton = new System.Windows.Forms.Button();
        cancelButton = new System.Windows.Forms.Button();
        importSkinFileDialog = new System.Windows.Forms.OpenFileDialog();
        hoverGlowColorDialog = new System.Windows.Forms.ColorDialog();
        settingsTabControl.SuspendLayout();
        positionTabPage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)edgeOffsetTrackBar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)centerOffsetTrackBar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)iconSizeTrackBar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)containerSizeTrackBar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)iconSpacingTrackBar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)cornerRadiusTrackBar).BeginInit();
        styleTabPage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)backgroundOpacityTrackBar).BeginInit();
        ((System.ComponentModel.ISupportInitialize)iconOpacityTrackBar).BeginInit();
        behaviorTabPage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)autoHideDelayNumericUpDown).BeginInit();
        SuspendLayout();
        // 
        // settingsTabControl
        // 
        settingsTabControl.Controls.Add(positionTabPage);
        settingsTabControl.Controls.Add(styleTabPage);
        settingsTabControl.Controls.Add(behaviorTabPage);
        settingsTabControl.ItemSize = new System.Drawing.Size(150, 28);
        settingsTabControl.Location = new System.Drawing.Point(10, 10);
        settingsTabControl.Name = "settingsTabControl";
        settingsTabControl.SelectedIndex = 0;
        settingsTabControl.Size = new System.Drawing.Size(460, 400);
        settingsTabControl.SizeMode = System.Windows.Forms.TabSizeMode.Fixed;
        settingsTabControl.TabIndex = 0;
        // 
        // positionTabPage
        // 
        positionTabPage.BackColor = System.Drawing.Color.FromArgb(32, 36, 44);
        positionTabPage.Controls.Add(dockNameLabel);
        positionTabPage.Controls.Add(dockNameTextBox);
        positionTabPage.Controls.Add(isDefaultCheckBox);
        positionTabPage.Controls.Add(edgeLabel);
        positionTabPage.Controls.Add(edgeComboBox);
        positionTabPage.Controls.Add(monitorLabel);
        positionTabPage.Controls.Add(monitorComboBox);
        positionTabPage.Controls.Add(edgeOffsetLabel);
        positionTabPage.Controls.Add(edgeOffsetTrackBar);
        positionTabPage.Controls.Add(edgeOffsetValueLabel);
        positionTabPage.Controls.Add(centerOffsetLabel);
        positionTabPage.Controls.Add(centerOffsetTrackBar);
        positionTabPage.Controls.Add(centerOffsetValueLabel);
        positionTabPage.Controls.Add(resetCenterOffsetButton);
        positionTabPage.Controls.Add(iconSizeLabel);
        positionTabPage.Controls.Add(iconSizeTrackBar);
        positionTabPage.Controls.Add(iconSizeValueLabel);
        positionTabPage.Controls.Add(containerSizeLabel);
        positionTabPage.Controls.Add(containerSizeTrackBar);
        positionTabPage.Controls.Add(containerSizeValueLabel);
        positionTabPage.Controls.Add(iconSpacingLabel);
        positionTabPage.Controls.Add(iconSpacingTrackBar);
        positionTabPage.Controls.Add(iconSpacingValueLabel);
        positionTabPage.Controls.Add(cornerRadiusLabel);
        positionTabPage.Controls.Add(cornerRadiusTrackBar);
        positionTabPage.Controls.Add(cornerRadiusValueLabel);
        positionTabPage.Location = new System.Drawing.Point(4, 32);
        positionTabPage.Name = "positionTabPage";
        positionTabPage.Size = new System.Drawing.Size(452, 364);
        positionTabPage.TabIndex = 0;
        positionTabPage.Text = "Position && Layout";
        // 
        // dockNameLabel
        // 
        dockNameLabel.AutoSize = true;
        dockNameLabel.Location = new System.Drawing.Point(12, 17);
        dockNameLabel.Name = "dockNameLabel";
        dockNameLabel.TabIndex = 0;
        dockNameLabel.Text = "Dock Name";
        // 
        // dockNameTextBox
        // 
        dockNameTextBox.BackColor = System.Drawing.Color.FromArgb(46, 52, 64);
        dockNameTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        dockNameTextBox.ForeColor = System.Drawing.Color.FromArgb(232, 236, 240);
        dockNameTextBox.Location = new System.Drawing.Point(150, 14);
        dockNameTextBox.MaxLength = 40;
        dockNameTextBox.Name = "dockNameTextBox";
        dockNameTextBox.Size = new System.Drawing.Size(290, 23);
        dockNameTextBox.TabIndex = 1;
        dockNameTextBox.TextChanged += dockNameTextBox_TextChanged;
        // 
        // isDefaultCheckBox
        // 
        isDefaultCheckBox.AutoSize = true;
        isDefaultCheckBox.Location = new System.Drawing.Point(150, 46);
        isDefaultCheckBox.Name = "isDefaultCheckBox";
        isDefaultCheckBox.TabIndex = 2;
        isDefaultCheckBox.Text = "IsDefault (this is the default dock)";
        isDefaultCheckBox.Click += isDefaultCheckBox_Click;
        // 
        // edgeLabel
        // 
        edgeLabel.AutoSize = true;
        edgeLabel.Location = new System.Drawing.Point(12, 79);
        edgeLabel.Name = "edgeLabel";
        edgeLabel.TabIndex = 3;
        edgeLabel.Text = "Edge";
        // 
        // edgeComboBox
        // 
        edgeComboBox.BackColor = System.Drawing.Color.FromArgb(46, 52, 64);
        edgeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        edgeComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        edgeComboBox.ForeColor = System.Drawing.Color.FromArgb(232, 236, 240);
        edgeComboBox.Items.AddRange(new object[] { "Left", "Right", "Top", "Bottom" });
        edgeComboBox.Location = new System.Drawing.Point(150, 76);
        edgeComboBox.Name = "edgeComboBox";
        edgeComboBox.Size = new System.Drawing.Size(290, 23);
        edgeComboBox.TabIndex = 4;
        edgeComboBox.SelectionChangeCommitted += edgeComboBox_SelectionChangeCommitted;
        // 
        // monitorLabel
        // 
        monitorLabel.AutoSize = true;
        monitorLabel.Location = new System.Drawing.Point(12, 111);
        monitorLabel.Name = "monitorLabel";
        monitorLabel.TabIndex = 5;
        monitorLabel.Text = "Monitor";
        // 
        // monitorComboBox
        // 
        monitorComboBox.BackColor = System.Drawing.Color.FromArgb(46, 52, 64);
        monitorComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        monitorComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        monitorComboBox.ForeColor = System.Drawing.Color.FromArgb(232, 236, 240);
        monitorComboBox.Location = new System.Drawing.Point(150, 108);
        monitorComboBox.Name = "monitorComboBox";
        monitorComboBox.Size = new System.Drawing.Size(290, 23);
        monitorComboBox.TabIndex = 6;
        monitorComboBox.SelectionChangeCommitted += monitorComboBox_SelectionChangeCommitted;
        // 
        // edgeOffsetLabel
        // 
        edgeOffsetLabel.AutoSize = true;
        edgeOffsetLabel.Location = new System.Drawing.Point(12, 147);
        edgeOffsetLabel.Name = "edgeOffsetLabel";
        edgeOffsetLabel.TabIndex = 7;
        edgeOffsetLabel.Text = "Edge Offset (px)";
        // 
        // edgeOffsetTrackBar
        // 
        edgeOffsetTrackBar.AutoSize = false;
        edgeOffsetTrackBar.Location = new System.Drawing.Point(144, 142);
        edgeOffsetTrackBar.Maximum = 35;
        edgeOffsetTrackBar.Minimum = 1;
        edgeOffsetTrackBar.Name = "edgeOffsetTrackBar";
        edgeOffsetTrackBar.Size = new System.Drawing.Size(244, 30);
        edgeOffsetTrackBar.TabIndex = 8;
        edgeOffsetTrackBar.TickStyle = System.Windows.Forms.TickStyle.None;
        edgeOffsetTrackBar.Value = 1;
        edgeOffsetTrackBar.Scroll += edgeOffsetTrackBar_Scroll;
        // 
        // edgeOffsetValueLabel
        // 
        edgeOffsetValueLabel.Location = new System.Drawing.Point(392, 147);
        edgeOffsetValueLabel.Name = "edgeOffsetValueLabel";
        edgeOffsetValueLabel.Size = new System.Drawing.Size(48, 19);
        edgeOffsetValueLabel.TabIndex = 9;
        // 
        // centerOffsetLabel
        // 
        centerOffsetLabel.AutoSize = true;
        centerOffsetLabel.Location = new System.Drawing.Point(12, 181);
        centerOffsetLabel.Name = "centerOffsetLabel";
        centerOffsetLabel.TabIndex = 10;
        centerOffsetLabel.Text = "Center Offset (px)";
        // 
        // centerOffsetTrackBar
        // 
        centerOffsetTrackBar.AutoSize = false;
        centerOffsetTrackBar.Location = new System.Drawing.Point(144, 176);
        centerOffsetTrackBar.Maximum = 400;
        centerOffsetTrackBar.Minimum = -400;
        centerOffsetTrackBar.Name = "centerOffsetTrackBar";
        centerOffsetTrackBar.Size = new System.Drawing.Size(180, 30);
        centerOffsetTrackBar.TabIndex = 11;
        centerOffsetTrackBar.TickStyle = System.Windows.Forms.TickStyle.None;
        centerOffsetTrackBar.Scroll += centerOffsetTrackBar_Scroll;
        // 
        // centerOffsetValueLabel
        // 
        centerOffsetValueLabel.Location = new System.Drawing.Point(328, 181);
        centerOffsetValueLabel.Name = "centerOffsetValueLabel";
        centerOffsetValueLabel.Size = new System.Drawing.Size(40, 19);
        centerOffsetValueLabel.TabIndex = 12;
        // 
        // resetCenterOffsetButton
        // 
        resetCenterOffsetButton.BackColor = System.Drawing.Color.FromArgb(56, 64, 80);
        resetCenterOffsetButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        resetCenterOffsetButton.Location = new System.Drawing.Point(372, 176);
        resetCenterOffsetButton.Name = "resetCenterOffsetButton";
        resetCenterOffsetButton.Size = new System.Drawing.Size(68, 27);
        resetCenterOffsetButton.TabIndex = 13;
        resetCenterOffsetButton.Text = "Reset 0";
        resetCenterOffsetButton.UseVisualStyleBackColor = false;
        resetCenterOffsetButton.Click += resetCenterOffsetButton_Click;
        // 
        // iconSizeLabel
        // 
        iconSizeLabel.AutoSize = true;
        iconSizeLabel.Location = new System.Drawing.Point(12, 215);
        iconSizeLabel.Name = "iconSizeLabel";
        iconSizeLabel.TabIndex = 14;
        iconSizeLabel.Text = "Icon Size";
        // 
        // iconSizeTrackBar
        // 
        iconSizeTrackBar.AutoSize = false;
        iconSizeTrackBar.Location = new System.Drawing.Point(144, 210);
        iconSizeTrackBar.Maximum = 72;
        iconSizeTrackBar.Minimum = 32;
        iconSizeTrackBar.Name = "iconSizeTrackBar";
        iconSizeTrackBar.Size = new System.Drawing.Size(244, 30);
        iconSizeTrackBar.TabIndex = 15;
        iconSizeTrackBar.TickStyle = System.Windows.Forms.TickStyle.None;
        iconSizeTrackBar.Value = 48;
        iconSizeTrackBar.Scroll += iconSizeTrackBar_Scroll;
        // 
        // iconSizeValueLabel
        // 
        iconSizeValueLabel.Location = new System.Drawing.Point(392, 215);
        iconSizeValueLabel.Name = "iconSizeValueLabel";
        iconSizeValueLabel.Size = new System.Drawing.Size(48, 19);
        iconSizeValueLabel.TabIndex = 16;
        // 
        // containerSizeLabel
        // 
        containerSizeLabel.AutoSize = true;
        containerSizeLabel.Location = new System.Drawing.Point(12, 249);
        containerSizeLabel.Name = "containerSizeLabel";
        containerSizeLabel.TabIndex = 17;
        containerSizeLabel.Text = "Container Size";
        // 
        // containerSizeTrackBar
        // 
        containerSizeTrackBar.AutoSize = false;
        containerSizeTrackBar.Location = new System.Drawing.Point(144, 244);
        containerSizeTrackBar.Maximum = 96;
        containerSizeTrackBar.Minimum = 48;
        containerSizeTrackBar.Name = "containerSizeTrackBar";
        containerSizeTrackBar.Size = new System.Drawing.Size(244, 30);
        containerSizeTrackBar.TabIndex = 18;
        containerSizeTrackBar.TickStyle = System.Windows.Forms.TickStyle.None;
        containerSizeTrackBar.Value = 64;
        containerSizeTrackBar.Scroll += containerSizeTrackBar_Scroll;
        // 
        // containerSizeValueLabel
        // 
        containerSizeValueLabel.Location = new System.Drawing.Point(392, 249);
        containerSizeValueLabel.Name = "containerSizeValueLabel";
        containerSizeValueLabel.Size = new System.Drawing.Size(48, 19);
        containerSizeValueLabel.TabIndex = 19;
        // 
        // iconSpacingLabel
        // 
        iconSpacingLabel.AutoSize = true;
        iconSpacingLabel.Location = new System.Drawing.Point(12, 283);
        iconSpacingLabel.Name = "iconSpacingLabel";
        iconSpacingLabel.TabIndex = 20;
        iconSpacingLabel.Text = "Icon Spacing";
        // 
        // iconSpacingTrackBar
        // 
        iconSpacingTrackBar.AutoSize = false;
        iconSpacingTrackBar.Location = new System.Drawing.Point(144, 278);
        iconSpacingTrackBar.Maximum = 24;
        iconSpacingTrackBar.Minimum = 4;
        iconSpacingTrackBar.Name = "iconSpacingTrackBar";
        iconSpacingTrackBar.Size = new System.Drawing.Size(244, 30);
        iconSpacingTrackBar.TabIndex = 21;
        iconSpacingTrackBar.TickStyle = System.Windows.Forms.TickStyle.None;
        iconSpacingTrackBar.Value = 12;
        iconSpacingTrackBar.Scroll += iconSpacingTrackBar_Scroll;
        // 
        // iconSpacingValueLabel
        // 
        iconSpacingValueLabel.Location = new System.Drawing.Point(392, 283);
        iconSpacingValueLabel.Name = "iconSpacingValueLabel";
        iconSpacingValueLabel.Size = new System.Drawing.Size(48, 19);
        iconSpacingValueLabel.TabIndex = 22;
        // 
        // cornerRadiusLabel
        // 
        cornerRadiusLabel.AutoSize = true;
        cornerRadiusLabel.Location = new System.Drawing.Point(12, 317);
        cornerRadiusLabel.Name = "cornerRadiusLabel";
        cornerRadiusLabel.TabIndex = 23;
        cornerRadiusLabel.Text = "Corner Radius";
        // 
        // cornerRadiusTrackBar
        // 
        cornerRadiusTrackBar.AutoSize = false;
        cornerRadiusTrackBar.Location = new System.Drawing.Point(144, 312);
        cornerRadiusTrackBar.Maximum = 36;
        cornerRadiusTrackBar.Minimum = 8;
        cornerRadiusTrackBar.Name = "cornerRadiusTrackBar";
        cornerRadiusTrackBar.Size = new System.Drawing.Size(244, 30);
        cornerRadiusTrackBar.TabIndex = 24;
        cornerRadiusTrackBar.TickStyle = System.Windows.Forms.TickStyle.None;
        cornerRadiusTrackBar.Value = 24;
        cornerRadiusTrackBar.Scroll += cornerRadiusTrackBar_Scroll;
        // 
        // cornerRadiusValueLabel
        // 
        cornerRadiusValueLabel.Location = new System.Drawing.Point(392, 317);
        cornerRadiusValueLabel.Name = "cornerRadiusValueLabel";
        cornerRadiusValueLabel.Size = new System.Drawing.Size(48, 19);
        cornerRadiusValueLabel.TabIndex = 25;
        // 
        // styleTabPage
        // 
        styleTabPage.BackColor = System.Drawing.Color.FromArgb(32, 36, 44);
        styleTabPage.Controls.Add(skinLabel);
        styleTabPage.Controls.Add(skinComboBox);
        styleTabPage.Controls.Add(skinInfoLabel);
        styleTabPage.Controls.Add(skinFitModeLabel);
        styleTabPage.Controls.Add(skinFitModeComboBox);
        styleTabPage.Controls.Add(importAsLabel);
        styleTabPage.Controls.Add(importAsTextBox);
        styleTabPage.Controls.Add(importSkinButton);
        styleTabPage.Controls.Add(cornerStyleLabel);
        styleTabPage.Controls.Add(cornerStyleComboBox);
        styleTabPage.Controls.Add(backgroundOpacityLabel);
        styleTabPage.Controls.Add(backgroundOpacityTrackBar);
        styleTabPage.Controls.Add(backgroundOpacityValueLabel);
        styleTabPage.Controls.Add(iconOpacityLabel);
        styleTabPage.Controls.Add(iconOpacityTrackBar);
        styleTabPage.Controls.Add(iconOpacityValueLabel);
        styleTabPage.Controls.Add(hoverGlowCheckBox);
        styleTabPage.Controls.Add(hoverGlowColorButton);
        styleTabPage.Controls.Add(hoverZoomCheckBox);
        styleTabPage.Controls.Add(slotDividersCheckBox);
        styleTabPage.Controls.Add(slotContainersCheckBox);
        styleTabPage.Location = new System.Drawing.Point(4, 32);
        styleTabPage.Name = "styleTabPage";
        styleTabPage.Size = new System.Drawing.Size(452, 364);
        styleTabPage.TabIndex = 1;
        styleTabPage.Text = "Style && Skins";
        // 
        // skinLabel
        // 
        skinLabel.AutoSize = true;
        skinLabel.Location = new System.Drawing.Point(12, 17);
        skinLabel.Name = "skinLabel";
        skinLabel.TabIndex = 0;
        skinLabel.Text = "Skin";
        // 
        // skinComboBox
        // 
        skinComboBox.BackColor = System.Drawing.Color.FromArgb(46, 52, 64);
        skinComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        skinComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        skinComboBox.ForeColor = System.Drawing.Color.FromArgb(232, 236, 240);
        skinComboBox.Location = new System.Drawing.Point(150, 14);
        skinComboBox.Name = "skinComboBox";
        skinComboBox.Size = new System.Drawing.Size(290, 23);
        skinComboBox.TabIndex = 1;
        skinComboBox.SelectionChangeCommitted += skinComboBox_SelectionChangeCommitted;
        // 
        // skinInfoLabel
        // 
        skinInfoLabel.ForeColor = System.Drawing.Color.FromArgb(150, 210, 230);
        skinInfoLabel.Location = new System.Drawing.Point(150, 42);
        skinInfoLabel.Name = "skinInfoLabel";
        skinInfoLabel.Size = new System.Drawing.Size(296, 19);
        skinInfoLabel.TabIndex = 2;
        // 
        // skinFitModeLabel
        // 
        skinFitModeLabel.AutoSize = true;
        skinFitModeLabel.Location = new System.Drawing.Point(12, 71);
        skinFitModeLabel.Name = "skinFitModeLabel";
        skinFitModeLabel.TabIndex = 3;
        skinFitModeLabel.Text = "Skin Fit Mode";
        // 
        // skinFitModeComboBox
        // 
        skinFitModeComboBox.BackColor = System.Drawing.Color.FromArgb(46, 52, 64);
        skinFitModeComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        skinFitModeComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        skinFitModeComboBox.ForeColor = System.Drawing.Color.FromArgb(232, 236, 240);
        skinFitModeComboBox.Items.AddRange(new object[] { "Tile", "Stretch", "Center", "Zoom" });
        skinFitModeComboBox.Location = new System.Drawing.Point(150, 68);
        skinFitModeComboBox.Name = "skinFitModeComboBox";
        skinFitModeComboBox.Size = new System.Drawing.Size(290, 23);
        skinFitModeComboBox.TabIndex = 4;
        skinFitModeComboBox.SelectionChangeCommitted += skinFitModeComboBox_SelectionChangeCommitted;
        // 
        // importAsLabel
        // 
        importAsLabel.AutoSize = true;
        importAsLabel.Location = new System.Drawing.Point(12, 103);
        importAsLabel.Name = "importAsLabel";
        importAsLabel.TabIndex = 5;
        importAsLabel.Text = "Import as (optional)";
        // 
        // importAsTextBox
        // 
        importAsTextBox.BackColor = System.Drawing.Color.FromArgb(46, 52, 64);
        importAsTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        importAsTextBox.ForeColor = System.Drawing.Color.FromArgb(232, 236, 240);
        importAsTextBox.Location = new System.Drawing.Point(150, 100);
        importAsTextBox.MaxLength = 64;
        importAsTextBox.Name = "importAsTextBox";
        importAsTextBox.Size = new System.Drawing.Size(130, 23);
        importAsTextBox.TabIndex = 6;
        // 
        // importSkinButton
        // 
        importSkinButton.BackColor = System.Drawing.Color.FromArgb(56, 64, 80);
        importSkinButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        importSkinButton.Location = new System.Drawing.Point(286, 98);
        importSkinButton.Name = "importSkinButton";
        importSkinButton.Size = new System.Drawing.Size(154, 28);
        importSkinButton.TabIndex = 7;
        importSkinButton.Text = "Import Skin Image...";
        importSkinButton.UseVisualStyleBackColor = false;
        importSkinButton.Click += importSkinButton_Click;
        // 
        // cornerStyleLabel
        // 
        cornerStyleLabel.AutoSize = true;
        cornerStyleLabel.Location = new System.Drawing.Point(12, 137);
        cornerStyleLabel.Name = "cornerStyleLabel";
        cornerStyleLabel.TabIndex = 8;
        cornerStyleLabel.Text = "Corner Style";
        // 
        // cornerStyleComboBox
        // 
        cornerStyleComboBox.BackColor = System.Drawing.Color.FromArgb(46, 52, 64);
        cornerStyleComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        cornerStyleComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        cornerStyleComboBox.ForeColor = System.Drawing.Color.FromArgb(232, 236, 240);
        cornerStyleComboBox.Items.AddRange(new object[] { "Rounded", "Square", "Diagonal" });
        cornerStyleComboBox.Location = new System.Drawing.Point(150, 134);
        cornerStyleComboBox.Name = "cornerStyleComboBox";
        cornerStyleComboBox.Size = new System.Drawing.Size(290, 23);
        cornerStyleComboBox.TabIndex = 9;
        cornerStyleComboBox.SelectionChangeCommitted += cornerStyleComboBox_SelectionChangeCommitted;
        // 
        // backgroundOpacityLabel
        // 
        backgroundOpacityLabel.AutoSize = true;
        backgroundOpacityLabel.Location = new System.Drawing.Point(12, 171);
        backgroundOpacityLabel.Name = "backgroundOpacityLabel";
        backgroundOpacityLabel.TabIndex = 10;
        backgroundOpacityLabel.Text = "Background Opacity %";
        // 
        // backgroundOpacityTrackBar
        // 
        backgroundOpacityTrackBar.AutoSize = false;
        backgroundOpacityTrackBar.Location = new System.Drawing.Point(144, 166);
        backgroundOpacityTrackBar.Maximum = 100;
        backgroundOpacityTrackBar.Name = "backgroundOpacityTrackBar";
        backgroundOpacityTrackBar.Size = new System.Drawing.Size(244, 30);
        backgroundOpacityTrackBar.TabIndex = 11;
        backgroundOpacityTrackBar.TickStyle = System.Windows.Forms.TickStyle.None;
        backgroundOpacityTrackBar.Scroll += backgroundOpacityTrackBar_Scroll;
        // 
        // backgroundOpacityValueLabel
        // 
        backgroundOpacityValueLabel.Location = new System.Drawing.Point(392, 171);
        backgroundOpacityValueLabel.Name = "backgroundOpacityValueLabel";
        backgroundOpacityValueLabel.Size = new System.Drawing.Size(48, 19);
        backgroundOpacityValueLabel.TabIndex = 12;
        // 
        // iconOpacityLabel
        // 
        iconOpacityLabel.AutoSize = true;
        iconOpacityLabel.Location = new System.Drawing.Point(12, 205);
        iconOpacityLabel.Name = "iconOpacityLabel";
        iconOpacityLabel.TabIndex = 13;
        iconOpacityLabel.Text = "Icon Opacity %";
        // 
        // iconOpacityTrackBar
        // 
        iconOpacityTrackBar.AutoSize = false;
        iconOpacityTrackBar.Location = new System.Drawing.Point(144, 200);
        iconOpacityTrackBar.Maximum = 100;
        iconOpacityTrackBar.Minimum = 20;
        iconOpacityTrackBar.Name = "iconOpacityTrackBar";
        iconOpacityTrackBar.Size = new System.Drawing.Size(244, 30);
        iconOpacityTrackBar.TabIndex = 14;
        iconOpacityTrackBar.TickStyle = System.Windows.Forms.TickStyle.None;
        iconOpacityTrackBar.Value = 100;
        iconOpacityTrackBar.Scroll += iconOpacityTrackBar_Scroll;
        // 
        // iconOpacityValueLabel
        // 
        iconOpacityValueLabel.Location = new System.Drawing.Point(392, 205);
        iconOpacityValueLabel.Name = "iconOpacityValueLabel";
        iconOpacityValueLabel.Size = new System.Drawing.Size(48, 19);
        iconOpacityValueLabel.TabIndex = 15;
        // 
        // hoverGlowCheckBox
        // 
        hoverGlowCheckBox.AutoSize = true;
        hoverGlowCheckBox.Location = new System.Drawing.Point(15, 240);
        hoverGlowCheckBox.Name = "hoverGlowCheckBox";
        hoverGlowCheckBox.TabIndex = 16;
        hoverGlowCheckBox.Text = "Hover Glow";
        hoverGlowCheckBox.Click += hoverGlowCheckBox_Click;
        // 
        // hoverGlowColorButton
        // 
        hoverGlowColorButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        hoverGlowColorButton.ForeColor = System.Drawing.Color.Black;
        hoverGlowColorButton.Location = new System.Drawing.Point(150, 236);
        hoverGlowColorButton.Name = "hoverGlowColorButton";
        hoverGlowColorButton.Size = new System.Drawing.Size(130, 27);
        hoverGlowColorButton.TabIndex = 17;
        hoverGlowColorButton.Text = "Glow Color...";
        hoverGlowColorButton.UseVisualStyleBackColor = false;
        hoverGlowColorButton.Click += hoverGlowColorButton_Click;
        // 
        // hoverZoomCheckBox
        // 
        hoverZoomCheckBox.AutoSize = true;
        hoverZoomCheckBox.Location = new System.Drawing.Point(15, 270);
        hoverZoomCheckBox.Name = "hoverZoomCheckBox";
        hoverZoomCheckBox.TabIndex = 18;
        hoverZoomCheckBox.Text = "Hover Zoom";
        hoverZoomCheckBox.Click += hoverZoomCheckBox_Click;
        // 
        // slotDividersCheckBox
        // 
        slotDividersCheckBox.AutoSize = true;
        slotDividersCheckBox.Location = new System.Drawing.Point(15, 300);
        slotDividersCheckBox.Name = "slotDividersCheckBox";
        slotDividersCheckBox.TabIndex = 19;
        slotDividersCheckBox.Text = "Slot Dividers";
        slotDividersCheckBox.Click += slotDividersCheckBox_Click;
        // 
        // slotContainersCheckBox
        // 
        slotContainersCheckBox.AutoSize = true;
        slotContainersCheckBox.Location = new System.Drawing.Point(15, 330);
        slotContainersCheckBox.Name = "slotContainersCheckBox";
        slotContainersCheckBox.TabIndex = 20;
        slotContainersCheckBox.Text = "Slot Container Tint";
        slotContainersCheckBox.Click += slotContainersCheckBox_Click;
        // 
        // behaviorTabPage
        // 
        behaviorTabPage.BackColor = System.Drawing.Color.FromArgb(32, 36, 44);
        behaviorTabPage.Controls.Add(autoHideCheckBox);
        behaviorTabPage.Controls.Add(autoHideDelayLabel);
        behaviorTabPage.Controls.Add(autoHideDelayNumericUpDown);
        behaviorTabPage.Controls.Add(layeringLabel);
        behaviorTabPage.Controls.Add(layeringComboBox);
        behaviorTabPage.Controls.Add(popupOnMouseoverCheckBox);
        behaviorTabPage.Controls.Add(minimizeWindowsCheckBox);
        behaviorTabPage.Controls.Add(runningIndicatorsCheckBox);
        behaviorTabPage.Controls.Add(lockItemsCheckBox);
        behaviorTabPage.Controls.Add(showConfigButtonCheckBox);
        behaviorTabPage.Controls.Add(portableModeCheckBox);
        behaviorTabPage.Controls.Add(portableModeNoteLabel);
        behaviorTabPage.Controls.Add(startWithWindowsCheckBox);
        behaviorTabPage.Location = new System.Drawing.Point(4, 32);
        behaviorTabPage.Name = "behaviorTabPage";
        behaviorTabPage.Size = new System.Drawing.Size(452, 364);
        behaviorTabPage.TabIndex = 2;
        behaviorTabPage.Text = "Behavior";
        // 
        // autoHideCheckBox
        // 
        autoHideCheckBox.AutoSize = true;
        autoHideCheckBox.Location = new System.Drawing.Point(15, 16);
        autoHideCheckBox.Name = "autoHideCheckBox";
        autoHideCheckBox.TabIndex = 0;
        autoHideCheckBox.Text = "Auto-Hide";
        autoHideCheckBox.Click += autoHideCheckBox_Click;
        // 
        // autoHideDelayLabel
        // 
        autoHideDelayLabel.AutoSize = true;
        autoHideDelayLabel.Location = new System.Drawing.Point(12, 47);
        autoHideDelayLabel.Name = "autoHideDelayLabel";
        autoHideDelayLabel.TabIndex = 1;
        autoHideDelayLabel.Text = "Auto-hide delay (ms)";
        // 
        // autoHideDelayNumericUpDown
        // 
        autoHideDelayNumericUpDown.BackColor = System.Drawing.Color.FromArgb(46, 52, 64);
        autoHideDelayNumericUpDown.ForeColor = System.Drawing.Color.FromArgb(232, 236, 240);
        autoHideDelayNumericUpDown.Increment = new decimal(new int[] { 100, 0, 0, 0 });
        autoHideDelayNumericUpDown.Location = new System.Drawing.Point(150, 45);
        autoHideDelayNumericUpDown.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        autoHideDelayNumericUpDown.Name = "autoHideDelayNumericUpDown";
        autoHideDelayNumericUpDown.Size = new System.Drawing.Size(100, 23);
        autoHideDelayNumericUpDown.TabIndex = 2;
        autoHideDelayNumericUpDown.ValueChanged += autoHideDelayNumericUpDown_ValueChanged;
        // 
        // layeringLabel
        // 
        layeringLabel.AutoSize = true;
        layeringLabel.Location = new System.Drawing.Point(12, 81);
        layeringLabel.Name = "layeringLabel";
        layeringLabel.TabIndex = 3;
        layeringLabel.Text = "Layering";
        // 
        // layeringComboBox
        // 
        layeringComboBox.BackColor = System.Drawing.Color.FromArgb(46, 52, 64);
        layeringComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        layeringComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        layeringComboBox.ForeColor = System.Drawing.Color.FromArgb(232, 236, 240);
        layeringComboBox.Items.AddRange(new object[] { "Always on Top", "Normal", "Always on Bottom" });
        layeringComboBox.Location = new System.Drawing.Point(150, 78);
        layeringComboBox.Name = "layeringComboBox";
        layeringComboBox.Size = new System.Drawing.Size(290, 23);
        layeringComboBox.TabIndex = 4;
        layeringComboBox.SelectionChangeCommitted += layeringComboBox_SelectionChangeCommitted;
        // 
        // popupOnMouseoverCheckBox
        // 
        popupOnMouseoverCheckBox.AutoSize = true;
        popupOnMouseoverCheckBox.Location = new System.Drawing.Point(15, 114);
        popupOnMouseoverCheckBox.Name = "popupOnMouseoverCheckBox";
        popupOnMouseoverCheckBox.TabIndex = 5;
        popupOnMouseoverCheckBox.Text = "Popup on Mouseover";
        popupOnMouseoverCheckBox.Click += popupOnMouseoverCheckBox_Click;
        // 
        // minimizeWindowsCheckBox
        // 
        minimizeWindowsCheckBox.AutoSize = true;
        minimizeWindowsCheckBox.Location = new System.Drawing.Point(15, 144);
        minimizeWindowsCheckBox.Name = "minimizeWindowsCheckBox";
        minimizeWindowsCheckBox.TabIndex = 6;
        minimizeWindowsCheckBox.Text = "Minimize Windows to Dock";
        minimizeWindowsCheckBox.Click += minimizeWindowsCheckBox_Click;
        // 
        // runningIndicatorsCheckBox
        // 
        runningIndicatorsCheckBox.AutoSize = true;
        runningIndicatorsCheckBox.Location = new System.Drawing.Point(15, 174);
        runningIndicatorsCheckBox.Name = "runningIndicatorsCheckBox";
        runningIndicatorsCheckBox.TabIndex = 7;
        runningIndicatorsCheckBox.Text = "Running-App Indicators";
        runningIndicatorsCheckBox.Click += runningIndicatorsCheckBox_Click;
        // 
        // lockItemsCheckBox
        // 
        lockItemsCheckBox.AutoSize = true;
        lockItemsCheckBox.Location = new System.Drawing.Point(15, 204);
        lockItemsCheckBox.Name = "lockItemsCheckBox";
        lockItemsCheckBox.TabIndex = 8;
        lockItemsCheckBox.Text = "Lock Items";
        lockItemsCheckBox.Click += lockItemsCheckBox_Click;
        // 
        // showConfigButtonCheckBox
        // 
        showConfigButtonCheckBox.AutoSize = true;
        showConfigButtonCheckBox.Location = new System.Drawing.Point(15, 234);
        showConfigButtonCheckBox.Name = "showConfigButtonCheckBox";
        showConfigButtonCheckBox.TabIndex = 9;
        showConfigButtonCheckBox.Text = "Show Config Button";
        showConfigButtonCheckBox.Click += showConfigButtonCheckBox_Click;
        // 
        // portableModeCheckBox
        // 
        portableModeCheckBox.AutoSize = true;
        portableModeCheckBox.Location = new System.Drawing.Point(15, 264);
        portableModeCheckBox.Name = "portableModeCheckBox";
        portableModeCheckBox.TabIndex = 10;
        portableModeCheckBox.Text = "Portable Mode";
        // 
        // portableModeNoteLabel
        // 
        portableModeNoteLabel.AutoSize = true;
        portableModeNoteLabel.ForeColor = System.Drawing.Color.FromArgb(150, 160, 175);
        portableModeNoteLabel.Location = new System.Drawing.Point(32, 289);
        portableModeNoteLabel.Name = "portableModeNoteLabel";
        portableModeNoteLabel.TabIndex = 11;
        portableModeNoteLabel.Text = "Portable Mode changes when you press Save.";
        // 
        // startWithWindowsCheckBox
        // 
        startWithWindowsCheckBox.AutoSize = true;
        startWithWindowsCheckBox.Location = new System.Drawing.Point(15, 320);
        startWithWindowsCheckBox.Name = "startWithWindowsCheckBox";
        startWithWindowsCheckBox.TabIndex = 12;
        startWithWindowsCheckBox.Text = "Start with Windows";
        // 
        // saveButton
        // 
        saveButton.BackColor = System.Drawing.Color.FromArgb(0, 110, 140);
        saveButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        saveButton.Location = new System.Drawing.Point(290, 420);
        saveButton.Name = "saveButton";
        saveButton.Size = new System.Drawing.Size(86, 30);
        saveButton.TabIndex = 1;
        saveButton.Text = "Save";
        saveButton.UseVisualStyleBackColor = false;
        saveButton.Click += saveButton_Click;
        // 
        // cancelButton
        // 
        cancelButton.BackColor = System.Drawing.Color.FromArgb(56, 64, 80);
        cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        cancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        cancelButton.Location = new System.Drawing.Point(384, 420);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new System.Drawing.Size(86, 30);
        cancelButton.TabIndex = 2;
        cancelButton.Text = "Cancel";
        cancelButton.UseVisualStyleBackColor = false;
        // 
        // importSkinFileDialog
        // 
        importSkinFileDialog.Filter = "Images (*.png;*.jpg;*.jpeg;*.bmp)|*.png;*.jpg;*.jpeg;*.bmp";
        importSkinFileDialog.Title = "Import Skin Image";
        // 
        // hoverGlowColorDialog
        // 
        hoverGlowColorDialog.FullOpen = true;
        // 
        // SettingsForm
        // 
        AcceptButton = saveButton;
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(32, 36, 44);
        CancelButton = cancelButton;
        ClientSize = new System.Drawing.Size(480, 460);
        Controls.Add(settingsTabControl);
        Controls.Add(saveButton);
        Controls.Add(cancelButton);
        Font = new System.Drawing.Font("Segoe UI", 9F);
        ForeColor = System.Drawing.Color.FromArgb(232, 236, 240);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "SettingsForm";
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Dock Settings";
        TopMost = true;
        FormClosing += SettingsForm_FormClosing;
        Load += SettingsForm_Load;
        settingsTabControl.ResumeLayout(false);
        positionTabPage.ResumeLayout(false);
        positionTabPage.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)edgeOffsetTrackBar).EndInit();
        ((System.ComponentModel.ISupportInitialize)centerOffsetTrackBar).EndInit();
        ((System.ComponentModel.ISupportInitialize)iconSizeTrackBar).EndInit();
        ((System.ComponentModel.ISupportInitialize)containerSizeTrackBar).EndInit();
        ((System.ComponentModel.ISupportInitialize)iconSpacingTrackBar).EndInit();
        ((System.ComponentModel.ISupportInitialize)cornerRadiusTrackBar).EndInit();
        styleTabPage.ResumeLayout(false);
        styleTabPage.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)backgroundOpacityTrackBar).EndInit();
        ((System.ComponentModel.ISupportInitialize)iconOpacityTrackBar).EndInit();
        behaviorTabPage.ResumeLayout(false);
        behaviorTabPage.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)autoHideDelayNumericUpDown).EndInit();
        ResumeLayout(false);
    }

    #endregion

    private NitroDock.UI.DarkTabControl settingsTabControl;
    private System.Windows.Forms.TabPage positionTabPage;
    private System.Windows.Forms.Label dockNameLabel;
    private System.Windows.Forms.TextBox dockNameTextBox;
    private System.Windows.Forms.CheckBox isDefaultCheckBox;
    private System.Windows.Forms.Label edgeLabel;
    private System.Windows.Forms.ComboBox edgeComboBox;
    private System.Windows.Forms.Label monitorLabel;
    private System.Windows.Forms.ComboBox monitorComboBox;
    private System.Windows.Forms.Label edgeOffsetLabel;
    private System.Windows.Forms.TrackBar edgeOffsetTrackBar;
    private System.Windows.Forms.Label edgeOffsetValueLabel;
    private System.Windows.Forms.Label centerOffsetLabel;
    private System.Windows.Forms.TrackBar centerOffsetTrackBar;
    private System.Windows.Forms.Label centerOffsetValueLabel;
    private System.Windows.Forms.Button resetCenterOffsetButton;
    private System.Windows.Forms.Label iconSizeLabel;
    private System.Windows.Forms.TrackBar iconSizeTrackBar;
    private System.Windows.Forms.Label iconSizeValueLabel;
    private System.Windows.Forms.Label containerSizeLabel;
    private System.Windows.Forms.TrackBar containerSizeTrackBar;
    private System.Windows.Forms.Label containerSizeValueLabel;
    private System.Windows.Forms.Label iconSpacingLabel;
    private System.Windows.Forms.TrackBar iconSpacingTrackBar;
    private System.Windows.Forms.Label iconSpacingValueLabel;
    private System.Windows.Forms.Label cornerRadiusLabel;
    private System.Windows.Forms.TrackBar cornerRadiusTrackBar;
    private System.Windows.Forms.Label cornerRadiusValueLabel;
    private System.Windows.Forms.TabPage styleTabPage;
    private System.Windows.Forms.Label skinLabel;
    private System.Windows.Forms.ComboBox skinComboBox;
    private System.Windows.Forms.Label skinInfoLabel;
    private System.Windows.Forms.Label skinFitModeLabel;
    private System.Windows.Forms.ComboBox skinFitModeComboBox;
    private System.Windows.Forms.Label importAsLabel;
    private System.Windows.Forms.TextBox importAsTextBox;
    private System.Windows.Forms.Button importSkinButton;
    private System.Windows.Forms.Label cornerStyleLabel;
    private System.Windows.Forms.ComboBox cornerStyleComboBox;
    private System.Windows.Forms.Label backgroundOpacityLabel;
    private System.Windows.Forms.TrackBar backgroundOpacityTrackBar;
    private System.Windows.Forms.Label backgroundOpacityValueLabel;
    private System.Windows.Forms.Label iconOpacityLabel;
    private System.Windows.Forms.TrackBar iconOpacityTrackBar;
    private System.Windows.Forms.Label iconOpacityValueLabel;
    private System.Windows.Forms.CheckBox hoverGlowCheckBox;
    private System.Windows.Forms.Button hoverGlowColorButton;
    private System.Windows.Forms.CheckBox hoverZoomCheckBox;
    private System.Windows.Forms.CheckBox slotDividersCheckBox;
    private System.Windows.Forms.CheckBox slotContainersCheckBox;
    private System.Windows.Forms.TabPage behaviorTabPage;
    private System.Windows.Forms.CheckBox autoHideCheckBox;
    private System.Windows.Forms.Label autoHideDelayLabel;
    private System.Windows.Forms.NumericUpDown autoHideDelayNumericUpDown;
    private System.Windows.Forms.Label layeringLabel;
    private System.Windows.Forms.ComboBox layeringComboBox;
    private System.Windows.Forms.CheckBox popupOnMouseoverCheckBox;
    private System.Windows.Forms.CheckBox minimizeWindowsCheckBox;
    private System.Windows.Forms.CheckBox runningIndicatorsCheckBox;
    private System.Windows.Forms.CheckBox lockItemsCheckBox;
    private System.Windows.Forms.CheckBox showConfigButtonCheckBox;
    private System.Windows.Forms.CheckBox portableModeCheckBox;
    private System.Windows.Forms.Label portableModeNoteLabel;
    private System.Windows.Forms.CheckBox startWithWindowsCheckBox;
    private System.Windows.Forms.Button saveButton;
    private System.Windows.Forms.Button cancelButton;
    private System.Windows.Forms.OpenFileDialog importSkinFileDialog;
    private System.Windows.Forms.ColorDialog hoverGlowColorDialog;
}
