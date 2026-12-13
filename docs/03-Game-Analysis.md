# 03 · 游戏分析

以下为本机 1.1.33339 的静态分析结果。方法存在不代表已经可以安全拦截。

| 观察位置 | 已知行为 | 接入前验证 |
| --- | --- | --- |
| HeroController.Attack | 普攻出招时调用，攻击日志已接入 | 比对上挑、下劈、连击、挥空和实际受击 |
| HeroActions、InputHandler、HeroController.CanBind | 输入可重绑，CanBind 会检查存活和控制状态 | 用键盘、手柄和改键分别确认实际回血动作及抬起事件。倒地检测不能依赖 CanBind 返回真 |
| GameManager.CreateSaveGameData | 调用 PreparePlayerDataForSave 后包装玩家和场景数据 | 检查准备保存的副作用。联机快照读取独立字段副本 |
| GameManager.SaveGameData、DesktopPlatform.WriteSaveSlot | 涉及平台写槽、备份和在线子系统 | 覆盖排队保存、恢复点、备份、清槽和退出路径 |
| GameManager.BeginSceneTransition | 切换时可能卸载原场景 | 采集离场前状态、落地点、场景就绪和失败回退 |
| SceneData | 持久数据携带场景名、对象 ID、值与变体 | 区分永久、半持久与离场重置 |
| HealthManager、DamageEnemies | 攻击判定与受击分开 | 观察实际伤害、无敌帧、多段和掉落 |

本地分析输出放进受忽略的 Decompiled 或 .local。只提交接口索引和分析结论。升级游戏时复核方法签名、字段和 PlayMaker 事件。未知映射停用相关功能并显示原因。
