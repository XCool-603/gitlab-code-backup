namespace GhorgBackup
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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

        #region Windows 窗体设计器生成的代码

        private void InitializeComponent()
        {
            header = new AntdUI.PageHeader();
            panelBody = new AntdUI.Panel();
            gridMain = new AntdUI.GridPanel();
            stackSettings = new AntdUI.StackPanel();
            panelServer = new AntdUI.Panel();
            gridServer = new AntdUI.GridPanel();
            lblBaseUrl = new AntdUI.Label();
            inputBaseUrl = new AntdUI.Input();
            btnVerify = new AntdUI.Button();
            lblToken = new AntdUI.Label();
            inputToken = new AntdUI.Input();
            btnTokenClear = new AntdUI.Button();
            flowToken = new AntdUI.FlowPanel();
            cbRememberToken = new AntdUI.Checkbox();
            lblTokenHint = new AntdUI.Label();
            panelTarget = new AntdUI.Panel();
            gridTarget = new AntdUI.GridPanel();
            lblBackupDir = new AntdUI.Label();
            inputBackupDir = new AntdUI.Input();
            btnBrowse = new AntdUI.Button();
            btnOpenDir = new AntdUI.Button();
            lblScope = new AntdUI.Label();
            selectScope = new AntdUI.Select();
            lblTargetPath = new AntdUI.Label();
            inputTargetPath = new AntdUI.Input();
            lblTargetHint = new AntdUI.Label();
            panelOptions = new AntdUI.Panel();
            gridOptions = new AntdUI.GridPanel();
            flowOptions = new AntdUI.FlowPanel();
            cbBackupMode = new AntdUI.Checkbox();
            cbPreserveDir = new AntdUI.Checkbox();
            cbCloneWiki = new AntdUI.Checkbox();
            cbFetchLfs = new AntdUI.Checkbox();
            cbSubmodules = new AntdUI.Checkbox();
            cbSkipArchived = new AntdUI.Checkbox();
            cbSkipForks = new AntdUI.Checkbox();
            cbSharedProjects = new AntdUI.Checkbox();
            cbInsecureTls = new AntdUI.Checkbox();
            cbDryRun = new AntdUI.Checkbox();
            cbNoDirSize = new AntdUI.Checkbox();
            cbExportSource = new AntdUI.Checkbox();
            lblConcurrency = new AntdUI.Label();
            numConcurrency = new AntdUI.InputNumber();
            lblProtocol = new AntdUI.Label();
            selectProtocol = new AntdUI.Select();
            panelFilter = new AntdUI.Panel();
            gridFilter = new AntdUI.GridPanel();
            lblMatchRegex = new AntdUI.Label();
            inputMatchRegex = new AntdUI.Input();
            lblExcludeRegex = new AntdUI.Label();
            inputExcludeRegex = new AntdUI.Input();
            lblGroupMatchRegex = new AntdUI.Label();
            inputGroupMatchRegex = new AntdUI.Input();
            lblGroupExcludeRegex = new AntdUI.Label();
            inputGroupExcludeRegex = new AntdUI.Input();
            lblFilterHint = new AntdUI.Label();
            panelBottom = new AntdUI.Panel();
            gridBottom = new AntdUI.GridPanel();
            flowActions = new AntdUI.FlowPanel();
            btnStart = new AntdUI.Button();
            btnStop = new AntdUI.Button();
            btnClearLog = new AntdUI.Button();
            lblStatus = new AntdUI.Label();
            progressRun = new AntdUI.Progress();
            inputLog = new AntdUI.Input();
            header.SuspendLayout();
            panelBody.SuspendLayout();
            gridMain.SuspendLayout();
            stackSettings.SuspendLayout();
            panelServer.SuspendLayout();
            gridServer.SuspendLayout();
            flowToken.SuspendLayout();
            panelTarget.SuspendLayout();
            gridTarget.SuspendLayout();
            panelOptions.SuspendLayout();
            gridOptions.SuspendLayout();
            flowOptions.SuspendLayout();
            panelFilter.SuspendLayout();
            gridFilter.SuspendLayout();
            panelBottom.SuspendLayout();
            gridBottom.SuspendLayout();
            flowActions.SuspendLayout();
            SuspendLayout();
            // 
            // header
            // 
            header.DividerShow = true;
            header.Dock = System.Windows.Forms.DockStyle.Top;
            header.DragMove = true;
            header.IconSvg = "GitlabOutlined";
            header.Location = new System.Drawing.Point(0, 0);
            header.Name = "header";
            header.ShowButton = true;
            header.ShowIcon = true;
            header.Size = new System.Drawing.Size(1040, 48);
            header.SubText = "ghorg 图形外壳";
            header.TabIndex = 0;
            header.Text = "GitLab 代码备份";
            // 
            // panelBody
            // 
            panelBody.Controls.Add(gridMain);
            panelBody.Dock = System.Windows.Forms.DockStyle.Fill;
            panelBody.InnerPadding = new System.Windows.Forms.Padding(12);
            panelBody.Location = new System.Drawing.Point(0, 48);
            panelBody.Name = "panelBody";
            panelBody.Radius = 0;
            panelBody.Size = new System.Drawing.Size(1040, 812);
            panelBody.TabIndex = 1;
            // 
            // gridMain
            // 
            gridMain.Dock = System.Windows.Forms.DockStyle.Fill;
            gridMain.Gap = 10;
            gridMain.Location = new System.Drawing.Point(12, 12);
            gridMain.Name = "gridMain";
            gridMain.Size = new System.Drawing.Size(1016, 788);
            gridMain.Span = "fill:fill;40%:fill";
            gridMain.TabIndex = 0;
            // 
            // stackSettings
            // 
            stackSettings.AutoScroll = true;
            stackSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            stackSettings.Gap = 10;
            stackSettings.Location = new System.Drawing.Point(10, 10);
            stackSettings.Name = "stackSettings";
            stackSettings.Size = new System.Drawing.Size(996, 418);
            stackSettings.TabIndex = 0;
            stackSettings.Vertical = true;
            // 
            // panelServer
            // 
            panelServer.BorderWidth = 1F;
            panelServer.Controls.Add(gridServer);
            panelServer.Dock = System.Windows.Forms.DockStyle.Top;
            panelServer.InnerPadding = new System.Windows.Forms.Padding(12);
            panelServer.Location = new System.Drawing.Point(0, 0);
            panelServer.Name = "panelServer";
            panelServer.Radius = 10;
            panelServer.Size = new System.Drawing.Size(986, 168);
            panelServer.TabIndex = 0;
            // 
            // gridServer
            // 
            gridServer.Dock = System.Windows.Forms.DockStyle.Fill;
            gridServer.Gap = 4;
            gridServer.Location = new System.Drawing.Point(0, 0);
            gridServer.Name = "gridServer";
            gridServer.Size = new System.Drawing.Size(962, 144);
            gridServer.Span = "35%:12% fill 10%;35%:12% fill 10%;30%:fill";
            gridServer.TabIndex = 0;
            // 
            // lblBaseUrl
            // 
            lblBaseUrl.Dock = System.Windows.Forms.DockStyle.Fill;
            lblBaseUrl.Location = new System.Drawing.Point(0, 0);
            lblBaseUrl.Name = "lblBaseUrl";
            lblBaseUrl.Size = new System.Drawing.Size(102, 42);
            lblBaseUrl.TabIndex = 0;
            lblBaseUrl.Text = "GitLab 地址";
            lblBaseUrl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // inputBaseUrl
            // 
            inputBaseUrl.AllowClear = true;
            inputBaseUrl.Dock = System.Windows.Forms.DockStyle.Fill;
            inputBaseUrl.Location = new System.Drawing.Point(0, 0);
            inputBaseUrl.Name = "inputBaseUrl";
            inputBaseUrl.PlaceholderText = "https://gitlab.example.com";
            inputBaseUrl.PrefixSvg = "LinkOutlined";
            inputBaseUrl.Size = new System.Drawing.Size(100, 42);
            inputBaseUrl.TabIndex = 1;
            // 
            // btnVerify
            // 
            btnVerify.Dock = System.Windows.Forms.DockStyle.Fill;
            btnVerify.Location = new System.Drawing.Point(0, 0);
            btnVerify.Name = "btnVerify";
            btnVerify.Size = new System.Drawing.Size(84, 42);
            btnVerify.TabIndex = 2;
            btnVerify.Text = "验证令牌";
            btnVerify.Click += btnVerify_Click;
            // 
            // lblToken
            // 
            lblToken.Dock = System.Windows.Forms.DockStyle.Fill;
            lblToken.Location = new System.Drawing.Point(0, 0);
            lblToken.Name = "lblToken";
            lblToken.Size = new System.Drawing.Size(102, 42);
            lblToken.TabIndex = 3;
            lblToken.Text = "访问令牌";
            lblToken.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // inputToken
            // 
            inputToken.Dock = System.Windows.Forms.DockStyle.Fill;
            inputToken.Location = new System.Drawing.Point(0, 0);
            inputToken.Name = "inputToken";
            inputToken.PlaceholderText = "Personal Access Token（read_api + read_repository）";
            inputToken.PrefixSvg = "KeyOutlined";
            inputToken.Size = new System.Drawing.Size(100, 42);
            inputToken.TabIndex = 4;
            inputToken.UseSystemPasswordChar = true;
            // 
            // btnTokenClear
            // 
            btnTokenClear.Dock = System.Windows.Forms.DockStyle.Fill;
            btnTokenClear.Location = new System.Drawing.Point(0, 0);
            btnTokenClear.Name = "btnTokenClear";
            btnTokenClear.Size = new System.Drawing.Size(84, 42);
            btnTokenClear.TabIndex = 5;
            btnTokenClear.Text = "清除";
            btnTokenClear.Click += btnTokenClear_Click;
            // 
            // flowToken
            // 
            flowToken.Align = AntdUI.TAlignFlow.LeftCenter;
            // 注意：FlowPanel 的布局顺序与 Controls 添加顺序相反，这里按“倒序”添加以得到期望的显示顺序
            flowToken.Controls.Add(lblTokenHint);
            flowToken.Controls.Add(cbRememberToken);
            flowToken.Dock = System.Windows.Forms.DockStyle.Fill;
            flowToken.Gap = 16;
            flowToken.Location = new System.Drawing.Point(0, 0);
            flowToken.Name = "flowToken";
            flowToken.Size = new System.Drawing.Size(100, 26);
            flowToken.TabIndex = 6;
            // 
            // cbRememberToken
            // 
            cbRememberToken.Height = 26;
            cbRememberToken.Location = new System.Drawing.Point(0, 0);
            cbRememberToken.Name = "cbRememberToken";
            cbRememberToken.Size = new System.Drawing.Size(230, 26);
            cbRememberToken.TabIndex = 0;
            cbRememberToken.Text = "记住令牌（Windows 加密保存）";
            // 
            // lblTokenHint
            // 
            lblTokenHint.Height = 26;
            lblTokenHint.Location = new System.Drawing.Point(0, 0);
            lblTokenHint.Name = "lblTokenHint";
            lblTokenHint.Size = new System.Drawing.Size(460, 26);
            lblTokenHint.TabIndex = 1;
            lblTokenHint.Text = "建议使用只读专用账号：scope 选 read_api + read_repository（或 api）";
            lblTokenHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelTarget
            // 
            panelTarget.BorderWidth = 1F;
            panelTarget.Controls.Add(gridTarget);
            panelTarget.Dock = System.Windows.Forms.DockStyle.Top;
            panelTarget.InnerPadding = new System.Windows.Forms.Padding(12);
            panelTarget.Location = new System.Drawing.Point(0, 168);
            panelTarget.Name = "panelTarget";
            panelTarget.Radius = 10;
            panelTarget.Size = new System.Drawing.Size(986, 204);
            panelTarget.TabIndex = 1;
            // 
            // gridTarget
            // 
            gridTarget.Dock = System.Windows.Forms.DockStyle.Fill;
            gridTarget.Gap = 4;
            gridTarget.Location = new System.Drawing.Point(0, 0);
            gridTarget.Name = "gridTarget";
            gridTarget.Size = new System.Drawing.Size(962, 180);
            gridTarget.Span = "27%:12% fill 10% 10%;27%:12% fill;27%:12% fill;19%:fill";
            gridTarget.TabIndex = 0;
            // 
            // lblBackupDir
            // 
            lblBackupDir.Dock = System.Windows.Forms.DockStyle.Fill;
            lblBackupDir.Location = new System.Drawing.Point(0, 0);
            lblBackupDir.Name = "lblBackupDir";
            lblBackupDir.Size = new System.Drawing.Size(102, 42);
            lblBackupDir.TabIndex = 0;
            lblBackupDir.Text = "备份目录";
            lblBackupDir.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // inputBackupDir
            // 
            inputBackupDir.AllowClear = true;
            inputBackupDir.Dock = System.Windows.Forms.DockStyle.Fill;
            inputBackupDir.Location = new System.Drawing.Point(0, 0);
            inputBackupDir.Name = "inputBackupDir";
            inputBackupDir.PlaceholderText = "D:\\backup\\gitlab 或 \\\\nas\\backup\\gitlab";
            inputBackupDir.PrefixSvg = "FolderOutlined";
            inputBackupDir.Size = new System.Drawing.Size(100, 42);
            inputBackupDir.TabIndex = 1;
            inputBackupDir.TextChanged += inputBackupDir_TextChanged;
            // 
            // btnBrowse
            // 
            btnBrowse.Dock = System.Windows.Forms.DockStyle.Fill;
            btnBrowse.Location = new System.Drawing.Point(0, 0);
            btnBrowse.Name = "btnBrowse";
            btnBrowse.Size = new System.Drawing.Size(84, 42);
            btnBrowse.TabIndex = 2;
            btnBrowse.Text = "浏览...";
            btnBrowse.Click += btnBrowse_Click;
            // 
            // btnOpenDir
            // 
            btnOpenDir.Dock = System.Windows.Forms.DockStyle.Fill;
            btnOpenDir.Location = new System.Drawing.Point(0, 0);
            btnOpenDir.Name = "btnOpenDir";
            btnOpenDir.Size = new System.Drawing.Size(84, 42);
            btnOpenDir.TabIndex = 3;
            btnOpenDir.Text = "打开目录";
            btnOpenDir.Click += btnOpenDir_Click;
            // 
            // lblScope
            // 
            lblScope.Dock = System.Windows.Forms.DockStyle.Fill;
            lblScope.Location = new System.Drawing.Point(0, 0);
            lblScope.Name = "lblScope";
            lblScope.Size = new System.Drawing.Size(102, 42);
            lblScope.TabIndex = 4;
            lblScope.Text = "备份范围";
            lblScope.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // selectScope
            // 
            selectScope.Dock = System.Windows.Forms.DockStyle.Fill;
            selectScope.Location = new System.Drawing.Point(0, 0);
            selectScope.Name = "selectScope";
            selectScope.PlaceholderText = "请选择备份范围";
            selectScope.Size = new System.Drawing.Size(100, 42);
            selectScope.TabIndex = 5;
            selectScope.SelectedIndexChanged += selectScope_SelectedIndexChanged;
            // 
            // lblTargetPath
            // 
            lblTargetPath.Dock = System.Windows.Forms.DockStyle.Fill;
            lblTargetPath.Location = new System.Drawing.Point(0, 0);
            lblTargetPath.Name = "lblTargetPath";
            lblTargetPath.Size = new System.Drawing.Size(102, 42);
            lblTargetPath.TabIndex = 6;
            lblTargetPath.Text = "组路径/用户名";
            lblTargetPath.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // inputTargetPath
            // 
            inputTargetPath.AllowClear = true;
            inputTargetPath.Dock = System.Windows.Forms.DockStyle.Fill;
            inputTargetPath.Location = new System.Drawing.Point(0, 0);
            inputTargetPath.Name = "inputTargetPath";
            inputTargetPath.PlaceholderText = "仅在“指定组/指定用户”时需要填写";
            inputTargetPath.Size = new System.Drawing.Size(100, 42);
            inputTargetPath.TabIndex = 7;
            // 
            // lblTargetHint
            // 
            lblTargetHint.Dock = System.Windows.Forms.DockStyle.Fill;
            lblTargetHint.Location = new System.Drawing.Point(0, 0);
            lblTargetHint.Name = "lblTargetHint";
            lblTargetHint.Size = new System.Drawing.Size(100, 26);
            lblTargetHint.TabIndex = 8;
            lblTargetHint.Text = "镜像（bare）仓库将保存在：<备份目录>\\<输出子目录>\\<组>\\<子组>\\<项目>";
            lblTargetHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelOptions
            // 
            panelOptions.BorderWidth = 1F;
            panelOptions.Controls.Add(gridOptions);
            panelOptions.Dock = System.Windows.Forms.DockStyle.Top;
            panelOptions.InnerPadding = new System.Windows.Forms.Padding(12);
            panelOptions.Location = new System.Drawing.Point(0, 382);
            panelOptions.Name = "panelOptions";
            panelOptions.Radius = 10;
            panelOptions.Size = new System.Drawing.Size(986, 264);
            panelOptions.TabIndex = 2;
            // 
            // gridOptions
            // 
            gridOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            gridOptions.Gap = 4;
            gridOptions.Location = new System.Drawing.Point(0, 0);
            gridOptions.Name = "gridOptions";
            gridOptions.Size = new System.Drawing.Size(962, 240);
            gridOptions.Span = "79%:fill;21%:12% 10% 12% fill";
            gridOptions.TabIndex = 0;
            // 
            // flowOptions
            // 
            flowOptions.Align = AntdUI.TAlignFlow.LeftCenter;
            // FlowPanel 的布局顺序与 Controls 添加顺序相反，按倒序添加
            flowOptions.Controls.Add(cbExportSource);
            flowOptions.Controls.Add(cbNoDirSize);
            flowOptions.Controls.Add(cbDryRun);
            flowOptions.Controls.Add(cbInsecureTls);
            flowOptions.Controls.Add(cbSharedProjects);
            flowOptions.Controls.Add(cbSkipForks);
            flowOptions.Controls.Add(cbSkipArchived);
            flowOptions.Controls.Add(cbSubmodules);
            flowOptions.Controls.Add(cbFetchLfs);
            flowOptions.Controls.Add(cbCloneWiki);
            flowOptions.Controls.Add(cbPreserveDir);
            flowOptions.Controls.Add(cbBackupMode);
            flowOptions.Dock = System.Windows.Forms.DockStyle.Fill;
            flowOptions.Gap = 8;
            flowOptions.Location = new System.Drawing.Point(0, 0);
            flowOptions.Name = "flowOptions";
            flowOptions.Size = new System.Drawing.Size(100, 104);
            flowOptions.TabIndex = 0;
            // 
            // cbBackupMode
            // 
            cbBackupMode.Checked = true;
            cbBackupMode.Location = new System.Drawing.Point(0, 0);
            cbBackupMode.Name = "cbBackupMode";
            cbBackupMode.Size = new System.Drawing.Size(200, 26);
            cbBackupMode.TabIndex = 0;
            cbBackupMode.Text = "镜像备份（--backup）";
            // 
            // cbPreserveDir
            // 
            cbPreserveDir.Checked = true;
            cbPreserveDir.Location = new System.Drawing.Point(0, 0);
            cbPreserveDir.Name = "cbPreserveDir";
            cbPreserveDir.Size = new System.Drawing.Size(210, 26);
            cbPreserveDir.TabIndex = 1;
            cbPreserveDir.Text = "保留组目录结构（--preserve-dir）";
            // 
            // cbCloneWiki
            // 
            cbCloneWiki.Checked = true;
            cbCloneWiki.Location = new System.Drawing.Point(0, 0);
            cbCloneWiki.Name = "cbCloneWiki";
            cbCloneWiki.Size = new System.Drawing.Size(170, 26);
            cbCloneWiki.TabIndex = 2;
            cbCloneWiki.Text = "克隆 Wiki（--clone-wiki）";
            // 
            // cbFetchLfs
            // 
            cbFetchLfs.Checked = true;
            cbFetchLfs.Location = new System.Drawing.Point(0, 0);
            cbFetchLfs.Name = "cbFetchLfs";
            cbFetchLfs.Size = new System.Drawing.Size(200, 26);
            cbFetchLfs.TabIndex = 3;
            cbFetchLfs.Text = "拉取 LFS 文件（--fetch-git-lfs）";
            // 
            // cbSubmodules
            // 
            cbSubmodules.Location = new System.Drawing.Point(0, 0);
            cbSubmodules.Name = "cbSubmodules";
            cbSubmodules.Size = new System.Drawing.Size(190, 26);
            cbSubmodules.TabIndex = 4;
            cbSubmodules.Text = "包含子模块（--include-submodules）";
            // 
            // cbSkipArchived
            // 
            cbSkipArchived.Location = new System.Drawing.Point(0, 0);
            cbSkipArchived.Name = "cbSkipArchived";
            cbSkipArchived.Size = new System.Drawing.Size(200, 26);
            cbSkipArchived.TabIndex = 5;
            cbSkipArchived.Text = "跳过归档项目（--skip-archived）";
            // 
            // cbSkipForks
            // 
            cbSkipForks.Location = new System.Drawing.Point(0, 0);
            cbSkipForks.Name = "cbSkipForks";
            cbSkipForks.Size = new System.Drawing.Size(170, 26);
            cbSkipForks.TabIndex = 6;
            cbSkipForks.Text = "跳过 Fork（--skip-forks）";
            // 
            // cbSharedProjects
            // 
            cbSharedProjects.Checked = true;
            cbSharedProjects.Location = new System.Drawing.Point(0, 0);
            cbSharedProjects.Name = "cbSharedProjects";
            cbSharedProjects.Size = new System.Drawing.Size(260, 26);
            cbSharedProjects.TabIndex = 7;
            cbSharedProjects.Text = "包含共享项目（--gitlab-include-shared-projects）";
            // 
            // cbInsecureTls
            // 
            cbInsecureTls.Location = new System.Drawing.Point(0, 0);
            cbInsecureTls.Name = "cbInsecureTls";
            cbInsecureTls.Size = new System.Drawing.Size(250, 26);
            cbInsecureTls.TabIndex = 8;
            cbInsecureTls.Text = "忽略证书错误（--insecure-gitlab-client）";
            // 
            // cbDryRun
            // 
            cbDryRun.Location = new System.Drawing.Point(0, 0);
            cbDryRun.Name = "cbDryRun";
            cbDryRun.Size = new System.Drawing.Size(170, 26);
            cbDryRun.TabIndex = 9;
            cbDryRun.Text = "仅预览（--dry-run）";
            // 
            // cbNoDirSize
            // 
            cbNoDirSize.Checked = true;
            cbNoDirSize.Location = new System.Drawing.Point(0, 0);
            cbNoDirSize.Name = "cbNoDirSize";
            cbNoDirSize.Size = new System.Drawing.Size(210, 26);
            cbNoDirSize.TabIndex = 10;
            cbNoDirSize.Text = "跳过结尾大小统计（--no-dir-size）";
            // 
            // cbExportSource
            // 
            cbExportSource.Checked = true;
            cbExportSource.Location = new System.Drawing.Point(0, 0);
            cbExportSource.Name = "cbExportSource";
            cbExportSource.Size = new System.Drawing.Size(320, 26);
            cbExportSource.TabIndex = 11;
            cbExportSource.Text = "同时导出源码副本（镜像备份后生成工作副本）";
            // 
            // lblConcurrency
            // 
            lblConcurrency.Dock = System.Windows.Forms.DockStyle.Fill;
            lblConcurrency.Location = new System.Drawing.Point(0, 0);
            lblConcurrency.Name = "lblConcurrency";
            lblConcurrency.Size = new System.Drawing.Size(102, 42);
            lblConcurrency.TabIndex = 1;
            lblConcurrency.Text = "并发克隆数";
            lblConcurrency.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // numConcurrency
            // 
            numConcurrency.AlwaysShowControl = true;
            numConcurrency.Dock = System.Windows.Forms.DockStyle.Fill;
            numConcurrency.Location = new System.Drawing.Point(0, 0);
            numConcurrency.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numConcurrency.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numConcurrency.Name = "numConcurrency";
            numConcurrency.Size = new System.Drawing.Size(88, 42);
            numConcurrency.TabIndex = 2;
            numConcurrency.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // lblProtocol
            // 
            lblProtocol.Dock = System.Windows.Forms.DockStyle.Fill;
            lblProtocol.Location = new System.Drawing.Point(0, 0);
            lblProtocol.Name = "lblProtocol";
            lblProtocol.Size = new System.Drawing.Size(102, 42);
            lblProtocol.TabIndex = 3;
            lblProtocol.Text = "克隆协议";
            lblProtocol.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // selectProtocol
            // 
            selectProtocol.Dock = System.Windows.Forms.DockStyle.Fill;
            selectProtocol.Location = new System.Drawing.Point(0, 0);
            selectProtocol.Name = "selectProtocol";
            selectProtocol.Size = new System.Drawing.Size(100, 42);
            selectProtocol.TabIndex = 4;
            // 
            // panelFilter
            // 
            panelFilter.BorderWidth = 1F;
            panelFilter.Controls.Add(gridFilter);
            panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            panelFilter.InnerPadding = new System.Windows.Forms.Padding(12);
            panelFilter.Location = new System.Drawing.Point(0, 578);
            panelFilter.Name = "panelFilter";
            panelFilter.Radius = 10;
            panelFilter.Size = new System.Drawing.Size(986, 154);
            panelFilter.TabIndex = 3;
            // 
            // gridFilter
            // 
            gridFilter.Dock = System.Windows.Forms.DockStyle.Fill;
            gridFilter.Gap = 4;
            gridFilter.Location = new System.Drawing.Point(0, 0);
            gridFilter.Name = "gridFilter";
            gridFilter.Size = new System.Drawing.Size(962, 130);
            gridFilter.Span = "36%:14% fill 14% fill;36%:14% fill 14% fill;28%:fill";
            gridFilter.TabIndex = 0;
            // 
            // lblMatchRegex
            // 
            lblMatchRegex.Dock = System.Windows.Forms.DockStyle.Fill;
            lblMatchRegex.Location = new System.Drawing.Point(0, 0);
            lblMatchRegex.Name = "lblMatchRegex";
            lblMatchRegex.Size = new System.Drawing.Size(122, 42);
            lblMatchRegex.TabIndex = 0;
            lblMatchRegex.Text = "项目名包含正则";
            lblMatchRegex.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // inputMatchRegex
            // 
            inputMatchRegex.AllowClear = true;
            inputMatchRegex.Dock = System.Windows.Forms.DockStyle.Fill;
            inputMatchRegex.Location = new System.Drawing.Point(0, 0);
            inputMatchRegex.Name = "inputMatchRegex";
            inputMatchRegex.PlaceholderText = "如 ^app-  （对应 --match-regex）";
            inputMatchRegex.Size = new System.Drawing.Size(100, 42);
            inputMatchRegex.TabIndex = 1;
            // 
            // lblExcludeRegex
            // 
            lblExcludeRegex.Dock = System.Windows.Forms.DockStyle.Fill;
            lblExcludeRegex.Location = new System.Drawing.Point(0, 0);
            lblExcludeRegex.Name = "lblExcludeRegex";
            lblExcludeRegex.Size = new System.Drawing.Size(122, 42);
            lblExcludeRegex.TabIndex = 2;
            lblExcludeRegex.Text = "项目名排除正则";
            lblExcludeRegex.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // inputExcludeRegex
            // 
            inputExcludeRegex.AllowClear = true;
            inputExcludeRegex.Dock = System.Windows.Forms.DockStyle.Fill;
            inputExcludeRegex.Location = new System.Drawing.Point(0, 0);
            inputExcludeRegex.Name = "inputExcludeRegex";
            inputExcludeRegex.PlaceholderText = "如 ^test-  （对应 --exclude-match-regex）";
            inputExcludeRegex.Size = new System.Drawing.Size(100, 42);
            inputExcludeRegex.TabIndex = 3;
            // 
            // lblGroupMatchRegex
            // 
            lblGroupMatchRegex.Dock = System.Windows.Forms.DockStyle.Fill;
            lblGroupMatchRegex.Location = new System.Drawing.Point(0, 0);
            lblGroupMatchRegex.Name = "lblGroupMatchRegex";
            lblGroupMatchRegex.Size = new System.Drawing.Size(122, 42);
            lblGroupMatchRegex.TabIndex = 4;
            lblGroupMatchRegex.Text = "分组路径包含正则";
            lblGroupMatchRegex.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // inputGroupMatchRegex
            // 
            inputGroupMatchRegex.AllowClear = true;
            inputGroupMatchRegex.Dock = System.Windows.Forms.DockStyle.Fill;
            inputGroupMatchRegex.Location = new System.Drawing.Point(0, 0);
            inputGroupMatchRegex.Name = "inputGroupMatchRegex";
            inputGroupMatchRegex.PlaceholderText = "匹配 组/子组/项目 完整路径，如 ^team-a/";
            inputGroupMatchRegex.Size = new System.Drawing.Size(100, 42);
            inputGroupMatchRegex.TabIndex = 5;
            // 
            // lblGroupExcludeRegex
            // 
            lblGroupExcludeRegex.Dock = System.Windows.Forms.DockStyle.Fill;
            lblGroupExcludeRegex.Location = new System.Drawing.Point(0, 0);
            lblGroupExcludeRegex.Name = "lblGroupExcludeRegex";
            lblGroupExcludeRegex.Size = new System.Drawing.Size(122, 42);
            lblGroupExcludeRegex.TabIndex = 6;
            lblGroupExcludeRegex.Text = "分组路径排除正则";
            lblGroupExcludeRegex.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // inputGroupExcludeRegex
            // 
            inputGroupExcludeRegex.AllowClear = true;
            inputGroupExcludeRegex.Dock = System.Windows.Forms.DockStyle.Fill;
            inputGroupExcludeRegex.Location = new System.Drawing.Point(0, 0);
            inputGroupExcludeRegex.Name = "inputGroupExcludeRegex";
            inputGroupExcludeRegex.PlaceholderText = "如 ^sandbox/";
            inputGroupExcludeRegex.Size = new System.Drawing.Size(100, 42);
            inputGroupExcludeRegex.TabIndex = 7;
            // 
            // lblFilterHint
            // 
            lblFilterHint.Dock = System.Windows.Forms.DockStyle.Fill;
            lblFilterHint.Location = new System.Drawing.Point(0, 0);
            lblFilterHint.Name = "lblFilterHint";
            lblFilterHint.Size = new System.Drawing.Size(100, 26);
            lblFilterHint.TabIndex = 8;
            lblFilterHint.Text = "留空表示不过滤。正则为 Go 语法（RE2），项目名正则匹配项目名称，分组路径正则匹配 组/子组/项目 的完整路径。";
            lblFilterHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelBottom
            // 
            panelBottom.BorderWidth = 1F;
            panelBottom.Controls.Add(gridBottom);
            panelBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            panelBottom.InnerPadding = new System.Windows.Forms.Padding(12);
            panelBottom.Location = new System.Drawing.Point(0, 0);
            panelBottom.Name = "panelBottom";
            panelBottom.Radius = 10;
            panelBottom.Size = new System.Drawing.Size(100, 100);
            panelBottom.TabIndex = 1;
            // 
            // gridBottom
            // 
            gridBottom.Dock = System.Windows.Forms.DockStyle.Fill;
            gridBottom.Gap = 4;
            gridBottom.Location = new System.Drawing.Point(0, 0);
            gridBottom.Name = "gridBottom";
            gridBottom.Size = new System.Drawing.Size(100, 100);
            gridBottom.Span = "20%:fill;12%:fill;fill:fill";
            gridBottom.TabIndex = 0;
            // 
            // flowActions
            // 
            flowActions.Align = AntdUI.TAlignFlow.LeftCenter;
            // FlowPanel 的布局顺序与 Controls 添加顺序相反，按倒序添加
            flowActions.Controls.Add(lblStatus);
            flowActions.Controls.Add(btnClearLog);
            flowActions.Controls.Add(btnStop);
            flowActions.Controls.Add(btnStart);
            flowActions.Dock = System.Windows.Forms.DockStyle.Fill;
            flowActions.Gap = 10;
            flowActions.Location = new System.Drawing.Point(0, 0);
            flowActions.Name = "flowActions";
            flowActions.Size = new System.Drawing.Size(100, 32);
            flowActions.TabIndex = 0;
            // 
            // btnStart
            // 
            btnStart.IconSvg = "PlayCircleOutlined";
            btnStart.Location = new System.Drawing.Point(0, 0);
            btnStart.Name = "btnStart";
            btnStart.Size = new System.Drawing.Size(140, 32);
            btnStart.TabIndex = 0;
            btnStart.Text = "开始备份";
            btnStart.Type = AntdUI.TTypeMini.Primary;
            btnStart.Click += btnStart_Click;
            // 
            // btnStop
            // 
            btnStop.Enabled = false;
            btnStop.IconSvg = "StopOutlined";
            btnStop.Location = new System.Drawing.Point(0, 0);
            btnStop.Name = "btnStop";
            btnStop.Size = new System.Drawing.Size(100, 32);
            btnStop.TabIndex = 1;
            btnStop.Text = "停止";
            btnStop.Type = AntdUI.TTypeMini.Error;
            btnStop.Click += btnStop_Click;
            // 
            // btnClearLog
            // 
            btnClearLog.IconSvg = "ClearOutlined";
            btnClearLog.Location = new System.Drawing.Point(0, 0);
            btnClearLog.Name = "btnClearLog";
            btnClearLog.Size = new System.Drawing.Size(110, 32);
            btnClearLog.TabIndex = 2;
            btnClearLog.Text = "清空日志";
            btnClearLog.Click += btnClearLog_Click;
            // 
            // lblStatus
            // 
            lblStatus.Location = new System.Drawing.Point(0, 0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(440, 32);
            lblStatus.TabIndex = 3;
            lblStatus.Text = "就绪";
            lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // progressRun
            // 
            progressRun.Dock = System.Windows.Forms.DockStyle.Fill;
            progressRun.Location = new System.Drawing.Point(0, 0);
            progressRun.Name = "progressRun";
            progressRun.Size = new System.Drawing.Size(100, 16);
            progressRun.TabIndex = 1;
            progressRun.TextUnit = "";
            progressRun.UseSystemText = true;
            progressRun.ValueFormatChanged += progressRun_ValueFormatChanged;
            // 
            // inputLog
            // 
            inputLog.AcceptsEnter = false;
            inputLog.AcceptsTab = false;
            inputLog.AutoScroll = true;
            inputLog.Dock = System.Windows.Forms.DockStyle.Fill;
            inputLog.Font = new System.Drawing.Font("Consolas", 9.5F);
            inputLog.Location = new System.Drawing.Point(0, 0);
            inputLog.Multiline = true;
            inputLog.Name = "inputLog";
            inputLog.PlaceholderText = "运行日志将显示在这里…";
            inputLog.ReadOnly = true;
            inputLog.Size = new System.Drawing.Size(100, 100);
            inputLog.TabIndex = 2;
            inputLog.Variant = AntdUI.TVariant.Outlined;
            inputLog.WordWrap = false;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            ClientSize = new System.Drawing.Size(1000, 780);
            Controls.Add(panelBody);
            Controls.Add(header);
            Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            MinimumSize = new System.Drawing.Size(820, 600);
            Mode = AntdUI.TAMode.Auto;
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "GitLab 代码备份";
            FormClosing += MainForm_FormClosing;
            // 
            // GridPanel 单元映射（显式指定顺序，避免依赖控件添加顺序）
            // 
            gridMain.Controls.Add(stackSettings);
            gridMain.Controls.Add(panelBottom);
            gridMain.SetIndex(stackSettings, 0);
            gridMain.SetIndex(panelBottom, 1);
            gridServer.Controls.Add(lblBaseUrl);
            gridServer.Controls.Add(inputBaseUrl);
            gridServer.Controls.Add(btnVerify);
            gridServer.Controls.Add(lblToken);
            gridServer.Controls.Add(inputToken);
            gridServer.Controls.Add(btnTokenClear);
            gridServer.Controls.Add(flowToken);
            gridServer.SetIndex(lblBaseUrl, 0);
            gridServer.SetIndex(inputBaseUrl, 1);
            gridServer.SetIndex(btnVerify, 2);
            gridServer.SetIndex(lblToken, 3);
            gridServer.SetIndex(inputToken, 4);
            gridServer.SetIndex(btnTokenClear, 5);
            gridServer.SetIndex(flowToken, 6);
            gridTarget.Controls.Add(lblBackupDir);
            gridTarget.Controls.Add(inputBackupDir);
            gridTarget.Controls.Add(btnBrowse);
            gridTarget.Controls.Add(btnOpenDir);
            gridTarget.Controls.Add(lblScope);
            gridTarget.Controls.Add(selectScope);
            gridTarget.Controls.Add(lblTargetPath);
            gridTarget.Controls.Add(inputTargetPath);
            gridTarget.Controls.Add(lblTargetHint);
            gridTarget.SetIndex(lblBackupDir, 0);
            gridTarget.SetIndex(inputBackupDir, 1);
            gridTarget.SetIndex(btnBrowse, 2);
            gridTarget.SetIndex(btnOpenDir, 3);
            gridTarget.SetIndex(lblScope, 4);
            gridTarget.SetIndex(selectScope, 5);
            gridTarget.SetIndex(lblTargetPath, 6);
            gridTarget.SetIndex(inputTargetPath, 7);
            gridTarget.SetIndex(lblTargetHint, 8);
            gridOptions.Controls.Add(flowOptions);
            gridOptions.Controls.Add(lblConcurrency);
            gridOptions.Controls.Add(numConcurrency);
            gridOptions.Controls.Add(lblProtocol);
            gridOptions.Controls.Add(selectProtocol);
            gridOptions.SetIndex(flowOptions, 0);
            gridOptions.SetIndex(lblConcurrency, 1);
            gridOptions.SetIndex(numConcurrency, 2);
            gridOptions.SetIndex(lblProtocol, 3);
            gridOptions.SetIndex(selectProtocol, 4);
            gridFilter.Controls.Add(lblMatchRegex);
            gridFilter.Controls.Add(inputMatchRegex);
            gridFilter.Controls.Add(lblExcludeRegex);
            gridFilter.Controls.Add(inputExcludeRegex);
            gridFilter.Controls.Add(lblGroupMatchRegex);
            gridFilter.Controls.Add(inputGroupMatchRegex);
            gridFilter.Controls.Add(lblGroupExcludeRegex);
            gridFilter.Controls.Add(inputGroupExcludeRegex);
            gridFilter.Controls.Add(lblFilterHint);
            gridFilter.SetIndex(lblMatchRegex, 0);
            gridFilter.SetIndex(inputMatchRegex, 1);
            gridFilter.SetIndex(lblExcludeRegex, 2);
            gridFilter.SetIndex(inputExcludeRegex, 3);
            gridFilter.SetIndex(lblGroupMatchRegex, 4);
            gridFilter.SetIndex(inputGroupMatchRegex, 5);
            gridFilter.SetIndex(lblGroupExcludeRegex, 6);
            gridFilter.SetIndex(inputGroupExcludeRegex, 7);
            gridFilter.SetIndex(lblFilterHint, 8);
            gridBottom.Controls.Add(flowActions);
            gridBottom.Controls.Add(progressRun);
            gridBottom.Controls.Add(inputLog);
            gridBottom.SetIndex(flowActions, 0);
            gridBottom.SetIndex(progressRun, 1);
            gridBottom.SetIndex(inputLog, 2);
            stackSettings.Controls.Add(panelFilter);
            stackSettings.Controls.Add(panelOptions);
            stackSettings.Controls.Add(panelTarget);
            stackSettings.Controls.Add(panelServer);
            gridBottom.ResumeLayout(false);
            flowActions.ResumeLayout(false);
            panelBottom.ResumeLayout(false);
            gridFilter.ResumeLayout(false);
            panelFilter.ResumeLayout(false);
            flowOptions.ResumeLayout(false);
            gridOptions.ResumeLayout(false);
            panelOptions.ResumeLayout(false);
            gridTarget.ResumeLayout(false);
            panelTarget.ResumeLayout(false);
            flowToken.ResumeLayout(false);
            gridServer.ResumeLayout(false);
            panelServer.ResumeLayout(false);
            stackSettings.ResumeLayout(false);
            gridMain.ResumeLayout(false);
            panelBody.ResumeLayout(false);
            header.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private AntdUI.PageHeader header;
        private AntdUI.Panel panelBody;
        private AntdUI.GridPanel gridMain;
        private AntdUI.StackPanel stackSettings;
        private AntdUI.Panel panelServer;
        private AntdUI.GridPanel gridServer;
        private AntdUI.Label lblBaseUrl;
        private AntdUI.Input inputBaseUrl;
        private AntdUI.Button btnVerify;
        private AntdUI.Label lblToken;
        private AntdUI.Input inputToken;
        private AntdUI.Button btnTokenClear;
        private AntdUI.FlowPanel flowToken;
        private AntdUI.Checkbox cbRememberToken;
        private AntdUI.Label lblTokenHint;
        private AntdUI.Panel panelTarget;
        private AntdUI.GridPanel gridTarget;
        private AntdUI.Label lblBackupDir;
        private AntdUI.Input inputBackupDir;
        private AntdUI.Button btnBrowse;
        private AntdUI.Button btnOpenDir;
        private AntdUI.Label lblScope;
        private AntdUI.Select selectScope;
        private AntdUI.Label lblTargetPath;
        private AntdUI.Input inputTargetPath;
        private AntdUI.Label lblTargetHint;
        private AntdUI.Panel panelOptions;
        private AntdUI.GridPanel gridOptions;
        private AntdUI.FlowPanel flowOptions;
        private AntdUI.Checkbox cbBackupMode;
        private AntdUI.Checkbox cbPreserveDir;
        private AntdUI.Checkbox cbCloneWiki;
        private AntdUI.Checkbox cbFetchLfs;
        private AntdUI.Checkbox cbSubmodules;
        private AntdUI.Checkbox cbSkipArchived;
        private AntdUI.Checkbox cbSkipForks;
        private AntdUI.Checkbox cbSharedProjects;
        private AntdUI.Checkbox cbInsecureTls;
        private AntdUI.Checkbox cbDryRun;
        private AntdUI.Checkbox cbNoDirSize;
        private AntdUI.Checkbox cbExportSource;
        private AntdUI.Label lblConcurrency;
        private AntdUI.InputNumber numConcurrency;
        private AntdUI.Label lblProtocol;
        private AntdUI.Select selectProtocol;
        private AntdUI.Panel panelFilter;
        private AntdUI.GridPanel gridFilter;
        private AntdUI.Label lblMatchRegex;
        private AntdUI.Input inputMatchRegex;
        private AntdUI.Label lblExcludeRegex;
        private AntdUI.Input inputExcludeRegex;
        private AntdUI.Label lblGroupMatchRegex;
        private AntdUI.Input inputGroupMatchRegex;
        private AntdUI.Label lblGroupExcludeRegex;
        private AntdUI.Input inputGroupExcludeRegex;
        private AntdUI.Label lblFilterHint;
        private AntdUI.Panel panelBottom;
        private AntdUI.GridPanel gridBottom;
        private AntdUI.FlowPanel flowActions;
        private AntdUI.Button btnStart;
        private AntdUI.Button btnStop;
        private AntdUI.Button btnClearLog;
        private AntdUI.Label lblStatus;
        private AntdUI.Progress progressRun;
        private AntdUI.Input inputLog;
    }
}
