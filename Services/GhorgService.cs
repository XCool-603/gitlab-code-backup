using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using GhorgBackup.Models;

namespace GhorgBackup.Services
{
    /// <summary>
    /// 封装内嵌的 ghorg.exe：释放工具、生成配置、执行备份。
    /// </summary>
    public sealed class GhorgService
    {
        private const string ResourceName = "GhorgBackup.Tools.ghorg.exe";

        public static string ToolDir
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "GhorgBackup",
                    "tools");
            }
        }

        public static string RunDir
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "GhorgBackup",
                    "run");
            }
        }

        public static string ToolPath
        {
            get { return Path.Combine(ToolDir, "ghorg.exe"); }
        }

        /// <summary>
        /// 把内嵌的 ghorg.exe 释放到本地目录（版本变化/大小变化时覆盖）。
        /// </summary>
        public string EnsureTool()
        {
            Directory.CreateDirectory(ToolDir);
            using (Stream? stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(ResourceName))
            {
                if (stream == null)
                {
                    throw new InvalidOperationException("程序内未找到 ghorg 工具资源，无法运行。");
                }

                bool needExtract = true;
                var info = new FileInfo(ToolPath);
                if (info.Exists && info.Length == stream.Length)
                {
                    needExtract = false;
                }

                if (needExtract)
                {
                    string tempPath = ToolPath + ".tmp";
                    using (var fs = new FileStream(tempPath, FileMode.Create, FileAccess.Write, FileShare.None))
                    {
                        stream.CopyTo(fs);
                    }

                    if (File.Exists(ToolPath))
                    {
                        File.Delete(ToolPath);
                    }

                    File.Move(tempPath, ToolPath);
                }
            }

            return ToolPath;
        }

        /// <summary>
        /// 读取 ghorg 版本号（读取失败返回空字符串）。
        /// </summary>
        public static string GetToolVersion()
        {
            try
            {
                if (!File.Exists(ToolPath))
                {
                    return "";
                }

                var psi = new ProcessStartInfo
                {
                    FileName = ToolPath,
                    Arguments = "version",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    StandardOutputEncoding = Encoding.UTF8
                };
                using (var p = Process.Start(psi))
                {
                    if (p == null)
                    {
                        return "";
                    }

                    string text = p.StandardOutput.ReadToEnd();
                    p.WaitForExit(5000);
                    return text.Trim();
                }
            }
            catch
            {
                return "";
            }
        }

        /// <summary>
        /// ghorg 的输出子目录名（在“备份目录”下）。
        /// </summary>
        public static string GetOutputSubdir(AppSettings s)
        {
            switch (s.Scope)
            {
                case BackupScope.AllGroups:
                    return "all-groups";
                case BackupScope.AllUsers:
                    return "all-users";
                case BackupScope.Group:
                    return "group-" + Sanitize(s.TargetPath);
                case BackupScope.User:
                    return "user-" + Sanitize(s.TargetPath);
                default:
                    return "repos";
            }
        }

        private static string Sanitize(string value)
        {
            string v = (value ?? "").Trim().Trim('/');
            v = Regex.Replace(v, "[^A-Za-z0-9._-]+", "_");
            return string.IsNullOrEmpty(v) ? "unknown" : v;
        }

        public static string GetTarget(AppSettings s)
        {
            switch (s.Scope)
            {
                case BackupScope.AllGroups:
                    return "all-groups";
                case BackupScope.AllUsers:
                    return "all-users";
                case BackupScope.Group:
                    return s.TargetPath.Trim().Trim('/');
                case BackupScope.User:
                    return s.TargetPath.Trim();
                default:
                    return "all-groups";
            }
        }

        public static string GetCloneType(AppSettings s)
        {
            return s.Scope == BackupScope.AllUsers || s.Scope == BackupScope.User ? "user" : "org";
        }

        private static string B(bool value)
        {
            return value ? "true" : "false";
        }

        private static string Yaml(string value)
        {
            string v = (value ?? "").Replace("\r", "").Replace("\n", " ").Trim();
            return "'" + v.Replace("'", "''") + "'";
        }

        /// <summary>
        /// 生成 ghorg 的配置文件内容（确定性，不依赖用户已有 conf.yaml）。
        /// </summary>
        public static string BuildConfigYaml(AppSettings s)
        {
            var sb = new StringBuilder();
            void Add(string key, string value)
            {
                sb.Append(key).Append(": ").AppendLine(Yaml(value));
            }

            Add("GHORG_SCM_TYPE", "gitlab");
            Add("GHORG_SCM_BASE_URL", s.BaseUrl.Trim());
            Add("GHORG_ABSOLUTE_PATH_TO_CLONE_TO", s.BackupDir.Trim());
            Add("GHORG_OUTPUT_DIR", GetOutputSubdir(s));
            Add("GHORG_CLONE_PROTOCOL", s.Protocol == "ssh" ? "ssh" : "https");
            Add("GHORG_CLONE_TYPE", GetCloneType(s));
            Add("GHORG_BACKUP", B(s.BackupMode));
            Add("GHORG_PRESERVE_DIRECTORY_STRUCTURE", B(s.PreserveDir));
            Add("GHORG_CLONE_WIKI", B(s.CloneWiki));
            Add("GHORG_FETCH_GIT_LFS", B(s.FetchLfs));
            Add("GHORG_INCLUDE_SUBMODULES", B(s.IncludeSubmodules));
            Add("GHORG_SKIP_ARCHIVED", B(s.SkipArchived));
            Add("GHORG_SKIP_FORKS", B(s.SkipForks));
            Add("GHORG_GITLAB_INCLUDE_SHARED_PROJECTS", B(s.IncludeSharedProjects));
            Add("GHORG_INSECURE_GITLAB_CLIENT", B(s.InsecureTls));
            Add("GHORG_DRY_RUN", B(s.DryRun));
            Add("GHORG_NO_DIR_SIZE", B(s.NoDirSize));
            Add("GHORG_CONCURRENCY", Math.Max(1, s.Concurrency).ToString());
            Add("GHORG_COLOR", "disabled");
            Add("GHORG_QUIET", "false");
            // 显式指向不存在的过滤文件，避免被用户 %USERPROFILE%\.config\ghorg 下的 ghorgignore/ghorgonly 影响
            Add("GHORG_IGNORE_PATH", Path.Combine(RunDir, "__none_ghorgignore__"));
            Add("GHORG_ONLY_PATH", Path.Combine(RunDir, "__none_ghorgonly__"));

            if (!string.IsNullOrWhiteSpace(s.MatchRegex))
            {
                Add("GHORG_MATCH_REGEX", s.MatchRegex);
            }

            if (!string.IsNullOrWhiteSpace(s.ExcludeMatchRegex))
            {
                Add("GHORG_EXCLUDE_MATCH_REGEX", s.ExcludeMatchRegex);
            }

            if (!string.IsNullOrWhiteSpace(s.GroupMatchRegex))
            {
                Add("GHORG_GITLAB_GROUP_MATCH_REGEX", s.GroupMatchRegex);
            }

            if (!string.IsNullOrWhiteSpace(s.GroupExcludeMatchRegex))
            {
                Add("GHORG_GITLAB_GROUP_EXCLUDE_MATCH_REGEX", s.GroupExcludeMatchRegex);
            }

            return sb.ToString();
        }

        public static string WriteConfigFile(AppSettings s)
        {
            Directory.CreateDirectory(RunDir);
            string path = Path.Combine(RunDir, "ghorg-run.yaml");
            File.WriteAllText(path, BuildConfigYaml(s), new UTF8Encoding(false));
            return path;
        }

        /// <summary>
        /// 生成等价命令行（仅用于日志展示，不含令牌）。
        /// </summary>
        public static string BuildDisplayCommand(AppSettings s, string configPath)
        {
            return string.Format(
                "ghorg clone {0} --config \"{1}\"",
                GetTarget(s),
                configPath);
        }

        /// <summary>
        /// 执行备份。onLine 在后台线程逐行回调。
        /// </summary>
        public async Task<RunResult> RunAsync(
            AppSettings s,
            string token,
            string logFilePath,
            Action<string> onLine,
            CancellationToken cancellationToken)
        {
            string tool = EnsureTool();
            string configPath = WriteConfigFile(s);

            var result = new RunResult();

            var psi = new ProcessStartInfo
            {
                FileName = tool,
                WorkingDirectory = Path.GetDirectoryName(tool) ?? ToolDir,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                RedirectStandardInput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };
            psi.ArgumentList.Add("clone");
            psi.ArgumentList.Add(GetTarget(s));
            psi.ArgumentList.Add("--config");
            psi.ArgumentList.Add(configPath);
            psi.ArgumentList.Add("--color=disabled");
            psi.Environment["GHORG_GITLAB_TOKEN"] = token.Trim();

            string? logDir = Path.GetDirectoryName(logFilePath);
            if (!string.IsNullOrEmpty(logDir))
            {
                Directory.CreateDirectory(logDir);
            }

            using (var writer = new StreamWriter(logFilePath, false, new UTF8Encoding(false)) { AutoFlush = true })
            using (var process = new Process { StartInfo = psi, EnableRaisingEvents = true })
            {
                void Emit(string line)
                {
                    try
                    {
                        lock (writer)
                        {
                            writer.WriteLine(line);
                        }
                    }
                    catch
                    {
                        // 日志写入失败不影响运行
                    }

                    try
                    {
                        onLine(line);
                    }
                    catch
                    {
                        // 回调异常不影响运行
                    }
                }

                process.OutputDataReceived += (sender, e) =>
                {
                    if (e.Data != null)
                    {
                        Emit(e.Data);
                    }
                };
                process.ErrorDataReceived += (sender, e) =>
                {
                    if (e.Data != null)
                    {
                        Emit(e.Data);
                    }
                };

                if (!process.Start())
                {
                    throw new InvalidOperationException("无法启动 ghorg 进程。");
                }

                // 关闭标准输入，避免 ghorg 在意外提示时一直等待
                try
                {
                    process.StandardInput.Close();
                }
                catch
                {
                    // ignore
                }

                process.BeginOutputReadLine();
                process.BeginErrorReadLine();

                try
                {
                    await process.WaitForExitAsync(cancellationToken).ConfigureAwait(false);
                    // 等待异步输出读取完成
                    process.WaitForExit();
                    result.ExitCode = process.ExitCode;
                }
                catch (OperationCanceledException)
                {
                    result.Canceled = true;
                    try
                    {
                        if (!process.HasExited)
                        {
                            process.Kill(entireProcessTree: true);
                        }
                    }
                    catch
                    {
                        // ignore
                    }

                    try
                    {
                        process.WaitForExit(5000);
                    }
                    catch
                    {
                        // ignore
                    }

                    Emit("");
                    Emit("== 用户已停止运行 ==");
                }
            }

            return result;
        }

        /// <summary>
        /// 源码副本输出根目录：&lt;备份目录&gt;\_sources\&lt;输出子目录&gt;
        /// </summary>
        public static string GetSourceRoot(AppSettings s)
        {
            return Path.Combine(s.BackupDir.Trim(), "_sources", GetOutputSubdir(s));
        }

        private static readonly object ExportLogLock = new object();

        /// <summary>
        /// 从镜像裸仓库批量导出（或更新）源码工作副本。
        /// 已存在的副本会 fetch + 重置到默认分支最新提交；不存在则 git clone。
        /// </summary>
        public async Task<SourceExportSummary> ExportSourcesAsync(
            AppSettings s,
            string logFilePath,
            Action<string> onLine,
            Action<int, int> onProgress,
            CancellationToken cancellationToken)
        {
            var summary = new SourceExportSummary();
            string mirrorRoot = Path.Combine(s.BackupDir.Trim(), GetOutputSubdir(s));
            string sourceRoot = GetSourceRoot(s);

            void Emit(string msg)
            {
                try
                {
                    lock (ExportLogLock)
                    {
                        File.AppendAllText(logFilePath, msg + Environment.NewLine, new UTF8Encoding(false));
                    }
                }
                catch
                {
                    // 日志写入失败不影响导出
                }

                try
                {
                    onLine(msg);
                }
                catch
                {
                    // ignore
                }
            }

            if (!Directory.Exists(mirrorRoot))
            {
                Emit("[导出源码] 未找到镜像目录：" + mirrorRoot);
                return summary;
            }

            var repos = new List<string>();
            CollectBareRepos(mirrorRoot, repos);
            summary.Total = repos.Count;
            onProgress(0, summary.Total);

            if (repos.Count == 0)
            {
                Emit("[导出源码] 镜像目录中没有找到裸仓库：" + mirrorRoot);
                return summary;
            }

            Emit("[导出源码] 开始：共 " + repos.Count + " 个仓库 → " + sourceRoot);
            try
            {
                Directory.CreateDirectory(sourceRoot);
            }
            catch (Exception ex)
            {
                Emit("[导出源码] 无法创建源码目录：" + ex.Message);
                return summary;
            }

            int done = 0;
            int cloned = 0;
            int updated = 0;
            int failed = 0;
            var errors = new List<string>();
            using (var gate = new SemaphoreSlim(4))
            {
                var tasks = new List<Task>();
                try
                {
                    foreach (string repoDir in repos)
                    {
                        await gate.WaitAsync(cancellationToken).ConfigureAwait(false);
                        string dir = repoDir;
                        tasks.Add(Task.Run(async () =>
                        {
                            try
                            {
                                cancellationToken.ThrowIfCancellationRequested();
                                string rel = Path.GetRelativePath(mirrorRoot, dir);
                                string dest = Path.Combine(sourceRoot, rel);
                                bool existed = Directory.Exists(Path.Combine(dest, ".git"));
                                var outcome = existed
                                    ? await UpdateWorkCopyAsync(dir, dest, cancellationToken).ConfigureAwait(false)
                                    : await CloneWorkCopyAsync(dir, dest, cancellationToken).ConfigureAwait(false);

                                if (outcome.ok)
                                {
                                    if (existed)
                                    {
                                        Interlocked.Increment(ref updated);
                                    }
                                    else
                                    {
                                        Interlocked.Increment(ref cloned);
                                    }
                                }
                                else
                                {
                                    Interlocked.Increment(ref failed);
                                    string msg = "[导出源码] 失败 " + rel + "：" + FirstLine(outcome.output);
                                    lock (errors)
                                    {
                                        errors.Add(rel + "：" + FirstLine(outcome.output));
                                    }

                                    Emit(msg);
                                }
                            }
                            catch (OperationCanceledException)
                            {
                                // 取消
                            }
                            catch (Exception ex)
                            {
                                Interlocked.Increment(ref failed);
                                string rel = Path.GetRelativePath(mirrorRoot, dir);
                                lock (errors)
                                {
                                    errors.Add(rel + "：" + ex.Message);
                                }

                                Emit("[导出源码] 异常 " + rel + "：" + ex.Message);
                            }
                            finally
                            {
                                gate.Release();
                                int d = Interlocked.Increment(ref done);
                                try
                                {
                                    onProgress(d, summary.Total);
                                }
                                catch
                                {
                                    // ignore
                                }
                            }
                        }, cancellationToken));
                    }
                }
                catch (OperationCanceledException)
                {
                    // 取消后等待已启动的任务结束
                }

                try
                {
                    await Task.WhenAll(tasks).ConfigureAwait(false);
                }
                catch
                {
                    // 单个任务异常已在内部处理
                }
            }

            summary.Cloned = cloned;
            summary.Updated = updated;
            summary.Failed = failed;
            summary.Errors.AddRange(errors);
            Emit("[导出源码] 完成：新建 " + cloned + "，更新 " + updated + "，失败 " + failed + " → " + sourceRoot);
            return summary;
        }

        private static void CollectBareRepos(string dir, List<string> result)
        {
            if (IsBareRepo(dir))
            {
                result.Add(dir);
                return;
            }

            try
            {
                foreach (string sub in Directory.EnumerateDirectories(dir))
                {
                    string name = Path.GetFileName(sub);
                    if (name.StartsWith("_", StringComparison.Ordinal))
                    {
                        continue;
                    }

                    try
                    {
                        CollectBareRepos(sub, result);
                    }
                    catch
                    {
                        // 忽略无法访问的目录
                    }
                }
            }
            catch
            {
                // 忽略无法访问的目录
            }
        }

        private static bool IsBareRepo(string dir)
        {
            return File.Exists(Path.Combine(dir, "HEAD"))
                && File.Exists(Path.Combine(dir, "config"))
                && Directory.Exists(Path.Combine(dir, "objects"))
                && !Directory.Exists(Path.Combine(dir, ".git"));
        }

        private static string FirstLine(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return "";
            }

            foreach (string line in text.Split('\n'))
            {
                string t = line.Trim();
                if (t.Length > 0)
                {
                    return t;
                }
            }

            return "";
        }

        private static async Task<(bool ok, string output)> CloneWorkCopyAsync(string bare, string dest, CancellationToken ct)
        {
            try
            {
                if (Directory.Exists(dest))
                {
                    Directory.Delete(dest, true);
                }
            }
            catch
            {
                // 交由 git 报错
            }

            string? parent = Path.GetDirectoryName(dest);
            if (!string.IsNullOrEmpty(parent))
            {
                Directory.CreateDirectory(parent);
            }

            var r = await RunGitAsync(new[] { "clone", "--quiet", "--", bare, dest }, ct).ConfigureAwait(false);
            return (r.exit == 0, r.output);
        }

        private static async Task<(bool ok, string output)> UpdateWorkCopyAsync(string bare, string dest, CancellationToken ct)
        {
            var setUrl = await RunGitAsync(new[] { "-C", dest, "remote", "set-url", "origin", bare }, ct).ConfigureAwait(false);
            if (setUrl.exit != 0)
            {
                return (false, setUrl.output);
            }

            var fetch = await RunGitAsync(new[] { "-C", dest, "fetch", "--prune", "--quiet", "origin" }, ct).ConfigureAwait(false);
            if (fetch.exit != 0)
            {
                return (false, fetch.output);
            }

            string branch = await GetDefaultBranchAsync(bare, ct).ConfigureAwait(false);
            if (string.IsNullOrEmpty(branch))
            {
                return (false, "无法获取默认分支");
            }

            var checkout = await RunGitAsync(new[] { "-C", dest, "checkout", "-f", "-B", branch, "origin/" + branch }, ct).ConfigureAwait(false);
            if (checkout.exit != 0)
            {
                return (false, checkout.output);
            }

            await RunGitAsync(new[] { "-C", dest, "clean", "-fd" }, ct).ConfigureAwait(false);
            return (true, "");
        }

        private static async Task<string> GetDefaultBranchAsync(string bare, CancellationToken ct)
        {
            var r = await RunGitAsync(new[] { "--git-dir", bare, "symbolic-ref", "--short", "HEAD" }, ct).ConfigureAwait(false);
            return r.exit == 0 ? r.output.Trim() : "";
        }

        private static async Task<(int exit, string output)> RunGitAsync(IReadOnlyList<string> args, CancellationToken ct)
        {
            var psi = new ProcessStartInfo
            {
                FileName = "git",
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                RedirectStandardInput = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8
            };
            foreach (string a in args)
            {
                psi.ArgumentList.Add(a);
            }

            using (var p = new Process { StartInfo = psi })
            {
                try
                {
                    if (!p.Start())
                    {
                        return (-1, "无法启动 git 进程");
                    }
                }
                catch (Exception ex)
                {
                    return (-1, "无法启动 git：" + ex.Message);
                }

                try
                {
                    p.StandardInput.Close();
                }
                catch
                {
                    // ignore
                }

                Task<string> outTask = p.StandardOutput.ReadToEndAsync();
                Task<string> errTask = p.StandardError.ReadToEndAsync();
                try
                {
                    await p.WaitForExitAsync(ct).ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    try
                    {
                        if (!p.HasExited)
                        {
                            p.Kill(true);
                        }
                    }
                    catch
                    {
                        // ignore
                    }

                    throw;
                }

                string o = await outTask.ConfigureAwait(false);
                string e = await errTask.ConfigureAwait(false);
                string text = (o + "\n" + e).Trim();
                return (p.ExitCode, text);
            }
        }
    }

    public sealed class SourceExportSummary
    {
        public int Total { get; set; }
        public int Cloned { get; set; }
        public int Updated { get; set; }
        public int Failed { get; set; }
        public List<string> Errors { get; } = new List<string>();
    }

    public sealed class RunResult
    {
        public int ExitCode { get; set; }
        public bool Canceled { get; set; }
    }
}
