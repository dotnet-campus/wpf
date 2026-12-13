# I01-P04 资源释放、通知与通道消息导入

Owner `M10-S2-I01` · [领取](i01-p03-command-imports.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p04-next)。`WpfGfx/include/exports.cs:238–281`，只计支持。

- :239 `MilResource_ReleaseOnChannel`：通道与资源键，另出 `int deleted`；:271 `MilResource_GetRefCountOnChannel` 同类输入、另出 `uint refCount`。不从声明推断释放后生命周期或计数快照。
- :246 `MilChannel_SetNotificationWindow`：通道、窗口句柄与 `WindowMessage`。:253 `MilComposition_WaitForNextMessage` 声明计数、`IntPtr[]`、整数 `bWaitAll`、无符号超时及整数出参；:281 将无限等待常量声明为 `UInt32.MaxValue`。
- :263 `MilComposition_PeekNextMessage` 声明 `out MilMessage.Message`、以 `IntPtr` 表示的大小、以及 `out int messageRetrieved`；结构在后窗。五条均返回 `int`，与各自出参分开；数组／结构封送、错误传播、实际入口和句柄行为仍 `NeedsEvidence`。

支持 +1、导入声明 +5（I01 累计 19），方法 +0／+0；I01 **3／3**、M10 **433／433**。I01 `PendingExpansion`，正式分母和门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P05：从 `exports.cs:283` 核 `MilMessage` 标识、各载荷及消息联合布局的声明支持；不重复消息导入，不把显式偏移当作实测 ABI。
