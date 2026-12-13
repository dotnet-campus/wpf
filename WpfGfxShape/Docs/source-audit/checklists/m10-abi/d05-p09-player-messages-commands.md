# D05-P09 播放器、工具与消息／命令出口

Owner `M10-S2-D05` · [领取](d05-p08-composition-connection.md#next) · [原账](checklist-002.md#d05-task) · [权威账](index.md#d05-local) · [动态](../../reviews/m01-av/index.md#m10-d05-p09-next)。仅 `wpfgfx.def:74–99`。`Q02` 指 [M02 Q02/F003](../m02-composition/methods-q02.md) 的 `core/uce/apifunc.cpp`；候选路径相对 `WpfGfxShape/Code/WpfGfxShape/Abi`。

| `.def` 行与出口 | 原定义行／既有键 | 候选同名 `EntryPoint` |
|---|---|---|
| 74 `MilPlayer_Create` | Q02 :802／M032 | `RetailPlayerExports.cs:9` |
| 75 `MilPlayer_Process` | Q02 :824／M033 | `RetailPlayerExports.cs:12` |
| 77 `MilUtility_GetTileBrushMapping` | Q02 :888／M035 | `TileMappingExports.cs:10` |
| 78 `MilUtility_CopyPixelBuffer` | `core/common/exports.cpp:291` | `PixelBufferExports.cs:9` |
| 80 `MilComposition_SyncFlush` | Q02 :308／M013 | `UceChannelExports.cs:463` |
| 82 `MilComposition_PeekNextMessage` | Q02 :323／M014 | `UceChannelExports.cs:121` |
| 83 `MilComposition_WaitForNextMessage` | Q02 :343／M015 | `UceChannelExports.Notifications.cs:52` |
| 85 `MilResource_CreateOrAddRefOnChannel` | Q02 :385／M016 | `UceChannelExports.cs:257` |
| 86 `MilResource_DuplicateHandle` | Q02 :403／M017 | `UceChannelExports.cs:272` |
| 87 `MilResource_ReleaseOnChannel` | Q02 :425／M018 | `UceChannelExports.cs:290` |
| 88 `MilResource_GetRefCountOnChannel` | Q02 :444／M019 | `UceChannelExports.cs:344` |
| 90 `MilChannel_GetMarshalType` | Q02 :481／M021 | `UceChannelExports.Notifications.cs:18` |
| 91 `MilChannel_SetReceiveBroadcastMessages` | Q02 :463／M020 | `UceChannelExports.Notifications.cs:30` |
| 92 `MilResource_SendCommand` | Q02 :499／M022 | `UceChannelExports.cs:357` |
| 93 `MilChannel_BeginCommand` | Q02 :523／M023 | `UceChannelExports.cs:308` |
| 94 `MilChannel_AppendCommandData` | Q02 :547／M024 | `UceChannelExports.cs:321` |
| 95 `MilChannel_EndCommand` | Q02 :570／M025 | `UceChannelExports.cs:333` |
| 96 `MilResource_CreateCWICWrapperBitmap` | Q02 :662／M027 | `BitmapSourceExports.cs:9` |
| 97 `MilResource_SendCommandBitmapSource` | Q02 :718／M028 | `UceChannelExports.cs:392` |
| 98 `MilResource_SendCommandMedia` | Q02 :600／M026 | `UceChannelExports.cs:417` |
| 99 `MilChannel_SetNotificationWindow` | Q02 :757／M029 | `UceChannelExports.Notifications.cs:41` |

按出口前缀搜索 `WpfGfxShape/Code` 的 `EntryPoint`；原定义回连 Q02 或以 `WpfGfx` 源码名称定位。M032/M033 的 `PRERELEASE` 与 `else` 分支继续由 Q02 保留，见原文件 :810–818、:837–849；每个名称只计一个文本出口，候选命名不能证明任一有效分支绑定或对等。像素拷贝只记定位，不另立方法键。新增 21 条，累计 75／106；方法 +0／+0，D05 `PendingExpansion`，正式门及分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 D05-P10：只核 `wpfgfx.def:101–140` 的几何及剩余出口，包括既有条件边；不复审方法。
