using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using GhorgBackup.Models;
using GhorgBackup.Services;

namespace GhorgBackup
{
    /// <summary>
    /// GitLab 代码备份主窗体：图形化调用内嵌的 ghorg。
    /// </summary>
    public partial class MainForm : AntdUI.Window
    {
        private readonly GhorgService _service = new GhorgService();
        private readonly ConcurrentQueue<string> _pendingLog = new ConcurrentQueue<string>();
        private readonly StringBuilder _logBuffer = new StringBuilder();
        private readonly System.Windows.Forms.Timer _uiTimer = new System.Windows.Forms.Timer();
        private readonly object _statLock = new object();

        private CancellationTokenSource? _cts;
        private bool _running;
        private int _total;
        private int _done;
        private int _errors;
        private int _newClones = -1;
        private int _pulled = -1;
        private int _commits = -1;
        private string _phase = "";
        private const int MaxLogChars = 400000;

        public MainForm()
        {
            InitializeComponent();

            // DPI 缩放交由 WinForms（AutoScaleMode=Dpi）统一处理，避免与 AntdUI 自动缩放叠加
            AutoHandDpi = false;

            BuildSelectItems();
            cbBackupMode.CheckedChanged += cbBackupMode_CheckedChanged;
            ApplySettings(SettingsStore.Load());
            _uiTimer.Interval = 150;
            _uiTimer.Tick += UiTimer_Tick;
            _uiTimer.Start();
            UpdateScopeUi();
            UpdateExportOptionState();
            UpdateOutputHint();
            Shown += MainForm_Shown;
            foreach (Control control in flowOptions.Controls)
            {
                if (control is AntdUI.Checkbox checkbox)
                {
                    checkbox.AutoSize = true;
                }
            }

            cbRememberToken.AutoSize = true;
            TryInitializeTool();
        }

        private void MainForm_Shown(object? sender, EventArgs e)
        {
            ClampToWorkingArea();
            stackSettings.ScrollControlIntoView(panelServer);
            inputBaseUrl.Focus();
        }

        /// <summary>
        /// 把窗口限制在当前屏幕的工作区内，避免高 DPI 下窗口超出屏幕导致底部被裁掉。
        /// </summary>
        private void ClampToWorkingArea()
        {
            try
            {
                var area = Screen.FromControl(this).WorkingArea;
                int maxWidth = Math.Max(720, area.Width - 16);
                int maxHeight = Math.Max(520, area.Height - 16);
                int newWidth = Math.Min(Width, maxWidth);
                int newHeight = Math.Min(Height, maxHeight);
                if (newWidth != Width || newHeight != Height)
                {
                    Size = new Size(newWidth, newHeight);
                }

                int left = Left;
                int top = Top;
                if (left + Width > area.Right)
                {
                    left = area.Right - Width;
                }

                if (top + Height > area.Bottom)
                {
                    top = area.Bottom - Height;
                }

                if (left < area.Left)
                {
                    left = area.Left;
                }

                if (top < area.Top)
                {
                    top = area.Top;
                }

                if (left != Left || top != Top)
                {
                    Location = new Point(left, top);
                }
            }
            catch
            {
                // 忽略定位异常
            }
        }

        #region 初始化

        private void BuildSelectItems()
        {
            selectScope.Items.Add(new AntdUI.SelectItem("全部组（all-groups，含所有子组）", "AllGroups"));
            selectScope.Items.Add(new AntdUI.SelectItem("全部用户个人项目（all-users）", "AllUsers"));
            selectScope.Items.Add(new AntdUI.SelectItem("指定组（含子组）", "Group"));
            selectScope.Items.Add(new AntdUI.SelectItem("指定用户的个人项目", "User"));

            selectProtocol.Items.Add(new AntdUI.SelectItem("HTTPS", "https"));
            selectProtocol.Items.Add(new AntdUI.SelectItem("SSH", "ssh"));
        }

