# D05-P08 合成、连接与通道出口

Owner `M10-S2-D05` · [领取](d05-p07-buffer-stream-version.md#next) · [原账](checklist-002.md#d05-task) · [权威账](index.md#d05-local) · [动态](../../reviews/m01-av/index.md#m10-d05-p08-next)。仅 `wpfgfx.def:59–72`；原定义均为 `core/uce/apifunc.cpp`，键回连 [M02 Q02/F003](../m02-composition/methods-q02.md)，不复审方法。

| `.def` 行与出口 | 原定义行／Q02 方法 | 候选 `Abi` 的同名 `EntryPoint` |
|---|---|---|
| 59 `MilCompositionEngine_EnterCompositionEngineLock` | 783／M030 | `UceChannelExports.Notifications.cs:9` |
| 60 `MilCompositionEngine_ExitCompositionEngineLock` | 797／M031 | 同文件 :12 |
| 61 `MilCompositionEngine_GetComposedEventId` | 865／M034 | 同文件 :15 |
| 62 `MilConnection_CreateChannel` | 228／M009 | `UceChannelExports.cs:149` |
| 63 `MilConnection_DestroyChannel` | 261／M010 | 同文件 :220 |
| 64 `MilChannel_CommitChannel` | 291／M012 | 同文件 :444 |
| 65 `MilChannel_CloseBatch` | 276／M011 | 同文件 :433 |
| 66 `WgxConnection_Create` | 186／M007 | 同文件 :40 |
| 67 `WgxConnection_ShouldForceSoftwareForGraphicsStreamClient` | 150／M006 | `SystemPolicyExports.cs:23` |
| 68 `WgxConnection_SameThreadPresent` | 129／M005 | `UceChannelExports.cs:80` |
| 69 `WgxConnection_Disconnect` | 212／M008 | 同文件 :133 |
| 70 `MilCompositionEngine_InitializePartitionManager` | 73／M002 | `PartitionManagerExports.cs:58` |
| 71 `MilCompositionEngine_UpdateSchedulerSettings` | 92／M003 | 同文件 :84 |
| 72 `MilCompositionEngine_DeinitializePartitionManager` | 111／M004 | 同文件 :90 |

按出口前缀在 `WpfGfxShape/Code` 查 `EntryPoint`，逐名与原文本及 Q02 定义位置核对。新增 14 条，累计 54／106；不证明调用约定、句柄/锁/分区语义、有效配置或 x86/x64 实际绑定。方法 +0／+0；D05 `PendingExpansion`，正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 D05-P09：只核 `wpfgfx.def:74–99` 的播放器、工具、消息、资源和命令出口，保留条件键及未证项，不复审方法。
