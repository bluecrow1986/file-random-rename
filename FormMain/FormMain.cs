using BackupClient.Consts;
using BackupClient.Model;
using FormMain.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FormMain
{
    public partial class FormMain : Form
    {
        // 后台任务取消令牌
        private CancellationTokenSource _cancellationTokenSource;

        // 保存需要修改的文件列表
        List<RenameFile> fileList;

        // 完成数
        int finishedCout = 0;

        public FormMain()
        {
            InitializeComponent();
            this.Load += FormMain_Load;
            btnBeginRename.Click += async (s, e) => await StartRenameAsync();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            // 初始化控件
            SetupColumns();
        }

        private void btnSelectDic_Click(object sender, EventArgs e)
        {
            using (var folderDialog = new FolderBrowserDialog())
            {
                folderDialog.Description = "选择要浏览的文件夹";

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    txtFolderPath.Text = folderDialog.SelectedPath;
                    LoadFiles(folderDialog.SelectedPath);
                }
            }
        }

   

        private void SetupColumns()
        {
            lvFiles.View = View.Details;
            lvFiles.FullRowSelect = true;
            lvFiles.GridLines = true;

            lvFiles.Columns.Add("名称", 150);
            lvFiles.Columns.Add("修改后名称", 250);
            lvFiles.Columns.Add("类型", 100);
            lvFiles.Columns.Add("子目录", 150);
            lvFiles.Columns.Add("完整路径", 400);
            lvFiles.Columns.Add("大小", 100);
            lvFiles.Columns.Add("修改时间", 150);
            //lvFiles.Columns[0].Width = -1;
            //lvFiles.Columns[1].Width = -2;
            //lvFiles.Columns[2].Width = -2;
            //lvFiles.Columns[3].Width = -2;
            //lvFiles.Columns[4].Width = -2;
            //lvFiles.Columns[5].Width = -2;

        }

        private void LoadFiles(string folderPath)
        {
            if (!Directory.Exists(folderPath))
            {
                MessageBox.Show("文件夹不存在！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lvFiles.Items.Clear();
            lblStatus.Text = "正在加载文件...";
            //progressBar.Visible = true;
            //progressBar.Style = ProgressBarStyle.Marquee;
            Application.DoEvents();

            try
            {
                var files = Directory.GetFiles(folderPath);
                string[] dirs = Directory.GetDirectories(folderPath);
                HashSet<string> dirSet = new HashSet<string>();
                foreach (var item in dirs)
                {
                    dirSet.Add(item);
                }
                string rootPath = folderPath.TrimEnd(Path.DirectorySeparatorChar);
                int fileCount = 0;
                string[] pres = StringHelper.GenerateArray(files.Length, 3);
                for (int i = 0; i < files.Length; i++)
                {
                    string file = files[i];
                    AddFileToList(file, rootPath, FileTypeEnum.File, pres[i]);
                    fileCount++;
                    string directoryName = Path.GetDirectoryName(file);
                    if (dirSet.Contains(directoryName))
                    {
                        dirSet.Remove(directoryName);
                    }

                    // 每处理100个文件更新一次状态
                    if (fileCount % 100 == 0)
                    {
                        lblStatus.Text = $"已加载 {fileCount} 个文件...";
                        Application.DoEvents();
                    }
                }
                // 先屏蔽文件夹
                //foreach (var item in dirSet)
                //{
                //    AddFileToList(item, rootPath, FileTypeEnum.Directory);
                //}
                lblStatus.Text = $"找到 {fileCount} 个文件";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载文件时出错: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            //finally
            //{
            //    progressBar.Visible = false;
            //}
        }


        private void AddFileToList(string filePath, string rootPath, FileTypeEnum fileType, string index = "")
        {
            string fileTypeDesc = "";
            ListViewItem item = null;
            switch (fileType)
            {
                case FileTypeEnum.Directory:
                    // 先屏蔽文件夹
                    //item = new ListViewItem(filePath.Substring(filePath.LastIndexOf(Path.DirectorySeparatorChar) + 1));
                    //item.SubItems.Add(fileType.ToString());
                    //item.SubItems.Add("");
                    //item.SubItems.Add(GetRelativePath(filePath, rootPath));
                    //item.SubItems.Add(filePath);

                    break;
                default:
                    fileTypeDesc = "文件";
                    var fileInfo = new FileInfo(filePath);
                    string fileName = fileInfo.Name;
                    string relativePath = GetRelativePath(fileInfo.DirectoryName, rootPath);
                    string size = FormatFileSize(fileInfo.Length);
                    string modified = fileInfo.LastWriteTime.ToString("yyyy-MM-dd HH:mm");

                    item = new ListViewItem(fileName);
                    item.SubItems.Add(string.IsNullOrEmpty(index) ? fileName : index + "." + fileName);
                    item.SubItems.Add(fileTypeDesc);
                    item.SubItems.Add(relativePath);
                    item.SubItems.Add(filePath);
                    item.SubItems.Add(size);
                    item.SubItems.Add(modified);

                    // 根据文件类型设置图标
                    //if (fileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                    //{
                    //    item.ImageIndex = 1;
                    //}
                    //else if (fileName.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                    //         fileName.EndsWith(".png", StringComparison.OrdinalIgnoreCase) ||
                    //         fileName.EndsWith(".gif", StringComparison.OrdinalIgnoreCase))
                    //{
                    //    item.ImageIndex = 2;
                    //}
                    //else if (fileName.EndsWith(".doc", StringComparison.OrdinalIgnoreCase) ||
                    //         fileName.EndsWith(".docx", StringComparison.OrdinalIgnoreCase))
                    //{
                    //    item.ImageIndex = 3;
                    //}
                    //else if (fileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                    //{
                    //    item.ImageIndex = 4;
                    //}
                    //else
                    //{
                    //    item.ImageIndex = 0;
                    //}
                    break;
            }
            lvFiles.Items.Add(item);
        }

        private string GetRelativePath(string directoryPath, string rootPath)
        {
            if (directoryPath.Equals(rootPath, StringComparison.OrdinalIgnoreCase))
                return "(根目录)";

            if (directoryPath.StartsWith(rootPath, StringComparison.OrdinalIgnoreCase))
            {
                return directoryPath.Substring(rootPath.Length + 1);
            }

            return directoryPath;
        }

        private string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            int order = 0;
            double len = bytes;

            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len /= 1024;
            }

            return $"{len:0.##} {sizes[order]}";
        }

        private void btnRemoveFile_Click(object sender, EventArgs e)
        {
            if (lvFiles.SelectedItems.Count > 0)
            {
                foreach (ListViewItem item in lvFiles.SelectedItems)
                {
                    lvFiles.Items.Remove(item);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lvFiles.Items.Clear();
        }

        private void btnAddFiles_Click(object sender, EventArgs e)
        {
            // 暂未实现添加随机数命名
            //using (OpenFileDialog openFileDialog = new OpenFileDialog())
            //{
            //    openFileDialog.Multiselect = true;
            //    if (openFileDialog.ShowDialog() == DialogResult.OK)
            //    {
            //        foreach (string fileName in openFileDialog.FileNames)
            //        {
            //            bool flag = true;
            //            foreach (ListViewItem item in lvFiles.Items)
            //            {
            //                // 根据完整路径判断
            //                if (item.SubItems[2].Text.Equals(fileName))
            //                {
            //                    flag = false;
            //                    break;
            //                }
            //            }
            //            if (flag)
            //            {
            //                AddFileToList(fileName, fileName.Substring(0, fileName.LastIndexOf(Path.DirectorySeparatorChar)), FileTypeEnum.File);
            //            }
            //        }
            //    }
            //}
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtFolderPath.Text))
            {
                LoadFiles(txtFolderPath.Text);
            }
        }

        private async Task StartRenameAsync()
        {
            if (lvFiles.Items.Count == 0)
            {
                MessageBox.Show("请先添加要修改的文件。");
                return;
            }
            // 初始化取消令牌
            _cancellationTokenSource = new CancellationTokenSource();
            var cancellationToken = _cancellationTokenSource.Token;
            // 创建进度报告器（自动捕获UI上下文）
            var progress = new Progress<int>(value =>
            {
                progressBar.Value = value;
                lblStatus.Text = $"已完成: {value} %";
            });
            // 禁用按钮，防止重复操作
            btnBeginRename.Enabled = false;
            btnCancel.Enabled = true;
            btnAddFiles.Enabled = false;
            btnRemoveFile.Enabled = false;
            try
            {
                fileList = new List<RenameFile>();
                foreach (ListViewItem item in lvFiles.Items)
                {
                    fileList.Add(new RenameFile(item.SubItems[4].Text, item.SubItems[1].Text));
                }

                // 启动异步任务
                await Task.Run(() => LongRunningOperation(progress, cancellationToken), cancellationToken);

            }
            catch (Exception ex)
            {
                MessageBox.Show($"修改过程中出现错误: {ex.Message}");
            }
            finally
            {
                // 恢复界面
                btnBeginRename.Enabled = true;
                btnCancel.Enabled = false;
                btnAddFiles.Enabled = true;
                btnRemoveFile.Enabled = true;
                MessageBox.Show($"已经完成重命名: {finishedCout} 个文件!");
            }
        }
        private void LongRunningOperation(IProgress<int> progress, CancellationToken cancellationToken)
        {
            //for (int i = 0; i <= 100; i++)
            //{
            //    // 检查是否请求取消
            //    cancellationToken.ThrowIfCancellationRequested();

            //    // 模拟耗时操作
            //    System.Threading.Thread.Sleep(50);

            //    // 报告进度（自动封送到UI线程）
            //    progress?.Report(i);
            //}
            if (fileList.Count == 0)
            {
                MessageBox.Show("请先添加要修改的文件。");
                return;
            }
            // 计数复位
            finishedCout = 0;
            // 获取进度
            int process = 0;
            // 开始修改
            for (int i = 0; i < fileList.Count; i++)
            {
                // 检查是否请求取消
                cancellationToken.ThrowIfCancellationRequested();
                FileHelper.RenameFile(fileList[i].Path, fileList[i].Name);
                // 报告进度（自动封送到UI线程）
                process = i * 100 / lvFiles.Items.Count + 1;
                progress?.Report(process > 100 ? 100 : process);
                finishedCout++;
            }
        }

        private void CancelLongProcess()
        {
            _cancellationTokenSource?.Cancel();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            CancelLongProcess();
        }
    }
}
