# PowerToys Light Switch

这是基于 [Microsoft PowerToys](https://github.com/microsoft/PowerToys) 的定制版本，只保留 Light Switch，用于在 Windows 的浅色和深色主题之间切换。

## 功能

- 使用快捷键手动切换主题。
- 按固定时间、日出日落时间或 Windows 夜间模式自动切换。
- 分别设置是否将主题更改应用于系统和应用程序。
- 支持开机自启、系统托盘退出，以及命令行工具 `PowerToysLightSwitch.CLI`。

Light Switch 在首次运行时默认启用，之后会保留用户保存的开关状态。设置界面包含 Light Switch 和通用设置两个页面。

## 与官方 PowerToys 共存

定制版使用独立的安装目录、配置目录和进程间通信标识：

- 配置和日志：`%LOCALAPPDATA%\Microsoft\PowerToysLightSwitch`
- 当前用户安装目录：`%LOCALAPPDATA%\PowerToysLightSwitch`
- 所有用户安装目录：`%ProgramFiles%\PowerToysLightSwitch`

定制版已关闭官方 PowerToys 更新，需要通过重新构建或安装新的定制版来升级。

## 构建

请先按照[开发文档](./doc/devdocs/readme.md)配置 Windows 开发环境，包括 Visual Studio 的 C++ 和 .NET 开发组件。然后在仓库根目录打开 PowerShell。

构建 x64 Release 版本：

```powershell
.\tools\build\build.ps1 -Platform x64 -Configuration Release
```

构建完成后运行：

```powershell
.\x64\Release\PowerToys.exe
```

生成当前用户安装包：

```powershell
.\tools\build\build-installer.ps1 -Platform x64 -Configuration Release -PerUser true
```

将 `-PerUser` 设为 `false` 可生成所有用户安装包。如果工作区有未提交的更改，脚本会询问是否继续；也可以添加 `-Force` 跳过询问。安装包输出到 `installer\PowerToysSetupVNext\<Platform>\<Configuration>\UserSetup` 或 `MachineSetup`。

使用 `-Platform arm64` 可构建 ARM64 版本。

## 许可证

本项目沿用 Microsoft PowerToys 的 [MIT 许可证](LICENSE)。第三方组件的许可证见 [NOTICE.md](NOTICE.md)。

应用会记录基本诊断数据，详见 [PowerToys 数据与隐私文档](https://aka.ms/powertoys-data-and-privacy-documentation)。
