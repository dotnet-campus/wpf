# I01-P27 打印目标初始化及通用设置

Owner `M10-S2-I01` · [领取](i01-p26-hwnd-target.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p27-next)。原 `WpfGfx/include/exports.cs:2600–2713`，四个 `DUCE.CompositionTarget` 固定报文，均以局部结构地址和对应 `sizeof` 发送，不自行闭批或提交；无条件指令。

- `I01:2605` `internal static void DUCE.CompositionTarget.PrintInitialize(DUCE.ResourceHandle, IntPtr, int, int, DUCE.Channel)`：`MilCmdGenericTargetCreate` 设置目标，HWND 和 dummy 清零；渲染目标指针直接转 `UInt64`，不走 P26 的 HWND 转换链，宽高直接转 `UInt32`。显式非独立批；包装未显式获取或释放指针引用。
- `I01:2638` `internal static void DUCE.CompositionTarget.SetClearColor(DUCE.ResourceHandle, Color, DUCE.Channel)`：`MilCmdTargetSetClearColor` 填 `ScB/ScR/ScG/ScA` 到对应成员，无本地钳位或预乘。
- `I01:2667` `internal static void DUCE.CompositionTarget.SetRenderingMode(DUCE.ResourceHandle, MILRTInitializationFlags, DUCE.Channel)`：`MilCmdTargetSetFlags` 写无符号标志，不掩码或校验组合。
- `I01:2694` `internal static void DUCE.CompositionTarget.SetRoot(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)`：`MilCmdTargetSetRoot` 直接写 `hRoot`，不校验键或修改本地依赖。

候选在 `WpfGfxShape/Code` 定位 `CreateGenericTarget`，读 `Core/GeneratedVisualTargetResources.cs:307–322`，另沿 P26 的 `:237–251`：打印通用目标消费检查类型与长度，为非零指针获取自身引用后换槽并释放旧引用；颜色按结构读入、flags 有允许掩码、Root 带类型约束和监听更新。不同层证据不结转候选方法；指针跨排队寿命、位宽布局、有效标志、颜色消费者和失败传播仍 `NeedsEvidence`，后续查调用者持有与原消费链。

方法 +4／+4，支持和导入不增；I01 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P28：从 `exports.cs:2715` 核 `UpdateWindowSettings` 与 `Invalidate`（窗口状态与显式提交），不重计 P07 的提交包装。
