using System;
using System.Collections.Generic;

namespace GhorgBackup.Models
{
    /// <summary>
    /// 备份范围。
    /// </summary>
    public enum BackupScope
    {
        AllGroups = 0,
        AllUsers = 1,
        Group = 2,
        User = 3
    }

    /// <summary>
    /// 界面配置 / 运行参数（同时用于 JSON 持久化）。
    /// </summary>
    public sealed class AppSettings
    {
        // ---- 服务器与凭据 ----
        public string BaseUrl { get; set; } = "";
        public string TokenProtected { get; set; } = "";
        public bool RememberToken { get; set; } = false;

        // ---- 目标与位置 ----
        public string BackupDir { get; set; } = "";
        public BackupScope Scope { get; set; } = BackupScope.AllGroups;
        public string TargetPath { get; set; } = "";

        // ---- 克隆选项 ----
        public string Protocol { get; set; } = "https";
        public int Concurrency { get; set; } = 5;
        public bool BackupMode { get; set; } = true;
        public bool ExportSource { get; set; } = true;
        public bool PreserveDir { get; set; } = true;
        public bool CloneWiki { get; set; } = true;
        public bool FetchLfs { get; set; } = true;
        public bool IncludeSubmodules { get; set; } = false;
        public bool SkipArchived { get; set; } = false;
        public bool SkipForks { get; set; } = false;
        public bool IncludeSharedProjects { get; set; } = true;
        public bool InsecureTls { get; set; } = false;
        public bool DryRun { get; set; } = false;
        public bool NoDirSize { get; set; } = true;

        // ---- 过滤 ----
        public string MatchRegex { get; set; } = "";
        public string ExcludeMatchRegex { get; set; } = "";
        public string GroupMatchRegex { get; set; } = "";
        public string GroupExcludeMatchRegex { get; set; } = "";

        /// <summary>
        /// 默认设置。
        /// </summary>
        public static AppSettings CreateDefault()
        {
            var settings = new AppSettings();
            try
            {
                string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
                if (!string.IsNullOrEmpty(docs))
                {
                    settings.BackupDir = System.IO.Path.Combine(docs, "GitLabBackup");
                }
            }
            catch
            {
                // 忽略默认目录获取失败
            }

            return settings;
        }
    }
}
