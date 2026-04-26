# Scroll Capture PDF Tool

一个面向 Windows 的网页区域连续截屏工具，支持固定区域截图、手动或自动滚动采集，并导出为 PDF。

## Highlights

- 自由框选网页截图区域
- 单张截图
- 手动连续截图
- 自动滚动连续截图
- 截图预览、删除、顺序调整
- 纯 .NET 多页 PDF 导出
- 绿色版单文件发布
- 标准安装版打包

## For Users

如果你只是想直接使用软件，请前往 GitHub Releases 页面下载已经打包好的版本。

推荐下载方式：

- `ScrollCapturePdfTool-portable-win-x64.exe`
  绿色版，下载后直接双击运行
- `ScrollCapturePdfTool-setup-win-x64.exe`
  安装版，可选择安装目录、是否创建桌面快捷方式

使用步骤：

1. 打开目标网页。
2. 启动程序并点击“选择区域”。
3. 选择手动连续截图或自动滚动截图。
4. 检查左侧截图顺序，必要时删除或调整。
5. 导出 PDF。

手动模式热键：

- `F8`：截取当前区域
- `F9`：停止当前会话

## For Developers

如果你想从源码开发、调试或二次修改，可以直接拉取仓库后本地构建。

### Requirements

- Windows
- .NET 8 SDK
- PowerShell

如果你需要生成安装版，还需要：

- [Inno Setup 6](https://jrsoftware.org/isinfo.php)

### Clone And Build

```powershell
git clone <your-repo-url>
cd ScrollCapturePdfTool
dotnet build .\ScrollCapturePdfTool.sln --configfile .\NuGet.Config
```

### Run From Source

```powershell
dotnet run --project .\ScrollCapturePdfTool.App\ScrollCapturePdfTool.App.csproj
```

### Portable Build

生成绿色版单文件：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\publish-win-x64.ps1
```

输出目录：

```text
publish/win-x64/
```

说明：

- 产物是 `win-x64` 自包含单文件
- 用户机器不需要预装 .NET
- 适合直接分发给普通用户双击运行

### Installer Build

先安装 [Inno Setup 6](https://jrsoftware.org/isinfo.php)，再执行：

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File .\build-installer.ps1
```

输出目录：

```text
publish/installer/
```

安装版特性：

- 可选安装目录
- 可选桌面快捷方式
- 开始菜单快捷方式
- 卸载入口
- 安装完成后可直接启动程序

## Project Structure

- `ScrollCapturePdfTool.App/`
  应用源码
- `ScrollCapturePdfTool.sln`
  解决方案
- `publish-win-x64.ps1`
  绿色版单文件发布脚本
- `build-installer.ps1`
  安装版打包脚本
- `installer/ScrollCapturePdfTool.iss`
  Inno Setup 安装脚本
- `NuGet.Config`
  NuGet 配置

## Use Cases

- 对“不能复制内容”的网页做阅读留档
- 分段截取长网页并整理成 PDF
- 手动控制滚动节奏，避免自动拼接误差
- 导出适合发送或归档的文档版本

## Known Limitations

- 自动滚动依赖网页对鼠标滚轮或 `PageDown` 的响应
- 懒加载、浮层、动画较多的页面可能需要调大等待时间
- DRM 或受保护内容可能无法正常截取

## License

This project is licensed under the MIT License. See [LICENSE](./LICENSE) for details.
