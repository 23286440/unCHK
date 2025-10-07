using System.Diagnostics;
using System.Numerics;
using System.Text;
using System.Windows.Forms;
using unCHK.Module;

namespace unCHK
{
    public partial class Form1 : Form
    {
        private readonly Logger logger;
        private Thread? fileCopyThread = null;
        public Form1()
        {
            InitializeComponent();
            logger = new Logger(richTextBox_Log);
            FileHandDataBaseAsync();
        }

        private async void FileHandDataBaseAsync()
        {
            if (FileHandDataBase.fileHands.Count == 0)
            {
                logger.WriteLine("正在加载规则集FileHandDB.csv文件...");
                button_execute.Enabled = false;
                try
                {
                    await Task.Run(() => FileHandDataBase.Load("FileHandDB.csv"));
                    logger.WriteLine($"规则集加载完成，共加载{FileHandDataBase.fileHands.Count}条规则");
                }
                catch (Exception ex)
                {
                    logger.WriteLine($"无法加载规则集FileHandDB.csv文件:{ex.Message}", Logger.Level.Warning);
                }
                finally
                {
                    button_execute.Enabled = true;
                }
            }
        }
        private void button_FileSelect_MouseDown(object sender, MouseEventArgs e)
        {
            if (openFileDialog1.ShowDialog() != DialogResult.OK)
                return;
            AddFilesToGrid(openFileDialog1.FileNames);
        }
        private void button_FolderSelect_MouseDown(object sender, MouseEventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() != DialogResult.OK)
                return;
            try
            {
                string[] files = Directory.GetFiles(folderBrowserDialog1.SelectedPath, "*", SearchOption.AllDirectories);
                AddFilesToGrid(files);
            }
            catch (UnauthorizedAccessException ex)
            {
                logger.WriteLine($"权限不足:{ex.Message}", Logger.Level.Warning);
            }
            catch (Exception ex)
            {
                logger.WriteLine($"访问文件夹时出现错误:{ex.Message}", Logger.Level.Error);
            }
        }
        private void AddFilesToGrid(IEnumerable<string> files)
        {
            HashSet<string> validFiles = [.. dataGridView_FilesInfo.Rows
                    .Cast<DataGridViewRow>()
                    .Select(r => r.Cells["Column_FilePath"].Value?.ToString())];
            HashSet<string> inputFiles = [.. files];

            inputFiles.ExceptWith(validFiles);

            List<DataGridViewRow> rowsToAdd = [];
            foreach (string file in inputFiles)
            {
                DataGridViewRow row = new();
                row.CreateCells(dataGridView_FilesInfo);
                row.Cells[0].Value = string.Empty;
                row.Cells[1].Value = Path.GetFileName(file);
                row.Cells[2].Value = file;
                rowsToAdd.Add(row);
            }
            dataGridView_FilesInfo.Rows.AddRange([.. rowsToAdd]);
            logger.WriteLine($"已选择{dataGridView_FilesInfo.RowCount - 1}个文件");
        }
        private void button_execute_Click(object sender, EventArgs e)
        {
            logger.WriteLine($">>>开始执行文件类型识别");
            CheckFileExecuteAsync();
        }

