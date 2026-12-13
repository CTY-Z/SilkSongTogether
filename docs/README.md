# SilkSongTogether 开发文档

**当前是 v0.1.0 调试原型。** 后续版本描述的是开发目标。除明确标为已验证的内容外，均不能作为现有功能使用。

两名 Steam 好友共同推进房主存档。普通地图可分开探索，房主在游戏内邀请，客机从主菜单加入。房主程序自动确认世界变更，玩家无需逐项批准。主线、能力、解锁、货币及库存共享，配装与角色即时状态独立。单机默认关闭联机会话。

## 阅读路线

| 开发问题 | 设计与验收 |
| --- | --- |
| 先做什么，怎样算完成 | [开发路线](01-Development-Roadmap.md) · [测试清单](14-Testing.md) |
| 如何分工程、接入游戏 | [架构](02-Architecture.md) · [游戏分析](03-Game-Analysis.md) |
| 如何加入、重连、保护个人档 | [协议](04-Network-Protocol.md) · [世界同步](05-World-Synchronization.md) · [存档隔离](10-Save-Isolation.md) |
| 分头跑图和会合 | [场景模拟](06-Scene-Authority.md) · [玩家同步](07-Player-Synchronization.md) |
| 战斗和共同成长 | [战斗](08-Combat-Synchronization.md) · [共享资产与进度](09-Inventory-Progression.md) |
| 有人倒地、放弃或灭团 | [死亡与救援](11-Death-Revive.md) · [Boss 战](12-Boss-Synchronization.md) |
| 如何排查和发布 | [调试](13-Debug-Tools.md) · [兼容性](15-Compatibility.md) · [变更记录](16-Changelog.md) |

每次迭代标记「待开发 / 已实现 / 离线通过 / 实机通过」。实机结果由玩家提供，记录游戏版本、双方视角和复现步骤。日常开发不自动启动游戏。
