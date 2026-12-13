# I01-P24 三维视口节点命令

Owner `M10-S2-I01` · [领取](i01-p23-visual-guidelines.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p24-next)。原 `WpfGfx/include/exports.cs:2266–2342`，完整 `DUCE.Viewport3DVisualNode` 的三个显式定义。各自设置本命令 Type 和目标 Handle，以局部结构地址及对应 `sizeof` 交 P09 两参发送；无条件指令、额外提交或本地输入验证。

- `I01:2273` `internal static void DUCE.Viewport3DVisualNode.SetCamera(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)`：`MilCmdViewport3DVisualSetCamera` 写 `hCamera`，不检查引用类型或零键。
- `I01:2298` `internal static void DUCE.Viewport3DVisualNode.SetViewport(DUCE.ResourceHandle, Rect, DUCE.Channel)`：`MilCmdViewport3DVisualSetViewport` 原样写矩形，无归一化或 Rect.Empty 分支。
- `I01:2323` `internal static void DUCE.Viewport3DVisualNode.Set3DChild(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)`：`MilCmdViewport3DVisualSet3DChild` 写 `hChild`，不在包装检查既有父节点或持有引用。

候选定位限 `WpfGfxShape/Code` 的 `Viewport3DVisualSet…`，实读 `Core/GeneratedRenderDataVisual3DResources.cs:270–275`：相机／孩子命令要求 12 字节、允许零键清槽；非零校验类型，孩子另有限制父关系；视口要求 40 字节并读 `MilRectD`，更新后通知。候选消费规则与原发送层不同层，不能判原 `sizeof` 与生产消费等价。布局、零键解除、父关系与监听寿命及有效出错传播仍 `NeedsEvidence`；后续核原协议、消费者和提交链。

方法 +3／+3，支持与导入不增；I01 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P25：从 `exports.cs:2344` 核 `DUCE.Visual3DNode`，以本类有界命令为范围，不重复视口节点或二维树命令。