        private async void CheckFileExecuteAsync()
        {
            try
            {
                button_execute.Enabled = false;
                dataGridView_FilesInfo.SuspendLayout();
                progressBar1.Value = 0;
                progressBar1.Maximum = dataGridView_FilesInfo.RowCount;

                var tasks = new List<Task>();
                foreach (DataGridViewRow row in dataGridView_FilesInfo.Rows)
                {
                    if (row.IsNewRow) continue;
                    string file = row.Cells["Column_FilePath"].Value?.ToString() ?? string.Empty;
                    var currentRow = row;
                    tasks.Add(Task.Run((Action)(() =>
                    {
                        try
                        {
                            string extension = FileHandDataBase.GetExtensionName(file);
                            extension = SpecialFileCheck(extension, file);
                            if (extension == FileHandDataBase.UNKnowFile)
                            {
                                if (checkBox_LogInfo.Checked)
                                    logger.WriteLine($"无法识别文件“{Path.GetFileName(file)}”的类型");
                            }
                            else
                            {
                                Invoke(() => currentRow.Cells["Column_ExtensionName"].Value = extension);
                                if (checkBox_LogInfo.Checked)
                                    logger.WriteLine($"{Path.GetFileName(file)} 识别为 {extension}");
                            }
                        }
                        catch (System.IO.FileNotFoundException ex)
                        {
                            logger.WriteLine($"找不到文件“{Path.GetFileName(file)}”：{ex.Message}", Logger.Level.Warning);
                        }
                        catch (System.IO.IOException ex)
                        {
                            logger.WriteLine($"无法读取文件“{Path.GetFileName(file)}”：{ex.Message}", Logger.Level.Warning);
                        }
                        catch (Exception ex)
                        {
                            logger.WriteLine($"判断文件“{Path.GetFileName(file)}”类型时出错：{ex.Message}", Logger.Level.Warning);
                        }
                        finally
                        {
                            Invoke(() => progressBar1.PerformStep());
                        }
                    })));
                }

                logger.WriteLine($"线程分配完毕");
                await Task.WhenAll(tasks);
                logger.WriteLine($"执行结束");
                progressBar1.Value = progressBar1.Maximum;
                tabControl_Main.SelectedTab = tabControl_Main.SelectedTab = tabPage_FileInfo;
            }
            catch (Exception ex)
            {
                logger.WriteLine($"执行过程中出现错误:{ex.Message}", Logger.Level.Error);
            }
            finally
            {
                button_execute.Enabled = true;
                dataGridView_FilesInfo.ResumeLayout();
            }
        }

        private string SpecialFileCheck(string extension, string file)
        {
            if (extension.Equals("[XOffice]", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    string xOfficeType = XOfficeFileTypeCheck.IsXOfficeFile(file);
                    if (xOfficeType != string.Empty)
                    {
                        extension = xOfficeType;
                    }
                }
                catch (System.IO.InvalidDataException)
                {
                    logger.WriteLine($"压缩包“{Path.GetFileName(file)}”已可能损坏", Logger.Level.Warning);
                    extension = FileHandDataBase.UNKnowFile;
                }
            }
            else if (extension.Equals("[OLE2]", StringComparison.OrdinalIgnoreCase))
            {
                string officeType = OfficeFileTypeCheck.GetOfficeFileType(file);
                if (officeType != string.Empty)
                {
                    extension = officeType;
                }
            }
            return extension;
        }

