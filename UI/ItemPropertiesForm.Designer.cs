namespace NitroDock.UI;

partial class ItemPropertiesForm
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
        iconPreviewPictureBox = new System.Windows.Forms.PictureBox();
        browseIconButton = new System.Windows.Forms.Button();
        resetIconButton = new System.Windows.Forms.Button();
        iconListView = new System.Windows.Forms.ListView();
        iconImageList = new System.Windows.Forms.ImageList(components);
        nameLabel = new System.Windows.Forms.Label();
        nameTextBox = new System.Windows.Forms.TextBox();
        targetLabel = new System.Windows.Forms.Label();
        targetTextBox = new System.Windows.Forms.TextBox();
        browseTargetButton = new System.Windows.Forms.Button();
        startInLabel = new System.Windows.Forms.Label();
        startInTextBox = new System.Windows.Forms.TextBox();
        browseStartInButton = new System.Windows.Forms.Button();
        argumentsLabel = new System.Windows.Forms.Label();
        argumentsTextBox = new System.Windows.Forms.TextBox();
        runLabel = new System.Windows.Forms.Label();
        runComboBox = new System.Windows.Forms.ComboBox();
        okButton = new System.Windows.Forms.Button();
        cancelButton = new System.Windows.Forms.Button();
        iconOpenFileDialog = new System.Windows.Forms.OpenFileDialog();
        targetOpenFileDialog = new System.Windows.Forms.OpenFileDialog();
        targetFolderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
        startInFolderBrowserDialog = new System.Windows.Forms.FolderBrowserDialog();
        ((System.ComponentModel.ISupportInitialize)iconPreviewPictureBox).BeginInit();
        SuspendLayout();
        // 
        // iconPreviewPictureBox
        // 
        iconPreviewPictureBox.BackColor = System.Drawing.Color.FromArgb(24, 28, 35);
        iconPreviewPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        iconPreviewPictureBox.Location = new System.Drawing.Point(27, 16);
        iconPreviewPictureBox.Name = "iconPreviewPictureBox";
        iconPreviewPictureBox.Size = new System.Drawing.Size(66, 66);
        iconPreviewPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
        iconPreviewPictureBox.TabIndex = 0;
        iconPreviewPictureBox.TabStop = false;
        // 
        // browseIconButton
        // 
        browseIconButton.BackColor = System.Drawing.Color.FromArgb(56, 64, 80);
        browseIconButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        browseIconButton.Location = new System.Drawing.Point(16, 94);
        browseIconButton.Name = "browseIconButton";
        browseIconButton.Size = new System.Drawing.Size(90, 28);
        browseIconButton.TabIndex = 1;
        browseIconButton.Text = "Browse...";
        browseIconButton.UseVisualStyleBackColor = false;
        browseIconButton.Click += browseIconButton_Click;
        // 
        // resetIconButton
        // 
        resetIconButton.BackColor = System.Drawing.Color.FromArgb(56, 64, 80);
        resetIconButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        resetIconButton.Location = new System.Drawing.Point(16, 128);
        resetIconButton.Name = "resetIconButton";
        resetIconButton.Size = new System.Drawing.Size(90, 28);
        resetIconButton.TabIndex = 2;
        resetIconButton.Text = "Reset Icon";
        resetIconButton.UseVisualStyleBackColor = false;
        resetIconButton.Click += resetIconButton_Click;
        // 
        // iconListView
        // 
        iconListView.BackColor = System.Drawing.Color.FromArgb(24, 28, 35);
        iconListView.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        iconListView.ForeColor = System.Drawing.Color.FromArgb(232, 236, 240);
        iconListView.LargeImageList = iconImageList;
        iconListView.Location = new System.Drawing.Point(120, 16);
        iconListView.MultiSelect = false;
        iconListView.Name = "iconListView";
        iconListView.Size = new System.Drawing.Size(384, 220);
        iconListView.TabIndex = 3;
        iconListView.UseCompatibleStateImageBehavior = false;
        iconListView.SelectedIndexChanged += iconListView_SelectedIndexChanged;
        // 
        // iconImageList
        // 
        iconImageList.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
        iconImageList.ImageSize = new System.Drawing.Size(48, 48);
        iconImageList.TransparentColor = System.Drawing.Color.Transparent;
        // 
        // nameLabel
        // 
        nameLabel.AutoSize = true;
        nameLabel.ForeColor = System.Drawing.Color.FromArgb(150, 210, 230);
        nameLabel.Location = new System.Drawing.Point(16, 255);
        nameLabel.Name = "nameLabel";
        nameLabel.TabIndex = 4;
        nameLabel.Text = "Name";
        // 
        // nameTextBox
        // 
        nameTextBox.BackColor = System.Drawing.Color.FromArgb(46, 52, 64);
        nameTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        nameTextBox.ForeColor = System.Drawing.Color.FromArgb(232, 236, 240);
        nameTextBox.Location = new System.Drawing.Point(120, 252);
        nameTextBox.Name = "nameTextBox";
        nameTextBox.Size = new System.Drawing.Size(384, 23);
        nameTextBox.TabIndex = 5;
        // 
        // targetLabel
        // 
        targetLabel.AutoSize = true;
        targetLabel.ForeColor = System.Drawing.Color.FromArgb(150, 210, 230);
        targetLabel.Location = new System.Drawing.Point(16, 287);
        targetLabel.Name = "targetLabel";
        targetLabel.TabIndex = 6;
        targetLabel.Text = "Target";
        // 
        // targetTextBox
        // 
        targetTextBox.BackColor = System.Drawing.Color.FromArgb(46, 52, 64);
        targetTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        targetTextBox.ForeColor = System.Drawing.Color.FromArgb(232, 236, 240);
        targetTextBox.Location = new System.Drawing.Point(120, 284);
        targetTextBox.Name = "targetTextBox";
        targetTextBox.Size = new System.Drawing.Size(344, 23);
        targetTextBox.TabIndex = 7;
        // 
        // browseTargetButton
        // 
        browseTargetButton.BackColor = System.Drawing.Color.FromArgb(56, 64, 80);
        browseTargetButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        browseTargetButton.Location = new System.Drawing.Point(470, 283);
        browseTargetButton.Name = "browseTargetButton";
        browseTargetButton.Size = new System.Drawing.Size(34, 25);
        browseTargetButton.TabIndex = 8;
        browseTargetButton.Text = "...";
        browseTargetButton.UseVisualStyleBackColor = false;
        browseTargetButton.Click += browseTargetButton_Click;
        // 
        // startInLabel
        // 
        startInLabel.AutoSize = true;
        startInLabel.ForeColor = System.Drawing.Color.FromArgb(150, 210, 230);
        startInLabel.Location = new System.Drawing.Point(16, 319);
        startInLabel.Name = "startInLabel";
        startInLabel.TabIndex = 9;
        startInLabel.Text = "Start In";
        // 
        // startInTextBox
        // 
        startInTextBox.BackColor = System.Drawing.Color.FromArgb(46, 52, 64);
        startInTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        startInTextBox.ForeColor = System.Drawing.Color.FromArgb(232, 236, 240);
        startInTextBox.Location = new System.Drawing.Point(120, 316);
        startInTextBox.Name = "startInTextBox";
        startInTextBox.Size = new System.Drawing.Size(344, 23);
        startInTextBox.TabIndex = 10;
        // 
        // browseStartInButton
        // 
        browseStartInButton.BackColor = System.Drawing.Color.FromArgb(56, 64, 80);
        browseStartInButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        browseStartInButton.Location = new System.Drawing.Point(470, 315);
        browseStartInButton.Name = "browseStartInButton";
        browseStartInButton.Size = new System.Drawing.Size(34, 25);
        browseStartInButton.TabIndex = 11;
        browseStartInButton.Text = "...";
        browseStartInButton.UseVisualStyleBackColor = false;
        browseStartInButton.Click += browseStartInButton_Click;
        // 
        // argumentsLabel
        // 
        argumentsLabel.AutoSize = true;
        argumentsLabel.ForeColor = System.Drawing.Color.FromArgb(150, 210, 230);
        argumentsLabel.Location = new System.Drawing.Point(16, 351);
        argumentsLabel.Name = "argumentsLabel";
        argumentsLabel.TabIndex = 12;
        argumentsLabel.Text = "Arguments";
        // 
        // argumentsTextBox
        // 
        argumentsTextBox.BackColor = System.Drawing.Color.FromArgb(46, 52, 64);
        argumentsTextBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        argumentsTextBox.ForeColor = System.Drawing.Color.FromArgb(232, 236, 240);
        argumentsTextBox.Location = new System.Drawing.Point(120, 348);
        argumentsTextBox.Name = "argumentsTextBox";
        argumentsTextBox.Size = new System.Drawing.Size(384, 23);
        argumentsTextBox.TabIndex = 13;
        // 
        // runLabel
        // 
        runLabel.AutoSize = true;
        runLabel.ForeColor = System.Drawing.Color.FromArgb(150, 210, 230);
        runLabel.Location = new System.Drawing.Point(16, 383);
        runLabel.Name = "runLabel";
        runLabel.TabIndex = 14;
        runLabel.Text = "Run";
        // 
        // runComboBox
        // 
        runComboBox.BackColor = System.Drawing.Color.FromArgb(46, 52, 64);
        runComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        runComboBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        runComboBox.ForeColor = System.Drawing.Color.FromArgb(232, 236, 240);
        runComboBox.FormattingEnabled = true;
        runComboBox.Items.AddRange(new object[] { "Normal", "Minimized", "Maximized" });
        runComboBox.Location = new System.Drawing.Point(120, 380);
        runComboBox.Name = "runComboBox";
        runComboBox.Size = new System.Drawing.Size(160, 23);
        runComboBox.TabIndex = 15;
        // 
        // okButton
        // 
        okButton.BackColor = System.Drawing.Color.FromArgb(0, 110, 140);
        okButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(0, 229, 255);
        okButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        okButton.Location = new System.Drawing.Point(318, 424);
        okButton.Name = "okButton";
        okButton.Size = new System.Drawing.Size(90, 30);
        okButton.TabIndex = 16;
        okButton.Text = "OK";
        okButton.UseVisualStyleBackColor = false;
        okButton.Click += okButton_Click;
        // 
        // cancelButton
        // 
        cancelButton.BackColor = System.Drawing.Color.FromArgb(56, 64, 80);
        cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        cancelButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        cancelButton.Location = new System.Drawing.Point(414, 424);
        cancelButton.Name = "cancelButton";
        cancelButton.Size = new System.Drawing.Size(90, 30);
        cancelButton.TabIndex = 17;
        cancelButton.Text = "Cancel";
        cancelButton.UseVisualStyleBackColor = false;
        // 
        // iconOpenFileDialog
        // 
        iconOpenFileDialog.Filter = "Images (*.png;*.ico;*.jpg;*.jpeg;*.bmp)|*.png;*.ico;*.jpg;*.jpeg;*.bmp|All Files (*.*)|*.*";
        iconOpenFileDialog.Title = "Select Icon Image";
        // 
        // targetOpenFileDialog
        // 
        targetOpenFileDialog.Filter = "All Files (*.*)|*.*|Programs (*.exe;*.bat;*.cmd)|*.exe;*.bat;*.cmd";
        targetOpenFileDialog.Title = "Select Target";
        // 
        // targetFolderBrowserDialog
        // 
        targetFolderBrowserDialog.Description = "Select the target folder";
        targetFolderBrowserDialog.UseDescriptionForTitle = true;
        // 
        // startInFolderBrowserDialog
        // 
        startInFolderBrowserDialog.Description = "Select the Start In folder";
        startInFolderBrowserDialog.UseDescriptionForTitle = true;
        // 
        // ItemPropertiesForm
        // 
        AcceptButton = okButton;
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.FromArgb(32, 36, 44);
        CancelButton = cancelButton;
        ClientSize = new System.Drawing.Size(520, 470);
        Controls.Add(iconPreviewPictureBox);
        Controls.Add(browseIconButton);
        Controls.Add(resetIconButton);
        Controls.Add(iconListView);
        Controls.Add(nameLabel);
        Controls.Add(nameTextBox);
        Controls.Add(targetLabel);
        Controls.Add(targetTextBox);
        Controls.Add(browseTargetButton);
        Controls.Add(startInLabel);
        Controls.Add(startInTextBox);
        Controls.Add(browseStartInButton);
        Controls.Add(argumentsLabel);
        Controls.Add(argumentsTextBox);
        Controls.Add(runLabel);
        Controls.Add(runComboBox);
        Controls.Add(okButton);
        Controls.Add(cancelButton);
        Font = new System.Drawing.Font("Segoe UI", 9F);
        ForeColor = System.Drawing.Color.FromArgb(232, 236, 240);
        FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ItemPropertiesForm";
        ShowInTaskbar = false;
        StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        Text = "Icon Settings";
        TopMost = true;
        Disposed += ItemPropertiesForm_Disposed;
        ((System.ComponentModel.ISupportInitialize)iconPreviewPictureBox).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private System.Windows.Forms.PictureBox iconPreviewPictureBox;
    private System.Windows.Forms.Button browseIconButton;
    private System.Windows.Forms.Button resetIconButton;
    private System.Windows.Forms.ListView iconListView;
    private System.Windows.Forms.ImageList iconImageList;
    private System.Windows.Forms.Label nameLabel;
    private System.Windows.Forms.TextBox nameTextBox;
    private System.Windows.Forms.Label targetLabel;
    private System.Windows.Forms.TextBox targetTextBox;
    private System.Windows.Forms.Button browseTargetButton;
    private System.Windows.Forms.Label startInLabel;
    private System.Windows.Forms.TextBox startInTextBox;
    private System.Windows.Forms.Button browseStartInButton;
    private System.Windows.Forms.Label argumentsLabel;
    private System.Windows.Forms.TextBox argumentsTextBox;
    private System.Windows.Forms.Label runLabel;
    private System.Windows.Forms.ComboBox runComboBox;
    private System.Windows.Forms.Button okButton;
    private System.Windows.Forms.Button cancelButton;
    private System.Windows.Forms.OpenFileDialog iconOpenFileDialog;
    private System.Windows.Forms.OpenFileDialog targetOpenFileDialog;
    private System.Windows.Forms.FolderBrowserDialog targetFolderBrowserDialog;
    private System.Windows.Forms.FolderBrowserDialog startInFolderBrowserDialog;
}
