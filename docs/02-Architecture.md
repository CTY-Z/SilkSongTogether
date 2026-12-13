# 02 · 代码架构

## 工程边界

当前只有 SilkSongTogether 插件工程。v0.2 起按下表拆分，三个运行时项目均使用 netstandard2.1，离线测试使用 .NET 10。

| 工程 | 依赖 | 职责 |
| --- | --- | --- |
| SilkSongTogether.Protocol | 标准库 | 消息、序列化、快照传输、传输接口 |
| SilkSongTogether.Core | Protocol | 会话、权限、进度、资产、战斗与救援规则 |
| SilkSongTogether | Core、Protocol、游戏程序集、Unity、Steamworks.NET、BepInEx | 插件生命周期、适配、Harmony、PlayMaker、Steam、UI 与远程表现 |
| Core.Tests / Protocol.Tests / Simulation | 对应纯 C# 工程 | 可控时钟、虚拟连接、内存存档、多人事件回放 |

部署时只复制三个自研 DLL，游戏及加载器依赖由运行环境提供。游戏路径留在本机配置。沿用现有插件 GUID 与 F4 配置键。

## 模块和职责

| 目录或服务 | 唯一职责 |
| --- | --- |
| Bootstrap / SessionManager | 构造和销毁服务，控制离线、握手、同步、游玩、重连与退出 |
| Game/Hooks、Game/Adapters、Game/PlayMaker | 把引擎事件转换成游戏意图，将已确认结果写回场景，防止回写再次发包 |
| SteamTransport / MessageRouter | 实现 INetworkTransport，验证来源、解码并排队 |
| WorldStateManager / SnapshotManager | 唯一提交世界变更，管理世界版本与快照 |
| SceneAuthorityManager / SceneSyncManager | 跟踪成员、模拟者、权限代次与交接 |
| PlayerSyncService / Presentation | 本地角色采样、远端插值、动画、特效 |
| InventoryManager / ProgressionManager | 资产交易、能力、机关和任务规则 |
| CombatManager / EnemySyncManager | 房间内命中、敌人状态与掉落请求 |
| ReviveManager / BossSyncManager | 会话级倒地与团灭、战斗名单、再入限制和胜负 |
| GuestSaveGuard / SaveManager | 客机写入隔离、房主存档与退出恢复 |
| UI / Diagnostics | 联机菜单、等待提示、救援进度、日志与统计 |

## 数据流

游戏输入 → 适配器 → 玩家请求 → 规则检查 → 权威结果 → 主线程写回 → UI。房主自己的请求也走相同规则。传输回调只接收纯数据，Unity 对象仅在主线程读写。

用 ISessionClock 驱动救援和超时测试，IWorldStateStore 提供只读快照和版本化提交，ISaveBackend 区分房主存储与客机内存，IEntityRegistry 负责本地对象和网络 ID 的相互映射。核心模块不得依赖 Unity 单例。退出时清理网络回调、房间对象和当局状态，离线时联机补丁直接放行。
