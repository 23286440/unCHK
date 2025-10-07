namespace unCHK
{
    partial class Form1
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
            components = new System.ComponentModel.Container();
            button_FileSelect = new Button();
            openFileDialog1 = new OpenFileDialog();
            button_execute = new Button();
            dataGridView_FilesInfo = new DataGridView();
            Column_ExtensionName = new DataGridViewTextBoxColumn();
            Column_FileName = new DataGridViewTextBoxColumn();
            Column_FilePath = new DataGridViewTextBoxColumn();
            tabControl_Main = new TabControl();
            tabPage_Log = new TabPage();
            checkBox_LogInfo = new CheckBox();
            richTextBox_Log = new RichTextBox();
            contextMenuStrip_RichTextBox = new ContextMenuStrip(components);
            清除ToolStripMenuItem = new ToolStripMenuItem();
            tabPage_FileInfo = new TabPage();
            button_Import = new Button();
            button_table_export = new Button();
            folderBrowserDialog1 = new FolderBrowserDialog();
            button_FolderSelect = new Button();
            saveFileDialog1 = new SaveFileDialog();
            button_CopyFile = new Button();
            checkBox_NotCopyUnknow = new CheckBox();
            timer_richTextBox_Refresh = new System.Windows.Forms.Timer(components);
            progressBar1 = new ProgressBar();
            z = new Label();
            button_CopyStop = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView_FilesInfo).BeginInit();
            tabControl_Main.SuspendLayout();
            tabPage_Log.SuspendLayout();
            contextMenuStrip_RichTextBox.SuspendLayout();
            tabPage_FileInfo.SuspendLayout();
            SuspendLayout();
            // 
            // button_FileSelect
            // 
            button_FileSelect.Location = new Point(12, 12);
            button_FileSelect.Name = "button_FileSelect";
            button_FileSelect.Size = new Size(112, 34);
            button_FileSelect.TabIndex = 0;
            button_FileSelect.Text = "选择文件";
            button_FileSelect.UseVisualStyleBackColor = true;
            button_FileSelect.MouseDown += button_FileSelect_MouseDown;
            // 
            // openFileDialog1
            // 
            openFileDialog1.Multiselect = true;
            openFileDialog1.ShowHiddenFiles = true;
            // 
            // button_execute
            // 
            button_execute.Location = new Point(130, 12);
            button_execute.Name = "button_execute";
            button_execute.Size = new Size(112, 34);
            button_execute.TabIndex = 1;
            button_execute.Text = "执行";
            button_execute.UseVisualStyleBackColor = true;
            button_execute.Click += button_execute_Click;
            // 
            // dataGridView_FilesInfo
            // 
            dataGridView_FilesInfo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridView_FilesInfo.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView_FilesInfo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView_FilesInfo.Columns.AddRange(new DataGridViewColumn[] { Column_ExtensionName, Column_FileName, Column_FilePath });
            dataGridView_FilesInfo.Location = new Point(3, 6);
            dataGridView_FilesInfo.Name = "dataGridView_FilesInfo";
            dataGridView_FilesInfo.RowHeadersWidth = 62;
            dataGridView_FilesInfo.Size = new Size(908, 385);
            dataGridView_FilesInfo.TabIndex = 2;
            // 
            // Column_ExtensionName
            // 
            Column_ExtensionName.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Column_ExtensionName.HeaderText = "后缀名";
            Column_ExtensionName.MinimumWidth = 8;
            Column_ExtensionName.Name = "Column_ExtensionName";
            // 
            // Column_FileName
            // 
            Column_FileName.HeaderText = "文件名";
            Column_FileName.MinimumWidth = 8;
            Column_FileName.Name = "Column_FileName";
            // 
            // Column_FilePath
            // 
            Column_FilePath.HeaderText = "文件路径";
            Column_FilePath.MinimumWidth = 8;
            Column_FilePath.Name = "Column_FilePath";
            // 
            // tabControl_Main
            // 
            tabControl_Main.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl_Main.Controls.Add(tabPage_Log);
            tabControl_Main.Controls.Add(tabPage_FileInfo);
            tabControl_Main.Location = new Point(12, 92);
            tabControl_Main.Name = "tabControl_Main";
            tabControl_Main.SelectedIndex = 0;
            tabControl_Main.Size = new Size(1043, 449);
            tabControl_Main.TabIndex = 3;
            // 
            // tabPage_Log
            // 
            tabPage_Log.Controls.Add(checkBox_LogInfo);
            tabPage_Log.Controls.Add(richTextBox_Log);
            tabPage_Log.Location = new Point(4, 33);
            tabPage_Log.Name = "tabPage_Log";
            tabPage_Log.Padding = new Padding(3);
            tabPage_Log.Size = new Size(1035, 412);
            tabPage_Log.TabIndex = 0;
            tabPage_Log.Text = "日志";
            tabPage_Log.UseVisualStyleBackColor = true;
            // 
            // checkBox_LogInfo
            // 
            checkBox_LogInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox_LogInfo.AutoSize = true;
            checkBox_LogInfo.BackColor = Color.Transparent;
            checkBox_LogInfo.Checked = true;
            checkBox_LogInfo.CheckState = CheckState.Checked;
            checkBox_LogInfo.Location = new Point(960, 6);
            checkBox_LogInfo.Name = "checkBox_LogInfo";
            checkBox_LogInfo.Size = new Size(69, 28);
            checkBox_LogInfo.TabIndex = 7;
            checkBox_LogInfo.Text = "Info";
            checkBox_LogInfo.UseVisualStyleBackColor = false;
            // 
            // richTextBox_Log
            // 
            richTextBox_Log.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            richTextBox_Log.ContextMenuStrip = contextMenuStrip_RichTextBox;
            richTextBox_Log.Font = new Font("幼圆", 10F, FontStyle.Regular, GraphicsUnit.Point, 134);
            richTextBox_Log.ImeMode = ImeMode.Off;
            richTextBox_Log.Location = new Point(6, 6);
            richTextBox_Log.Name = "richTextBox_Log";
            richTextBox_Log.ReadOnly = true;
            richTextBox_Log.ShowSelectionMargin = true;
            richTextBox_Log.Size = new Size(948, 403);
            richTextBox_Log.TabIndex = 0;
            richTextBox_Log.Text = "";
            // 
            // contextMenuStrip_RichTextBox
            // 
            contextMenuStrip_RichTextBox.ImageScalingSize = new Size(24, 24);
            contextMenuStrip_RichTextBox.ImeMode = ImeMode.Off;
            contextMenuStrip_RichTextBox.Items.AddRange(new ToolStripItem[] { 清除ToolStripMenuItem });
            contextMenuStrip_RichTextBox.Name = "contextMenuStrip_RichTextBox";
            contextMenuStrip_RichTextBox.ShowItemToolTips = false;
            contextMenuStrip_RichTextBox.Size = new Size(117, 34);
            contextMenuStrip_RichTextBox.TabStop = true;
            // 
            // 清除ToolStripMenuItem
            // 
            清除ToolStripMenuItem.Name = "清除ToolStripMenuItem";
            清除ToolStripMenuItem.Size = new Size(116, 30);
            清除ToolStripMenuItem.Text = "清除";
            清除ToolStripMenuItem.Click += 清除ToolStripMenuItem_Click;
            // 
            // tabPage_FileInfo
            // 
            tabPage_FileInfo.Controls.Add(button_Import);
            tabPage_FileInfo.Controls.Add(button_table_export);
            tabPage_FileInfo.Controls.Add(dataGridView_FilesInfo);
            tabPage_FileInfo.Location = new Point(4, 33);
            tabPage_FileInfo.Name = "tabPage_FileInfo";
            tabPage_FileInfo.Padding = new Padding(3);
            tabPage_FileInfo.Size = new Size(1035, 412);
            tabPage_FileInfo.TabIndex = 1;
            tabPage_FileInfo.Text = "文件信息";
            tabPage_FileInfo.UseVisualStyleBackColor = true;
            // 
            // button_Import
            // 
            button_Import.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button_Import.Location = new Point(917, 46);
            button_Import.Name = "button_Import";
            button_Import.Size = new Size(112, 34);
            button_Import.TabIndex = 4;
            button_Import.Text = "导入列表";
            button_Import.UseVisualStyleBackColor = true;
            button_Import.Click += button_Import_Click;
            // 
            // button_table_export
            // 
            button_table_export.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button_table_export.Location = new Point(917, 6);
            button_table_export.Name = "button_table_export";
            button_table_export.Size = new Size(112, 34);
            button_table_export.TabIndex = 3;
            button_table_export.Text = "导出列表";
            button_table_export.UseVisualStyleBackColor = true;
            button_table_export.Click += button_table_export_Click;
            // 
            // folderBrowserDialog1
            // 
            folderBrowserDialog1.ShowHiddenFiles = true;
            // 
            // button_FolderSelect
            // 
            button_FolderSelect.Location = new Point(12, 52);
            button_FolderSelect.Name = "button_FolderSelect";
            button_FolderSelect.Size = new Size(112, 34);
            button_FolderSelect.TabIndex = 4;
            button_FolderSelect.Text = "选择文件夹";
            button_FolderSelect.UseVisualStyleBackColor = true;
            button_FolderSelect.MouseDown += button_FolderSelect_MouseDown;
            // 
            // saveFileDialog1
            // 
            saveFileDialog1.DefaultExt = "csv";
            saveFileDialog1.FileName = "unCHKTable";
            saveFileDialog1.Filter = "CSV表格|*.csv|所有文件|*.*";
            // 
            // button_CopyFile
            // 
            button_CopyFile.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button_CopyFile.Location = new Point(825, 12);
            button_CopyFile.Name = "button_CopyFile";
            button_CopyFile.Size = new Size(112, 34);
            button_CopyFile.TabIndex = 5;
            button_CopyFile.Text = "复制文件";
            button_CopyFile.UseVisualStyleBackColor = true;
            button_CopyFile.Click += button_CopyFile_Click;
            // 
            // checkBox_NotCopyUnknow
            // 
            checkBox_NotCopyUnknow.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            checkBox_NotCopyUnknow.AutoSize = true;
            checkBox_NotCopyUnknow.Location = new Point(825, 52);
            checkBox_NotCopyUnknow.Name = "checkBox_NotCopyUnknow";
            checkBox_NotCopyUnknow.Size = new Size(162, 28);
            checkBox_NotCopyUnknow.TabIndex = 6;
            checkBox_NotCopyUnknow.Text = "不复制未知文件";
            checkBox_NotCopyUnknow.UseVisualStyleBackColor = true;
            // 
            // timer_richTextBox_Refresh
            // 
            timer_richTextBox_Refresh.Enabled = true;
            timer_richTextBox_Refresh.Interval = 250;
            timer_richTextBox_Refresh.Tick += timer_richTextBox_Refresh_Tick;
            // 
            // progressBar1
            // 
            progressBar1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            progressBar1.Location = new Point(16, 547);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(1039, 34);
            progressBar1.Step = 1;
            progressBar1.TabIndex = 7;
            // 
            // z
            // 
            z.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            z.AutoSize = true;
            z.Location = new Point(982, 560);
            z.Name = "z";
            z.Size = new Size(73, 24);
            z.TabIndex = 8;
            z.Text = "z侏罗纪";
            z.Click += z_Click;
            // 
            // button_CopyStop
            // 
            button_CopyStop.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button_CopyStop.Location = new Point(943, 12);
            button_CopyStop.Name = "button_CopyStop";
            button_CopyStop.Size = new Size(112, 34);
            button_CopyStop.TabIndex = 9;
            button_CopyStop.Text = "终止复制";
            button_CopyStop.UseVisualStyleBackColor = true;
            button_CopyStop.Click += button_CopyStop_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(11F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1067, 593);
            Controls.Add(button_CopyStop);
            Controls.Add(z);
            Controls.Add(progressBar1);
            Controls.Add(checkBox_NotCopyUnknow);
            Controls.Add(button_CopyFile);
            Controls.Add(button_FolderSelect);
            Controls.Add(tabControl_Main);
            Controls.Add(button_execute);
            Controls.Add(button_FileSelect);
            Name = "Form1";
            Text = "unCHK";
            ((System.ComponentModel.ISupportInitialize)dataGridView_FilesInfo).EndInit();
            tabControl_Main.ResumeLayout(false);
            tabPage_Log.ResumeLayout(false);
            tabPage_Log.PerformLayout();
            contextMenuStrip_RichTextBox.ResumeLayout(false);
            tabPage_FileInfo.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button_FileSelect;
        private OpenFileDialog openFileDialog1;
        private Button button_execute;
        private DataGridView dataGridView_FilesInfo;
        private TabControl tabControl_Main;
        private TabPage tabPage_Log;
        private TabPage tabPage_FileInfo;
        private RichTextBox richTextBox_Log;
        private FolderBrowserDialog folderBrowserDialog1;
        private Button button_FolderSelect;
        private ContextMenuStrip contextMenuStrip_RichTextBox;
        private ToolStripMenuItem 清除ToolStripMenuItem;
        private DataGridViewTextBoxColumn Column_ExtensionName;
        private DataGridViewTextBoxColumn Column_FileName;
        private DataGridViewTextBoxColumn Column_FilePath;
        private Button button_Import;
        private Button button_table_export;
        private SaveFileDialog saveFileDialog1;
        private Button button_CopyFile;
        private CheckBox checkBox_NotCopyUnknow;
        private System.Windows.Forms.Timer timer_richTextBox_Refresh;
        private CheckBox checkBox_LogInfo;
        private ProgressBar progressBar1;
        private Label z;
        private Button button_CopyStop;
    }
}