        private async void TryInitializeTool()
        {
            try
            {
                string version = await Task.Run(() =>
                {
                    _service.EnsureTool();
                    return GhorgService.GetToolVersion();
                });
                header.SubText = string.IsNullOrEmpty(version) ? "ghorg 图形外壳" : "ghorg " + version + " 图形外壳";
            }
            catch (Exception ex)
            {
                header.SubText = "ghorg 初始化失败";
                AntdUI.Message.error(this, "初始化 ghorg 工具失败：" + ex.Message);
            }
        }

        #endregion

        #region 设置读写

        private void ApplySettings(AppSettings s)
        {
            inputBaseUrl.Text = s.BaseUrl ?? "";
            inputToken.Text = s.RememberToken ? SettingsStore.Unprotect(s.TokenProtected ?? "") : "";
            cbRememberToken.Checked = s.RememberToken;

            inputBackupDir.Text = s.BackupDir ?? "";
            selectScope.SelectedValue = s.Scope.ToString();
            if (selectScope.SelectedIndex < 0)
            {
                selectScope.SelectedIndex = (int)s.Scope;
            }

            inputTargetPath.Text = s.TargetPath ?? "";
            selectProtocol.SelectedValue = s.Protocol == "ssh" ? "ssh" : "https";
            if (selectProtocol.SelectedIndex < 0)
            {
                selectProtocol.SelectedIndex = 0;
            }

            int concurrency = Math.Clamp(s.Concurrency, 1, 50);
            numConcurrency.Value = concurrency;

            cbBackupMode.Checked = s.BackupMode;
            cbExportSource.Checked = s.ExportSource;
            cbPreserveDir.Checked = s.PreserveDir;
            cbCloneWiki.Checked = s.CloneWiki;
            cbFetchLfs.Checked = s.FetchLfs;
            cbSubmodules.Checked = s.IncludeSubmodules;
            cbSkipArchived.Checked = s.SkipArchived;
            cbSkipForks.Checked = s.SkipForks;
            cbSharedProjects.Checked = s.IncludeSharedProjects;
            cbInsecureTls.Checked = s.InsecureTls;
            cbDryRun.Checked = s.DryRun;
            cbNoDirSize.Checked = s.NoDirSize;

            inputMatchRegex.Text = s.MatchRegex ?? "";
            inputExcludeRegex.Text = s.ExcludeMatchRegex ?? "";
            inputGroupMatchRegex.Text = s.GroupMatchRegex ?? "";
            inputGroupExcludeRegex.Text = s.GroupExcludeMatchRegex ?? "";
        }

        private AppSettings CollectSettings()
        {
            var s = new AppSettings
            {
                BaseUrl = inputBaseUrl.Text.Trim(),
                RememberToken = cbRememberToken.Checked,
                BackupDir = inputBackupDir.Text.Trim(),
                Scope = ParseScope(selectScope.SelectedValue),
                TargetPath = inputTargetPath.Text.Trim(),
                Protocol = string.Equals(selectProtocol.SelectedValue as string, "ssh", StringComparison.OrdinalIgnoreCase) ? "ssh" : "https",
                Concurrency = (int)Math.Clamp(numConcurrency.Value, 1, 50),
                BackupMode = cbBackupMode.Checked,
                ExportSource = cbExportSource.Checked,
                PreserveDir = cbPreserveDir.Checked,
                CloneWiki = cbCloneWiki.Checked,
                FetchLfs = cbFetchLfs.Checked,
                IncludeSubmodules = cbSubmodules.Checked,
                SkipArchived = cbSkipArchived.Checked,
                SkipForks = cbSkipForks.Checked,
                IncludeSharedProjects = cbSharedProjects.Checked,
                InsecureTls = cbInsecureTls.Checked,
                DryRun = cbDryRun.Checked,
                NoDirSize = cbNoDirSize.Checked,
                MatchRegex = inputMatchRegex.Text.Trim(),
                ExcludeMatchRegex = inputExcludeRegex.Text.Trim(),
                GroupMatchRegex = inputGroupMatchRegex.Text.Trim(),
                GroupExcludeMatchRegex = inputGroupExcludeRegex.Text.Trim()
            };
            return s;
        }

        private static BackupScope ParseScope(object? value)
        {
            if (value is string text && Enum.TryParse<BackupScope>(text, true, out var parsed))
            {
                return parsed;
            }

            return BackupScope.AllGroups;
        }

