# I01-P05 通道消息声明与布局

Owner `M10-S2-I01` · [领取](i01-p04-channel-message-imports.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p05-next)。原 `WpfGfx/include/exports.cs:283–343`，同一消息布局族合批；不重计 P04 的 Peek 导入。

- `:288–300` 枚举 `Type`：`Invalid=0x00`、`SyncFlushReply=0x01`、`Caps=0x04`、`PartitionIsZombie=0x06`、`SyncModeStatus=0x09`、`Presented=0x0A`、`BadPixelShader=0x10`、`ForceDWORD=unchecked((int)0xffffffff)`。
- `:302–328` 四个载荷均为 `Explicit, Pack=1`：`CapsData` 在 0/4/8 放 `Int32 CommonMinimumCaps`、`UInt32 DisplayUniqueness`、`MilGraphicsAccelerationCaps Caps`；`PartitionIsZombieStatus` 与 `SyncModeStatus` 各在 0 放 `int`（分别为 `HRESULTFailureCode`、`Enabled`）；`Presented` 在 0/4/8 放 `MIL_PRESENTATION_RESULTS`、`int RefreshRate`、`long PresentationTime`。
- `:333–342` `Message` 同为 `Explicit, Pack=1`：0 为 `Type`、4 为 `int Reserved`，偏移 8 叠放 `Caps`、`HRESULTFailure`、`Presented`、`SyncModeStatus`。有标识不等于有显式载荷成员，不能从本窗推出未列消息如何消费。
- 直接对照 `processed/wgx_core_types.h:648–666,1660–1681`：原生 `MIL_MESSAGE` 亦声明 pack 1、枚举／保留字段后接联合；`Tier` 与托管 `Caps` 同为 `0x04`，原生联合还列其他分支。该边留 M12 原归属，不计入 I01，不判载荷行为等价。Peek 是已知封送入口；实际绑定、嵌套尺寸、x86/x64 尺寸与传入长度、保留位和未表示消息的生产／消费仍 `NeedsEvidence`，后续核对应编译输入和调用端读写，不以源码偏移代替实测。

仅支持 +1，方法与导入 +0；I01 `PendingExpansion`，正式分母和门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P06：从 `exports.cs:345` 核 `ChannelSet` 及 `Channel` 创建、句柄状态与关闭职责；不重复本包布局或既有导入。
