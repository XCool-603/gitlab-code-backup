using System;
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
    }

    public sealed class RunResult
    {
        public int ExitCode { get; set; }
        public bool Canceled { get; set; }
    }
}
