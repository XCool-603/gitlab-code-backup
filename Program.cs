using System;
using System.Drawing;
using System.Windows.Forms;

namespace GhorgBackup
{
    internal static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        private static void Main()
        {
            ApplicationConfiguration.Initialize();

            // 开启高质量文字渲染与中文字体垂直居中修正
            AntdUI.Config.TextRenderingHighQuality = true;
            AntdUI.Config.SetCorrectionTextRendering("Microsoft YaHei UI", "宋体");
            AntdUI.Config.Mode = AntdUI.TMode.Light;
            AntdUI.Style.SetPrimary(Color.FromArgb(22, 119, 255));

            Application.Run(new MainForm());
        }
    }
}
