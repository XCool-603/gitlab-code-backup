# GitLab 代码备份（ghorg 图形外壳）

基于 [ghorg](https://github.com/gabrie30/ghorg) v1.11.19 的 Windows 图形界面，用于把自建 GitLab 上的项目代码按组批量镜像备份到本地磁盘或 NAS。

> 直接下载单文件 EXE：[Releases · v1.0.0](https://github.com/XCool-603/gitlab-code-backup/releases/tag/v1.0.0)（`GhorgBackup.exe`，约 58 MB，无需安装 .NET）

- 单文件 EXE：`publish\GhorgBackup.exe`（约 58 MB，自包含 .NET，无需安装运行时）
- 内嵌 ghorg.exe：首次运行时自动释放到 `%LOCALAPPDATA%\GhorgBackup\tools\ghorg.exe`
- 只备份代码：所有分支、标签、完整提交历史（`git clone --mirror`），可选 Wiki 和 Git LFS
- 支持 125% / 150% / 200% 等 Windows 显示缩放：布局使用百分比栅格，窗口会自动限制在当前屏幕工作区内，不会超出屏幕被裁切

## 快速开始

1. 在 GitLab 里创建一个**只读专用账号**，生成 Personal Access Token：
   - 进入 用户设置 → Access Tokens
   - scopes 勾选 `read_api` + `read_repository`（旧版本也可以直接选 `api`）
   - 角色保持普通用户/只读即可
2. 双击运行 `GhorgBackup.exe`
3. 填写：
   - **GitLab 地址**：如 `https://gitlab.example.com`
   - **访问令牌**：粘贴 Token，可点“验证令牌”确认连通性
   - **备份目录**：本地盘如 `D:\backup\gitlab`，或 NAS 路径如 `\\nas\backup\gitlab`
   - **备份范围**：
     - 全部组（all-groups）—— 枚举实例上所有顶层组及其子组
     - 全部用户个人项目（all-users）
     - 指定组（填组路径，如 `team` 或 `team/subteam`）
     - 指定用户的个人项目
4. 点击“开始备份”，下方实时显示 ghorg 日志、进度和结果
5. “仅预览（--dry-run）”可以先看会枚举到哪些项目，不写入文件

## 界面选项说明

| 选项 | 对应 ghorg 参数 | 说明 |
|---|---|---|
| 镜像备份 | `--backup` | `git clone --mirror`，无工作副本，含所有 refs（**备份必需**） |
| 同时导出源码副本 | —（本工具扩展） | 镜像备份完成后，自动从裸仓库导出带源码文件的普通工作副本到 `<备份目录>\_sources\<输出子目录>\...`；下次运行会增量更新 |
| 保留组目录结构 | `--preserve-dir` | 按 GitLab 的组/子组层级保存目录 |
| 克隆 Wiki | `--clone-wiki` | 额外镜像每个项目的 wiki 仓库 |
| 拉取 LFS 文件 | `--fetch-git-lfs` | `git lfs fetch --all`，需要本机已安装 git-lfs |
| 包含子模块 | `--include-submodules` | 对工作副本型克隆有效；mirror 下一般通过全量枚举覆盖内部子模块仓库 |
| 跳过归档项目 | `--skip-archived` | 不备份 archived 的项目 |
| 跳过 Fork | `--skip-forks` | 不备份 fork 出来的项目 |
| 包含共享项目 | `--gitlab-include-shared-projects` | 组内被共享的项目是否也备份（默认包含） |
| 忽略证书错误 | `--insecure-gitlab-client` | 自签 HTTPS 证书时使用（更推荐把 CA 加入系统信任） |
| 仅预览 | `--dry-run` | 只列出将要克隆的仓库，不写入 |
| 跳过结尾大小统计 | `--no-dir-size` | 项目很多时跳过最后的目录体积计算，更快 |
| 并发克隆数 | `--concurrency` | 默认 5，建议 3~8，避免压垮 GitLab 或触发限流 |
| 克隆协议 | `--protocol` | HTTPS（用 Token）或 SSH（需配置好 SSH Key） |
| 过滤正则 | `--match-regex` 等 | 可选，Go 正则语法；留空表示不过滤 |

## 备份目录结构

ghorg 的输出目录由“备份目录 + 子目录”决定，界面里会实时提示实际输出目录：

| 备份范围 | 实际目录 |
|---|---|
| 全部组 | `<备份目录>\all-groups\<组>\<子组>\<项目>` |
| 全部用户 | `<备份目录>\all-users\<用户名>\<项目>` |
| 指定组 | `<备份目录>\group-<组路径>\...` |
| 指定用户 | `<备份目录>\user-<用户名>\<项目>` |

勾选“同时导出源码副本”后，还会生成一份可直接查看源码的工作副本（普通 Git 仓库，默认分支已检出文件）：

```
<备份目录>\_sources\<输出子目录>\<组>\<子组>\<项目>\README.md ...
```

- 已存在的源码副本会 `git fetch` + 重置到默认分支最新提交，并 `git clean -fd`（**不要在源码副本里改文件**）
- 该选项仅在勾选“镜像备份”时可用；不勾镜像备份时本身就是带源码文件的工作副本，无需再导出

- 已存在的镜像仓库会走增量更新（`git remote update`），不会重复全量下载
- 每次运行的完整日志保存在 `<备份目录>\_logs\ghorg-yyyyMMdd-HHmmss.log`
- 运行配置写在 `%LOCALAPPDATA%\GhorgBackup\run\ghorg-run.yaml`（每次覆盖，可查看/复制做排错）
- 界面设置保存在 `%APPDATA%\GhorgBackup\settings.json`；勾选“记住令牌”时令牌用 Windows DPAPI 加密保存（仅当前 Windows 用户可解密）

## 恢复

镜像仓库是 bare 仓库，恢复方式：

```powershell
# 方式一：克隆出工作副本
git clone "D:\backup\gitlab\all-groups\team\sub\app.git" app

# 方式二：推送到新的 GitLab / Git 服务
git -C "D:\backup\gitlab\all-groups\team\sub\app.git" push --mirror https://new-gitlab/team/app.git
```

## 常见问题

- **令牌验证失败（401）**：Token 过期或 scope 不够；需要 `read_api` + `read_repository`。
- **看不到某些项目**：确认 Token 所属账号能看到这些组/项目；`all-groups` 不会包含个人 namespace 的项目，需要再用“全部用户个人项目”跑一次。
- **NAS 很慢**：SMB 上大量小文件较慢，建议先在本地盘跑，再用同步/备份工具（robocopy、restic 等）同步到 NAS；或者在 NAS 侧运行 ghorg 原版（Linux）。
- **误删/勒索**：mirror 会跟随远端删除分支，只保留当前状态；需要历史版本请给 NAS 开快照，或用 restic/borg 做带保留策略的加密备份。
- **自签证书**：勾选“忽略证书错误”可临时绕过（仅对 ghorg 的 API 与 git HTTPS 生效），推荐还是配置系统信任的 CA。
- **杀毒软件拦截**：单文件 EXE 内含压缩的运行时，首次运行会被扫描，稍等几秒即可。

## 从源码重新构建

需要 .NET 10 SDK（Windows）：

```powershell
cd GhorgBackup
dotnet publish -c Release -r win-x64 --self-contained true -o publish
```

`Tools\ghorg.exe` 作为嵌入资源打包进 EXE（资源名 `GhorgBackup.Tools.ghorg.exe`），升级 ghorg 时替换该文件即可。

## 目录结构

```
GhorgBackup/
├─ Program.cs                 入口（DPI、AntdUI 全局配置）
├─ MainForm.cs / .Designer.cs / .resx   主界面与逻辑
├─ Models/AppSettings.cs      设置模型
├─ Services/
│  ├─ GhorgService.cs         释放内嵌 ghorg、生成配置、启动/取消进程
│  ├─ GitLabApi.cs            验证令牌（GET /api/v4/user）
│  └─ SettingsStore.cs        设置 JSON 读写 + DPAPI 加密
├─ Tools/ghorg.exe            内嵌的 ghorg v1.11.19（win-x64）
├─ Assets/app.ico             应用图标
├─ app.manifest               PerMonitorV2 DPI、长路径
└─ publish/GhorgBackup.exe    最终单文件 EXE
```