        private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (_running)
            {
                var confirm = AntdUI.Modal.open(new AntdUI.Modal.Config(this, "退出确认", "备份正在运行，退出将停止当前任务。确定要退出吗？")
                {
                    OkText = "停止并退出",
                    CancelText = "继续运行",
                    OkType = AntdUI.TTypeMini.Error,
                    Icon = AntdUI.TType.Warn
                });
                if (confirm != DialogResult.OK)
                {
                    e.Cancel = true;
                    return;
                }

                try
                {
                    _cts?.Cancel();
                }
                catch
                {
                    // ignore
                }
            }

            try
            {
                var settings = CollectSettings();
                settings.TokenProtected = settings.RememberToken ? SettingsStore.Protect(inputToken.Text.Trim()) : "";
                SettingsStore.Save(settings);
            }
            catch
            {
                // 保存失败不影响退出
            }

            _uiTimer.Stop();
        }

        #endregion

        #region 界面交互

        private void selectScope_SelectedIndexChanged(object sender, AntdUI.IntEventArgs e)
        {
            UpdateScopeUi();
            UpdateOutputHint();
        }

        private void inputBackupDir_TextChanged(object sender, EventArgs e)
        {
            UpdateOutputHint();
        }

        private void UpdateScopeUi()
        {
            BackupScope scope = ParseScope(selectScope.SelectedValue);
            bool needTarget = scope == BackupScope.Group || scope == BackupScope.User;
            inputTargetPath.Enabled = needTarget;

            if (scope == BackupScope.User)
            {
                lblTargetPath.Text = "用户名";
                inputTargetPath.PlaceholderText = "如 zhangsan";
            }
            else if (scope == BackupScope.Group)
            {
                lblTargetPath.Text = "组路径";
                inputTargetPath.PlaceholderText = "如 team 或 team/subteam";
            }
            else
            {
                lblTargetPath.Text = "组路径/用户名";
                inputTargetPath.PlaceholderText = "当前范围不需要填写";
            }
        }

        private void cbBackupMode_CheckedChanged(object sender, AntdUI.BoolEventArgs e)
        {
            UpdateExportOptionState();
            UpdateOutputHint();
        }

        /// <summary>
        /// “同时导出源码副本”只对镜像备份有意义；非镜像模式本身就是带文件的工作副本。
        /// </summary>
        private void UpdateExportOptionState()
        {
            cbExportSource.Enabled = cbBackupMode.Checked;
        }

        private void UpdateOutputHint()
        {
            string dir = inputBackupDir.Text.Trim();
            if (string.IsNullOrEmpty(dir))
            {
                lblTargetHint.Text = "镜像（bare）仓库将保存在：<备份目录>\\<输出子目录>\\<组>\\<子组>\\<项目>";
                return;
            }

            try
            {
                var scopeOnly = new AppSettings { Scope = ParseScope(selectScope.SelectedValue), TargetPath = inputTargetPath.Text.Trim() };
                string sub = GhorgService.GetOutputSubdir(scopeOnly);
                string text = "输出目录：" + Path.Combine(dir, sub);
                if (cbBackupMode.Checked && cbExportSource.Checked)
                {
                    text += "；源码副本：" + Path.Combine(dir, "_sources", sub);
                }
                else
                {
                    text += "（镜像仓库位于其下，按组/子组/项目分层）";
                }

                lblTargetHint.Text = text;
            }
            catch
            {
                lblTargetHint.Text = "输出目录：<备份目录>\\<输出子目录>\\<组>\\<子组>\\<项目>";
            }
        }

        private void btnTokenClear_Click(object? sender, EventArgs e)
        {
            inputToken.Text = "";
            cbRememberToken.Checked = false;
            AntdUI.Message.info(this, "已清除令牌输入");
        }

