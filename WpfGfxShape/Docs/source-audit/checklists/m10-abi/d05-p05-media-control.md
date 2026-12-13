# D05-P05 媒体生命周期、控制与位置出口

Owner `M10-S2-D05` · [领取](d05-p04-factory-resource-target.md#next) · [原账](checklist-002.md#d05-task) · [权威账](index.md#d05-local) · [动态](../../reviews/m01-av/index.md#m10-d05-p05-next)。表中名称统一前缀 `MILMedia`，仅 `wpfgfx.def:24–32`。

| 原文本行/后缀 | 原定义与证据 | 候选 `Abi/MediaExports.cs` |
|---|---|---|
| :24 Open | `A16:201` [P21](a16-p21-media-lifecycle.md) | :25–26 `int(nint, char*)` |
| :25 Stop | `A16:212` [P21](a16-p21-media-lifecycle.md) | :28–29 `int(nint)` |
| :26 Close | `A16:221` [P21](a16-p21-media-lifecycle.md) | :31–32 `int(nint)` |
| :27 GetPosition | `A16:230` [P22](a16-p22-media-position.md) | :34–35 `int(nint, long*)` |
| :28 SetPosition | `A16:241` [P22](a16-p22-media-position.md) | :37–38 `int(nint, long)` |
| :29 SetVolume | `A16:263` [P23](a16-p23-media-double.md) | :43–44 `int(nint, double)` |
| :30 SetBalance | `A16:274` [P23](a16-p23-media-double.md) | :46–47 `int(nint, double)` |
| :31 SetIsScrubbingEnabled | `A16:284` [P24](a16-p24-media-bool.md) | :49–50 `int(nint, byte)` |
| :32 SetRate | `A16:252` [P23](a16-p23-media-double.md) | :40–41 `int(nint, double)` |

在 `WpfGfxShape/Code` 搜九名并回读 `WpfGfxShape/Abi/MediaExports.cs:25–50`（相对搜索根）：九个命名声明精确同名、均为 `CallConvStdcall`。此对照不扩大 Balance/Rate 验收，不消除位置单位、原 `bool`/候选 `byte` 与槽位行为待证；有效 `.i`、x86/x64 PE 实际出口和调用 ABI 仍需取证。

新增 9 条静态对照，方法 +0／+0；D05 `PendingExpansion`，正式门与分母不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 D05-P06：只核 `wpfgfx.def:33–45` 媒体状态、进度、元数据和通知出口的原 owner 与候选命名声明，不复审方法或认证绑定。
