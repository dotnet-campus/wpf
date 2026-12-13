# I01-P28 窗口设置与失效提交

Owner `M10-S2-I01` · [领取](i01-p27-generic-target.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p28-next)。原 `WpfGfx/include/exports.cs:2715–2795`，两个 `DUCE.CompositionTarget` 本体无条件指令。

- `I01:2721` `internal static void DUCE.CompositionTarget.UpdateWindowSettings(DUCE.ResourceHandle, NativeMethods.RECT, Color, float, MILWindowLayerType, MILTransparencyFlags, bool, bool, bool, int, DUCE.Channel)`：`MilCmdTargetUpdateWindowSettings` 写目标、矩形、ScRGBA、常量 Alpha、层类型及透明标志；把 Child、RTL、Enabled 分别变为 0/1，cookie 转 uint。`sizeof` 交两参 `SendCommand`，没有本地掩码、闭批、提交或提取事件句柄（注释提及 SafeWaitHandle，但本体不做）。
- `I01:2771` `internal static void DUCE.CompositionTarget.Invalidate(DUCE.ResourceHandle, ref NativeMethods.RECT, DUCE.Channel)`：`MilCmdTargetInvalidate` 从 ref 读取矩形值而不回写，显式按非独立批发送，然后顺序 CloseBatch、Commit；前一步抛出即不进入后一步，本地没有补偿或等待呈现。零通道和 HRESULT 转换沿 P07/P09，不重计。

候选沿 `MilCommand.TargetUpdateWindowSettings` 和 P27 的目标 switch，实读 `Core/GeneratedVisualTargetResources.cs:250,272–305`。设置要求 HWND 类型、72 字节与受限 layer/transparency；非子窗口启用可因 cookie 不匹配直接返回，改尺寸时可转调 Resize 并传播失败。失效消费要求 24 字节、存矩形并递增计数，不证明原包装提交后立即呈现。ABI、跨批窗口重排、实际 cookie/透明行为和失败后的状态仍 `NeedsEvidence`；后续核原消费与调用批队列。

方法 +2／+2，支持和导入不增；I01 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P29：自 `exports.cs:2797` 核分区非交互策略通知与 ETW 命令这两个尾部通知包装；IResource 声明另计支持，不混入方法数。
