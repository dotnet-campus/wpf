# I01-P26 合成目标 HWND 初始化与 DPI 变更

Owner `M10-S2-I01` · [领取](i01-p25-visual3d.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p26-next)。原 `WpfGfx/include/exports.cs:2473–2598`，两个 HWND 专属命令，均经 P09 以各自结构地址、`sizeof`、`sendInSeparateBatch=false` 发送，无条件指令、闭批或提交。

- `I01:2482` `internal static void DUCE.CompositionTarget.HwndInitialize(DUCE.ResourceHandle, IntPtr, int, int, bool, int, DpiScale, DUCE.Channel)`：`MilCmdHwndTargetCreate` 写目标，HWND 经指针和 `UIntPtr` 再转 `UInt64`，源码注释意在避免符号扩展。宽高直接转 `UInt32`，无本地范围检查。清色为不透明黑；始设立即呈现与保留内容，按 `softwareOnly`、多屏裁剪三态偏好及脏矩形开关增补位。位图键、stride、像素格式、section、masterDevice 置零，DPI 上下文与两轴缩放原样写入。
- `I01:2576` `internal static void DUCE.CompositionTarget.ProcessDpiChanged(DUCE.ResourceHandle, DpiScale, bool, DUCE.Channel)`：`MilCmdHwndTargetDpiChanged` 写目标、两轴缩放和整数 `AfterParent` 1/0；不更新本地目标，不等待消费者完成。

候选沿 `WpfGfxShape/Code` 的 `MilCommand.HwndTargetCreate` 命中，核 `Core/GeneratedVisualTargetResources.cs:237–270`：HWND 创建要求目标类型和 92 字节，拒绝部分类型标志，调用硬件目标创建，成功后才换目标并释放旧目标；所读 switch 无专门 DPI 分支，只作为局部边界。实际 HWND 位宽、标志及默认值的消费、软件路径、DPI 路由和失败后目标寿命仍 `NeedsEvidence`；后续查有效协议、原／候选路由和调用者配置。不重复计候选定义。

方法 +2／+2，支持及导入不增；I01 `PendingExpansion`，四格 `NotRun`，正式门不动，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P27：从 `exports.cs:2600` 核 `CompositionTarget.PrintInitialize` 及邻接目标通用命令，保留指针所有权、颜色转换等差异。
