namespace MMUpdater
{
    partial class Main
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblFolder = new Label();
            txtFolder = new TextBox();
            btnBrowse = new Button();
            chkRecurse = new CheckBox();
            chkBackup = new CheckBox();
            btnRun = new Button();
            lblStatus = new Label();
            txtLog = new TextBox();
            chkDryRun = new CheckBox();
            progressBar = new ProgressBar();
            lblExclude = new Label();
            txtExcludePatterns = new TextBox();
            SuspendLayout();
            // 
            // lblFolder
            // 
            lblFolder.AutoSize = true;
            lblFolder.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFolder.Location = new Point(10, 11);
            lblFolder.Name = "lblFolder";
            lblFolder.Size = new Size(70, 24);
            lblFolder.TabIndex = 0;
            lblFolder.Text = "Folder:";
            // 
            // txtFolder
            // 
            txtFolder.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtFolder.Location = new Point(84, 7);
            txtFolder.Margin = new Padding(3, 2, 3, 2);
            txtFolder.Name = "txtFolder";
            txtFolder.ReadOnly = true;
            txtFolder.Size = new Size(660, 33);
            txtFolder.TabIndex = 1;
            txtFolder.Text = "C:\\Users\\rleitert\\OneDrive - Mayday Manufacturing CO\\Desktop\\Temp";
            // 
            // btnBrowse
            // 
            btnBrowse.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnBrowse.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBrowse.Location = new Point(750, 5);
            btnBrowse.Margin = new Padding(3, 2, 3, 2);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new Size(123, 32);
            btnBrowse.TabIndex = 2;
            btnBrowse.Text = "Browse...";
            btnBrowse.UseVisualStyleBackColor = true;
            btnBrowse.Click += btnBrowse_Click;
            // 
            // chkRecurse
            // 
            chkRecurse.AutoSize = true;
            chkRecurse.Checked = true;
            chkRecurse.CheckState = CheckState.Checked;
            chkRecurse.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkRecurse.Location = new Point(678, 62);
            chkRecurse.Margin = new Padding(3, 2, 3, 2);
            chkRecurse.Name = "chkRecurse";
            chkRecurse.Size = new Size(195, 28);
            chkRecurse.TabIndex = 3;
            chkRecurse.Text = "Include subfolders";
            chkRecurse.UseVisualStyleBackColor = true;
            // 
            // chkBackup
            // 
            chkBackup.AutoSize = true;
            chkBackup.Checked = true;
            chkBackup.CheckState = CheckState.Checked;
            chkBackup.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkBackup.Location = new Point(678, 94);
            chkBackup.Margin = new Padding(3, 2, 3, 2);
            chkBackup.Name = "chkBackup";
            chkBackup.Size = new Size(204, 28);
            chkBackup.TabIndex = 4;
            chkBackup.Text = "Create .bak Backups";
            chkBackup.UseVisualStyleBackColor = true;
            // 
            // btnRun
            // 
            btnRun.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRun.Location = new Point(750, 557);
            btnRun.Margin = new Padding(3, 2, 3, 2);
            btnRun.Name = "btnRun";
            btnRun.Size = new Size(123, 32);
            btnRun.TabIndex = 5;
            btnRun.Text = "Run";
            btnRun.UseVisualStyleBackColor = true;
            btnRun.Click += btnRun_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 561);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(46, 24);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Idle";
            // 
            // txtLog
            // 
            txtLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtLog.Location = new Point(16, 265);
            txtLog.Multiline = true;
            txtLog.Name = "txtLog";
            txtLog.ReadOnly = true;
            txtLog.ScrollBars = ScrollBars.Both;
            txtLog.Size = new Size(852, 287);
            txtLog.TabIndex = 7;
            txtLog.WordWrap = false;
            // 
            // chkDryRun
            // 
            chkDryRun.AutoSize = true;
            chkDryRun.Checked = true;
            chkDryRun.CheckState = CheckState.Checked;
            chkDryRun.Location = new Point(678, 127);
            chkDryRun.Name = "chkDryRun";
            chkDryRun.Size = new Size(206, 28);
            chkDryRun.TabIndex = 8;
            chkDryRun.Text = "Dry run (no changes)";
            chkDryRun.UseVisualStyleBackColor = true;
            // 
            // progressBar
            // 
            progressBar.Location = new Point(64, 558);
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(150, 34);
            progressBar.TabIndex = 9;
            progressBar.Visible = false;
            // 
            // lblExclude
            // 
            lblExclude.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            lblExclude.AutoSize = true;
            lblExclude.Location = new Point(16, 173);
            lblExclude.Name = "lblExclude";
            lblExclude.Size = new Size(294, 24);
            lblExclude.TabIndex = 10;
            lblExclude.Text = "Exclude Patterns (CSV FORMAT):";
            // 
            // txtExcludePatterns
            // 
            txtExcludePatterns.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtExcludePatterns.Location = new Point(16, 200);
            txtExcludePatterns.Name = "txtExcludePatterns";
            txtExcludePatterns.Size = new Size(852, 33);
            txtExcludePatterns.TabIndex = 11;
            // 
            // Main
            // 
            AutoScaleDimensions = new SizeF(144F, 144F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(880, 600);
            Controls.Add(txtExcludePatterns);
            Controls.Add(lblExclude);
            Controls.Add(progressBar);
            Controls.Add(chkDryRun);
            Controls.Add(txtLog);
            Controls.Add(lblStatus);
            Controls.Add(btnRun);
            Controls.Add(chkBackup);
            Controls.Add(chkRecurse);
            Controls.Add(btnBrowse);
            Controls.Add(txtFolder);
            Controls.Add(lblFolder);
            Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Main";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "MM Updater";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblFolder;
        private TextBox txtFolder;
        private Button btnBrowse;
        private CheckBox chkRecurse;
        private CheckBox chkBackup;
        private Button btnRun;
        private Label lblStatus;
        private TextBox txtLog;
        private CheckBox chkDryRun;
        private ProgressBar progressBar;
        private Label lblExclude;
        private TextBox txtExcludePatterns;
    }
}
