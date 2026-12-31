using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using GhorgBackup.Models;

namespace GhorgBackup.Services
{
    /// <summary>
    /// 设置的读写与令牌加密（DPAPI，当前用户范围）。
    /// </summary>
    public static class SettingsStore
    {
        private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("GhorgBackup.Settings.v1");

        public static string AppDataDir
        {
            get
            {
                return Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                    "GhorgBackup");
            }
        }

        public static string SettingsFile
        {
            get { return Path.Combine(AppDataDir, "settings.json"); }
        }

        private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
            PropertyNameCaseInsensitive = true
        };

        public static AppSettings Load()
        {
            try
            {
                if (File.Exists(SettingsFile))
                {
                    string json = File.ReadAllText(SettingsFile, Encoding.UTF8);
                    var settings = JsonSerializer.Deserialize<AppSettings>(json, JsonOptions);
                    if (settings != null)
                    {
                        return settings;
                    }
                }
            }
            catch
            {
                // 配置损坏时回退为默认值，避免影响启动
            }

            return AppSettings.CreateDefault();
        }

        public static void Save(AppSettings settings)
        {
            try
            {
                Directory.CreateDirectory(AppDataDir);
                string json = JsonSerializer.Serialize(settings, JsonOptions);
                File.WriteAllText(SettingsFile, json, new UTF8Encoding(false));
            }
            catch
            {
                // 持久化失败不阻塞主流程
            }
        }

        /// <summary>
        /// 使用 Windows DPAPI 加密令牌（仅当前 Windows 用户可解密）。
        /// </summary>
        public static string Protect(string plainText)
        {
            if (string.IsNullOrEmpty(plainText))
            {
                return "";
            }

            byte[] data = Encoding.UTF8.GetBytes(plainText);
            byte[] cipher = ProtectedData.Protect(data, Entropy, DataProtectionScope.CurrentUser);
            return Convert.ToBase64String(cipher);
        }

        public static string Unprotect(string protectedText)
        {
            if (string.IsNullOrEmpty(protectedText))
            {
                return "";
            }

            try
            {
                byte[] cipher = Convert.FromBase64String(protectedText);
                byte[] data = ProtectedData.Unprotect(cipher, Entropy, DataProtectionScope.CurrentUser);
                return Encoding.UTF8.GetString(data);
            }
            catch
            {
                return "";
            }
        }
    }
}
