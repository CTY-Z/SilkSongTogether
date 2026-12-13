# 04 · 网络协议

v0.3 起复用游戏的 Steam 初始化和回调环境。Steam 大厅用于邀请和身份核对，SteamNetworkingSockets 负责收发。一个房主连接一个客机，协议以玩家 ID 寻址，避免写死为两个本地槽位。不开启陌生人自动入房。

| 阶段 | 消息 | 规则 |
| --- | --- | --- |
| 建连 | Hello、Welcome、Reject | 验证大厅成员、游戏版本、Mod 版本和协议版本。拒绝时说明原因 |
| 加入 | SnapshotBegin / Chunk / End、Ready | 可靠分块，检查声明长度、总量与校验和。完成增量追赶后开放控制 |
| 游玩 | ActionRequest、ActionResult、WorldDelta | 可靠有序。连接确定发送者，按会话与请求 ID 去重 |
| 场景 | SceneEnter、Handoff、SceneReady | 可靠。场景标识和权限代次必须匹配 |
| 战斗 | Attack、HitResult、Downed、Revive、GiveUp、Wipe | 可靠。救援和放弃关联同一次倒地，团灭依据唯一结算 ID |
| 连续状态 | PlayerPose、EnemyPose | 可丢弃旧包。初始玩家 30 Hz，普通敌人 15 Hz，Boss 20 Hz |
| 维护 | Heartbeat、Resync、Leave | 心跳 1 Hz，异常时冻结共享操作并请求恢复 |

使用有版本号的二进制消息，显式定义字段、长度上限和合法枚举。禁止直接反序列化远端指定类型、传递本机路径或接受客户端提交的余额。快照采用分块限速，不挤占实时控制消息。

离线模拟覆盖截断、超长、乱序、重放、断开和过期会话。线上诊断只记录消息种类、字节数、时间和拒绝原因。
