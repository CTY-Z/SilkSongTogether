# SilkSongTogether

《空洞骑士：丝之歌》的合作 Mod 原型。当前插件支持游戏内日志查看，尚未实现联机、世界同步或存档读写。

开发计划见 [文档索引](docs/README.md) · [分阶段路线](docs/01-Development-Roadmap.md) · [代码架构](docs/02-Architecture.md) · [倒地救援与回椅](docs/11-Death-Revive.md)。

## 游戏内日志

在主菜单或游戏中按 **F4** 打开或关闭日志窗口。按 **Test log** 写入一条测试消息。**Clear** 只清空窗口缓存，不改动 `BepInEx/LogOutput.log`。拖动标题栏可以移动窗口。窗口不会暂停游戏。

插件通过 `Logger.LogEvent` 监听自身日志。使用 `Logger.LogInfo("消息")`、`Logger.LogWarning("警告")` 或 `Logger.LogError("错误")` 即可在窗口查看输出。窗口只保留最近 200 条，最新的在顶部。Unity 的 `Debug.Log` 和其他插件的日志不在此窗口显示。

如需改键，在配置管理器中调整 `SilkSongTogether → Diagnostics → ToggleLogWindow`。

普通攻击按出招记录，每次 `HeroController.Attack` 结束时输出一条日志，挥空也记录。示例：

```text
[SilkSongTogether] Attack | Crest=Hunter | normal/Swing | EstDamage=5
```

`Crest` 为纹章 ID，后面是攻击方向和招式名。`EstDamage` 为出招时的预计伤害，未结算暴击、目标减伤和多段命中。部分特殊动作由状态机接管，无法确定招式伤害时显示 `BaseDamage`（针的基础伤害）。这些数值不代表敌人实际扣血量。

## 本地开发

使用 Windows x64、.NET 10 SDK 和 Steam 版游戏。工程目标为 `netstandard2.1`，直接引用本机游戏和 BepInEx 的程序集，无需 Unity Editor。

1. 关闭游戏。若已有加载器，先备份其文件与配置。
2. 将 [BepInExPack Silksong 1.0.3](https://thunderstore.io/c/hollow-knight-silksong/p/silksong_modding/BepInExPack_Silksong/) 中 `BepInExPack/` 下的 Windows 文件与 `BepInEx/` 部署到游戏目录。再用 [BepInEx 5.4.23.6](https://github.com/BepInEx/BepInEx/releases/tag/v5.4.23.6) 的 `BepInEx_win_x64_5.4.23.6.zip` 更新加载器，保留专用的 `BepInEx/config/BepInEx.cfg`。
3. 可选安装 [Configuration Manager 19.1](https://github.com/BepInEx/BepInEx.ConfigurationManager/releases/tag/v19.1) 的 BepInEx 5 版本，将包中的 `BepInEx/` 合并到游戏目录。
4. 在仓库根目录复制 [路径模板](SilksongPath.props.example)，将 `SilksongFolder` 改成游戏可执行文件所在的目录。已有本机配置时跳过复制。Git 会忽略 `SilksongPath.props`。

```powershell
Copy-Item -LiteralPath .\SilksongPath.props.example -Destination .\SilksongPath.props
```

## 查看代码

用 VS Code 打开仓库根目录。插件入口在 [SilkSongTogetherPlugin.cs](src/SilkSongTogether/SilkSongTogetherPlugin.cs) 的 `Awake()`，游戏引用和部署目标在 [SilkSongTogether.csproj](src/SilkSongTogether/SilkSongTogether.csproj)。

可选分析工具不随仓库分发。将 [ILSpy](https://github.com/icsharpcode/ILSpy/releases) 的 Windows x64 压缩包解压到 `Tools\ILSpy`。首次使用命令行工具时在仓库根目录运行 `dotnet tool install ilspycmd --version 11.3.0.10298 --tool-path .\Tools\ILSpyCmd`。

要看游戏逻辑，用 `Tools\ILSpy\ILSpy.exe` 打开游戏目录下的 `Hollow Knight Silksong_Data\Managed\Assembly-CSharp.dll`。搜索 `SaveGameData` 查看存档结构，再搜索 `GameManager` 查看 `SaveGame` 和 `LoadGame`。反编译结果用于理解逻辑，改动写在插件工程里。部分机关和敌人的行为还需要在运行时观察 PlayMaker 状态机。

也可以在仓库根目录用 PowerShell 查看单个类型。以下命令从本机配置读取游戏目录。

```powershell
$game = ([xml](Get-Content -Raw .\SilksongPath.props)).Project.PropertyGroup.SilksongFolder
$assembly = Join-Path $game 'Hollow Knight Silksong_Data\Managed\Assembly-CSharp.dll'
& .\Tools\ILSpyCmd\ilspycmd.cmd --disable-updatecheck -t SaveGameData $assembly
```

## 构建和验证

在仓库根目录运行 `dotnet build` 仅编译。关闭游戏后执行以下命令即可编译并部署到 `BepInEx/plugins/SilkSongTogether/`。

```powershell
dotnet build -p:DeployMod=true
```

首次练习可以在 `Awake()` 中临时加入 `Logger.LogInfo("SST test 001");`。保存、部署，重新启动游戏到主菜单，然后在仓库根目录检查本次启动的日志。

```powershell
$game = ([xml](Get-Content -Raw .\SilksongPath.props)).Project.PropertyGroup.SilksongFolder
$log = Join-Path $game 'BepInEx\LogOutput.log'
Get-Content -LiteralPath $log -Tail 100 -Wait | Select-String 'SilkSongTogether|SST test 001|Error|Exception'
```

看到 `SilkSongTogether loaded.` 表示插件已加载，看到本次新增的 `SST test 001` 才能确认运行的是新代码。按 Ctrl+C 停止跟踪。练习结束后移除临时日志并重新部署。

配置管理器默认按 F1 打开。如果与截图冲突，可将 `Show config manager` 改为 F2。可以在 `SilkSongTogether → Diagnostics` 切换 `LogEnvironment`。关闭后重启游戏，加载提示仍会出现，环境版本详情应消失。测试后可重新开启。

若要停用本插件，关闭游戏后将 `SilkSongTogether.dll` 移出插件目录即可。下载包、工具、备份和构建输出均不进入版本库。