        private void 清除ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            richTextBox_Log.Clear();
        }

        private void button_table_export_Click(object sender, EventArgs e)
        {
            if (dataGridView_FilesInfo.RowCount <= 1)
            {
                logger.WriteLine("没有可导出的数据", Logger.Level.Warning);
                return;
            }
            if (saveFileDialog1.ShowDialog() != DialogResult.OK)
            {
                return;
            }
            try
            {
                using StreamWriter sw = new(saveFileDialog1.FileName, false, Encoding.UTF8);

                foreach (DataGridViewRow row in dataGridView_FilesInfo.Rows)
                {
                    if (row.IsNewRow) continue;
                    string[] cellValues = [.. row.Cells
                            .Cast<DataGridViewCell>()
                            .Select(cell => cell.Value?.ToString()?.Replace("\"", "\"\"") ?? string.Empty)];
                    sw.WriteLine($"\"{string.Join("\",\"", cellValues)}\"");
                }
                logger.WriteLine($"已成功导出到文件：{saveFileDialog1.FileName}");
            }
            catch (Exception ex)
            {
                logger.WriteLine($"导出文件时出现错误：{ex.Message}", Logger.Level.Error);
                tabControl_Main.SelectedTab = tabPage_Log;
            }

        }

        private void button_CopyFile_Click(object sender, EventArgs e)
        {
            if (folderBrowserDialog1.ShowDialog() != DialogResult.OK)
                return;
            if (dataGridView_FilesInfo.RowCount <= 1)
            {
                logger.WriteLine("没有可复制的文件", Logger.Level.Warning);
                return;
            }
            string targetFolder = folderBrowserDialog1.SelectedPath;
            IEnumerable<DataGridViewRow> fileInfos = dataGridView_FilesInfo.Rows
                .Cast<DataGridViewRow>()
                .Where(row => !row.IsNewRow &&
                    (!checkBox_NotCopyUnknow.Checked || row.Cells["Column_ExtensionName"].Value?.ToString() != string.Empty));

            fileCopyThread = new(() =>
            {
                try
                {
                    Invoke(() =>
                    {
                        button_CopyFile.Enabled = false;

                        progressBar1.Value = 0;
                        progressBar1.Maximum = fileInfos.Count();
                    });
                    CopyFiles(fileInfos, targetFolder);
                }
                catch (System.Threading.ThreadInterruptedException) { }
                catch (Exception ex)
                {
                    logger.WriteLine($"执行过程中出现错误:{ex.Message}", Logger.Level.Error);
                }
                finally
                {
                    Invoke(() =>
                    {
                        button_CopyFile.Enabled = true;
                        button_CopyStop.Enabled = false;
                        progressBar1.Value = progressBar1.Maximum;
                    });
                    logger.WriteLine("文件复制完成");
                }
            });
            fileCopyThread.Start();
            logger.WriteLine($"开始文件复制，共计文件{fileInfos.Count()}个");
        }

        private void CopyFiles(IEnumerable<DataGridViewRow> fileInfos, string targetFolder)
        {
            foreach (var row in fileInfos)
            {
                string filePath = row.Cells["Column_FilePath"].Value?.ToString() ?? string.Empty;
                string? extension = row.Cells["Column_ExtensionName"].Value?.ToString();
                if (string.IsNullOrWhiteSpace(extension) || extension == FileHandDataBase.UNKnowFile)
                    extension = Path.GetExtension(filePath).TrimStart('.');

                if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
                    continue;

                try
                {
                    string baseName = Path.GetFileNameWithoutExtension(filePath);
                    string ext = string.IsNullOrWhiteSpace(extension) ? Path.GetExtension(filePath).TrimStart('.') : extension;
                    string targetFilePath = Path.Combine(targetFolder, $"{baseName}.{ext}");
                    int copyIndex = 1;
                    while (File.Exists(targetFilePath))
                    {
                        targetFilePath = Path.Combine(targetFolder, $"{baseName}({copyIndex}).{ext}");
                        copyIndex++;
                    }
                    File.Copy(filePath, targetFilePath);
                    FileAttributes attributes = File.GetAttributes(targetFilePath);
                    if ((attributes & FileAttributes.Hidden) == FileAttributes.Hidden)
                    {
                        File.SetAttributes(targetFilePath, attributes & ~FileAttributes.Hidden);
                    }

                }
                catch (Exception ex)
                {
                    logger.WriteLine($"复制文件“{Path.GetFileName(filePath)}”时出现错误：{ex.Message}", Logger.Level.Warning);
                }
                Invoke(() => progressBar1.PerformStep());
            }
        }

        private void timer_richTextBox_Refresh_Tick(object sender, EventArgs e)
        {
            logger.FlushLogBuffer();
        }

        private void button_Import_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() != DialogResult.OK)
                return;

            dataGridView_FilesInfo.Rows.Clear();
            try
            {
                var rowsToAdd = new List<DataGridViewRow>();
                foreach (string line in File.ReadLines(openFileDialog1.FileName, Encoding.UTF8))
                {
                    var parts = CSVTools.ParseCsvLine(line);
                    DataGridViewRow row = new();
                    row.CreateCells(dataGridView_FilesInfo);
                    row.Cells[0].Value = parts.Count > 0 ? parts[0] : string.Empty;
                    row.Cells[1].Value = parts.Count > 1 ? parts[1] : string.Empty;
                    row.Cells[2].Value = parts.Count > 2 ? parts[2] : string.Empty;
                    rowsToAdd.Add(row);
                }
                dataGridView_FilesInfo.Rows.AddRange([.. rowsToAdd]);
            }
            catch (Exception ex)
            {
                logger.WriteLine($"导入文件时出现错误：{ex.Message}", Logger.Level.Error);
                tabControl_Main.SelectedTab = tabPage_Log;
            }
        }

        private void z_Click(object sender, EventArgs e)
        {
            UrlTool.OpenBrowser(@"https://space.bilibili.com/1927497544");
        }

        private void button_CopyStop_Click(object sender, EventArgs e)
        {
            if (fileCopyThread != null && fileCopyThread.IsAlive)
            {
                fileCopyThread.Interrupt();
                fileCopyThread = null;
                logger.WriteLine("已发送终止请求", Logger.Level.Info);
                button_CopyFile.Enabled = true;
                progressBar1.Value = progressBar1.Maximum;
            }
        }
    }
}