        private async void btnVerify_Click(object? sender, EventArgs e)
        {
            if (_running)
            {
                return;
            }

            btnVerify.Loading = true;
            btnVerify.Enabled = false;
            try
            {
                var result = await Services.GitLabApi.VerifyTokenAsync(
                    inputBaseUrl.Text.Trim(),
                    inputToken.Text.Trim(),
                    cbInsecureTls.Checked,
                    CancellationToken.None);
                if (result.Success)
                {
                    AntdUI.Message.success(this, result.Message);
                }
                else
                {
                    AntdUI.Message.error(this, result.Message);
                }
            }
            finally
            {
                btnVerify.Loading = false;
                btnVerify.Enabled = true;
            }
        }

        private void btnBrowse_Click(object? sender, EventArgs e)
        {
            using (var dialog = new FolderBrowserDialog())
            {
                dialog.Description = "选择备份目录（本地磁盘或 NAS 映射路径）";
                dialog.UseDescriptionForTitle = true;
                dialog.ShowNewFolderButton = true;
                string current = inputBackupDir.Text.Trim();
                if (Directory.Exists(current))
                {
                    dialog.SelectedPath = current;
                }

                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    inputBackupDir.Text = dialog.SelectedPath;
                }
            }
        }

        private void btnOpenDir_Click(object? sender, EventArgs e)
        {
            string dir = inputBackupDir.Text.Trim();
            if (string.IsNullOrEmpty(dir))
            {
                AntdUI.Message.warn(this, "请先选择备份目录");
                return;
            }

            try
            {
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                Process.Start(new ProcessStartInfo
                {
                    FileName = "explorer.exe",
                    ArgumentList = { dir },
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                AntdUI.Message.error(this, "打开目录失败：" + ex.Message);
            }
        }

        private void btnClearLog_Click(object? sender, EventArgs e)
        {
            _logBuffer.Clear();
            inputLog.Text = "";
        }

        #endregion

        #region 运行控制

        private string? ValidateInputs(AppSettings s, string token)
        {
            if (string.IsNullOrWhiteSpace(s.BaseUrl))
            {
                return "请填写 GitLab 地址";
            }

            if (!Uri.TryCreate(s.BaseUrl, UriKind.Absolute, out Uri? uri)
                || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
            {
                return "GitLab 地址格式不正确，应为 http(s)://host";
            }

            if (string.IsNullOrWhiteSpace(token))
            {
                return "请填写访问令牌";
            }

            if (string.IsNullOrWhiteSpace(s.BackupDir))
            {
                return "请选择备份目录";
            }

            if (!Path.IsPathFullyQualified(s.BackupDir))
            {
                return "备份目录必须是绝对路径（如 D:\\backup\\gitlab 或 \\\\nas\\backup\\gitlab）";
            }

            if ((s.Scope == BackupScope.Group || s.Scope == BackupScope.User) && string.IsNullOrWhiteSpace(s.TargetPath))
            {
                return s.Scope == BackupScope.Group
                    ? "请填写组路径，如 team 或 team/subteam"
                    : "请填写用户名";
            }

            if (s.Concurrency < 1 || s.Concurrency > 50)
            {
                return "并发数应在 1 ~ 50 之间";
            }

            var regexFields = new (string Name, string Value)[]
            {
                ("项目名包含正则", s.MatchRegex),
                ("项目名排除正则", s.ExcludeMatchRegex),
                ("分组路径包含正则", s.GroupMatchRegex),
                ("分组路径排除正则", s.GroupExcludeMatchRegex)
            };
            foreach (var field in regexFields)
            {
                if (string.IsNullOrWhiteSpace(field.Value))
                {
                    continue;
                }

                try
                {
                    _ = new Regex(field.Value);
                }
                catch (Exception ex)
                {
                    return field.Name + " 不是有效的正则：" + ex.Message;
                }
            }

            return null;
        }

        private void SetRunning(bool running)
        {
            _running = running;
            btnStart.Enabled = !running;
            btnStart.Loading = running;
            btnStop.Enabled = running;
            btnVerify.Enabled = !running;
        }

        private async void btnStart_Click(object? sender, EventArgs e)
        {
            if (_running)
            {
                return;
            }

            AppSettings settings = CollectSettings();
            string token = inputToken.Text.Trim();
            string? error = ValidateInputs(settings, token);
            if (error != null)
            {
                AntdUI.Message.warn(this, error);
                return;
            }

            if (!settings.BackupMode)
            {
                var confirm = AntdUI.Modal.open(new AntdUI.Modal.Config(this, "非镜像模式", "未勾选“镜像备份”时 ghorg 会创建普通工作副本，可能覆盖本地修改。确定继续吗？")
                {
                    OkText = "继续",
                    CancelText = "取消",
                    OkType = AntdUI.TTypeMini.Warn,
                    Icon = AntdUI.TType.Warn
                });
                if (confirm != DialogResult.OK)
                {
                    return;
                }
            }

            if (!settings.BackupMode || settings.DryRun)
            {
                // 仅当使用预览模式时提示不会写入文件
                if (settings.DryRun)
                {
                    AntdUI.Message.info(this, "当前为“仅预览”模式，不会写入任何仓库");
                }
            }

            string logDir = Path.Combine(settings.BackupDir, "_logs");
            string logFile = Path.Combine(logDir, "ghorg-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".log");
            try
            {
                Directory.CreateDirectory(logDir);
            }
            catch (Exception ex)
            {
                AntdUI.Message.error(this, "无法创建日志目录：" + ex.Message);
                return;
            }

            lock (_statLock)
            {
                _total = 0;
                _done = 0;
                _errors = 0;
                _newClones = -1;
                _pulled = -1;
                _commits = -1;
            }

            _phase = "";

            _pendingLog.Enqueue("");
            _pendingLog.Enqueue("[" + DateTime.Now.ToString("HH:mm:ss") + "] 开始执行：" + GhorgService.BuildDisplayCommand(settings, "ghorg-run.yaml"));
            _pendingLog.Enqueue("[" + DateTime.Now.ToString("HH:mm:ss") + "] 输出目录：" + Path.Combine(settings.BackupDir, GhorgService.GetOutputSubdir(settings)));
            _pendingLog.Enqueue("[" + DateTime.Now.ToString("HH:mm:ss") + "] 日志文件：" + logFile);
            _pendingLog.Enqueue("");

            _cts = new CancellationTokenSource();
            SetRunning(true);
            progressRun.State = AntdUI.TType.Info;
            progressRun.Value = 0f;
            lblStatus.Text = "正在运行…";

            var stopwatch = Stopwatch.StartNew();
            try
            {
                RunResult result = await _service.RunAsync(settings, token, logFile, OnGhorgLine, _cts.Token);
                stopwatch.Stop();

                if (result.Canceled)
                {
                    progressRun.State = AntdUI.TType.Warn;
                    lblStatus.Text = "已停止（" + FormatDuration(stopwatch.Elapsed) + "）";
                    _pendingLog.Enqueue("[" + DateTime.Now.ToString("HH:mm:ss") + "] 已停止，耗时 " + FormatDuration(stopwatch.Elapsed));
                }
                else if (result.ExitCode == 0)
                {
                    progressRun.State = AntdUI.TType.Success;
                    if (_total > 0)
                    {
                        progressRun.Value = 1f;
                    }

                    string baseText = BuildResultText("完成", stopwatch.Elapsed);
                    lblStatus.Text = baseText;
                    _pendingLog.Enqueue("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + baseText);

                    if (settings.DryRun)
                    {
                        AntdUI.Message.success(this, "预览完成（未写入任何文件）");
                    }
                    else if (settings.BackupMode && settings.ExportSource)
                    {
                        _pendingLog.Enqueue("[" + DateTime.Now.ToString("HH:mm:ss") + "] 开始导出源码副本：" + GhorgService.GetSourceRoot(settings));
                        _phase = "导出源码";
                        lock (_statLock)
                        {
                            _total = 0;
                            _done = 0;
                        }

                        progressRun.State = AntdUI.TType.Info;
                        progressRun.Value = 0f;
                        lblStatus.Text = "正在导出源码副本…";

                        SourceExportSummary export = await _service.ExportSourcesAsync(settings, logFile, OnGhorgLine, OnExportProgress, _cts.Token);
                        _phase = "";

                        if (export.Total > 0)
                        {
                            progressRun.Value = 1f;
                        }

                        if (_cts != null && _cts.IsCancellationRequested)
                        {
                            progressRun.State = AntdUI.TType.Warn;
                            lblStatus.Text = baseText + "；源码副本已停止（新建 " + export.Cloned + "，更新 " + export.Updated + "）";
                            _pendingLog.Enqueue("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + lblStatus.Text);
                        }
                        else if (export.Failed > 0)
                        {
                            progressRun.State = AntdUI.TType.Warn;
                            lblStatus.Text = baseText + "；源码副本 新建 " + export.Cloned + "，更新 " + export.Updated + "，失败 " + export.Failed;
                            _pendingLog.Enqueue("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + lblStatus.Text);
                            AntdUI.Message.warn(this, "备份完成，但源码副本有 " + export.Failed + " 个导出失败，详见日志");
                        }
                        else
                        {
                            progressRun.State = AntdUI.TType.Success;
                            lblStatus.Text = baseText + "；源码副本 新建 " + export.Cloned + "，更新 " + export.Updated;
                            _pendingLog.Enqueue("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + lblStatus.Text);
                            AntdUI.Message.success(this, "备份完成，已导出源码副本");
                        }
                    }
                    else
                    {
                        AntdUI.Message.success(this, "备份完成");
                    }
                }
                else
                {
                    progressRun.State = AntdUI.TType.Error;
                    lblStatus.Text = BuildResultText("失败(退出码 " + result.ExitCode + ")", stopwatch.Elapsed);
                    _pendingLog.Enqueue("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + lblStatus.Text);
                    AntdUI.Message.error(this, "备份失败，退出码 " + result.ExitCode + "，请查看日志");
                }
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                progressRun.State = AntdUI.TType.Error;
                lblStatus.Text = "出错：" + ex.Message;
                _pendingLog.Enqueue("[" + DateTime.Now.ToString("HH:mm:ss") + "] 运行异常：" + ex.Message);
                AntdUI.Message.error(this, ex.Message);
            }
            finally
            {
                _phase = "";
                _cts?.Dispose();
                _cts = null;
                SetRunning(false);
                FlushPendingLog();
            }
        }

        private string BuildResultText(string prefix, TimeSpan elapsed)
        {
            var sb = new StringBuilder(prefix);
            bool hasStat = false;
            if (_newClones >= 0 || _pulled >= 0)
            {
                sb.Append("：新增克隆 ").Append(Math.Max(0, _newClones)).Append("，更新 ").Append(Math.Max(0, _pulled));
                hasStat = true;
            }

            if (_commits >= 0)
            {
                sb.Append("，新提交 ").Append(_commits);
            }

            if (_errors > 0)
            {
                sb.Append("，失败 ").Append(_errors);
            }

            if (hasStat)
            {
                sb.Append("（").Append(FormatDuration(elapsed)).Append("）");
            }

            return sb.ToString();
        }

        private static string FormatDuration(TimeSpan elapsed)
        {
            if (elapsed.TotalHours >= 1)
            {
                return string.Format("{0:0}h{1:00}m{2:00}s", (int)elapsed.TotalHours, elapsed.Minutes, elapsed.Seconds);
            }

            if (elapsed.TotalMinutes >= 1)
            {
                return string.Format("{0:0}m{1:00}s", (int)elapsed.TotalMinutes, elapsed.Seconds);
            }

            return string.Format("{0:0}s", elapsed.TotalSeconds);
        }

        private void btnStop_Click(object? sender, EventArgs e)
        {
            if (!_running || _cts == null)
            {
                return;
            }

            var confirm = AntdUI.Modal.open(new AntdUI.Modal.Config(this, "停止运行", "确定要停止当前备份任务吗？")
            {
                OkText = "停止",
                CancelText = "继续运行",
                OkType = AntdUI.TTypeMini.Error,
                Icon = AntdUI.TType.Warn
            });
            if (confirm == DialogResult.OK)
            {
                try
                {
                    _cts.Cancel();
                }
                catch
                {
                    // ignore
                }

                lblStatus.Text = "正在停止…";
            }
        }

        private void OnGhorgLine(string line)
        {
            _pendingLog.Enqueue(line);

            try
            {
                if (line.StartsWith("Success ", StringComparison.Ordinal))
                {
                    lock (_statLock)
                    {
                        _done++;
                    }

                    return;
                }

                if (line.Contains("resources to clone found in ", StringComparison.Ordinal)
                    || line.Contains(" repos found in ", StringComparison.Ordinal))
                {
                    Match m = Regex.Match(line, @"^(\d+)\s+(resources to clone found|repos found)");
                    if (m.Success && int.TryParse(m.Groups[1].Value, out int total) && total > 0)
                    {
                        lock (_statLock)
                        {
                            if (total > _total)
                            {
                                _total = total;
                            }
                        }
                    }

                    return;
                }

                if (line.Contains("Problem trying to", StringComparison.Ordinal))
                {
                    lock (_statLock)
                    {
                        _errors++;
                    }

                    return;
                }

                if (line.Contains("New clones:", StringComparison.Ordinal))
                {
                    Match mc = Regex.Match(line, @"New clones:\s*(\d+)");
                    Match mp = Regex.Match(line, @"existing resources pulled:\s*(\d+)");
                    Match mcm = Regex.Match(line, @"total new commits:\s*(\d+)");
                    lock (_statLock)
                    {
                        if (mc.Success && int.TryParse(mc.Groups[1].Value, out int c))
                        {
                            _newClones = c;
                        }

                        if (mp.Success && int.TryParse(mp.Groups[1].Value, out int p))
                        {
                            _pulled = p;
                        }

                        if (mcm.Success && int.TryParse(mcm.Groups[1].Value, out int cm))
                        {
                            _commits = cm;
                        }
                    }
                }
            }
            catch
            {
                // 解析失败不影响运行
            }
        }

        private void OnExportProgress(int done, int total)
        {
            lock (_statLock)
            {
                _total = total;
                _done = done;
            }
        }

        private string progressRun_ValueFormatChanged(object sender, AntdUI.FloatEventArgs e)
        {
            int total;
            int done;
            lock (_statLock)
            {
                total = _total;
                done = _done;
            }

            bool exporting = _phase == "导出源码";
            if (total <= 0)
            {
                if (exporting)
                {
                    return "正在导出源码…";
                }

                return _running ? "正在枚举仓库…" : "等待开始";
            }

            int percent = (int)Math.Min(100, Math.Floor(done * 100.0 / total));
            if (done > total)
            {
                done = total;
            }

            return (exporting ? "导出源码 " : "") + done + " / " + total + " 项 · " + percent + "%";
        }

        #endregion

        #region 日志与定时刷新

        private void UiTimer_Tick(object? sender, EventArgs e)
        {
            FlushPendingLog();
            UpdateProgressValue();
        }

        private void FlushPendingLog()
        {
            if (_pendingLog.IsEmpty)
            {
                return;
            }

            var sb = new StringBuilder();
            int count = 0;
            while (count < 300 && _pendingLog.TryDequeue(out string? line))
            {
                sb.AppendLine(line ?? "");
                count++;
            }

            if (sb.Length > 0)
            {
                AppendLog(sb.ToString());
            }
        }

        private void AppendLog(string text)
        {
            _logBuffer.Append(text);
            if (_logBuffer.Length > MaxLogChars)
            {
                string full = _logBuffer.ToString();
                int cut = full.IndexOf('\n', full.Length - MaxLogChars);
                full = cut >= 0 ? full.Substring(cut + 1) : full.Substring(full.Length - MaxLogChars);
                _logBuffer.Clear().Append(full);
                inputLog.Text = full;
            }
            else
            {
                inputLog.AppendText(text);
            }

            inputLog.ScrollToEnd();
        }

        private void UpdateProgressValue()
        {
            int total;
            int done;
            lock (_statLock)
            {
                total = _total;
                done = _done;
            }

            if (total > 0)
            {
                float value = (float)Math.Min(1.0, done / (double)total);
                if (Math.Abs(progressRun.Value - value) > 0.001f)
                {
                    progressRun.Value = value;
                }
            }
        }

        #endregion
    }
}
