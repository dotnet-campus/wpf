# I01-P22 视觉子节点变更命令

Owner `M10-S2-I01` · [领取](i01-p21-visual-render-properties.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p22-next)。原 `WpfGfx/include/exports.cs:2109–2183`。各本体用局部命令和对应 `sizeof` 经 P09 发送，无局部条件指令、闭批或提交。

- `I01:2114` `internal static void DUCE.CompositionNode.RemoveChild(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)`：`MilCmdVisualRemoveChild` 写目标父键和 `hChild`；不查孩子是否存在。
- `I01:2139` `internal static void DUCE.CompositionNode.RemoveAllChildren(DUCE.ResourceHandle, DUCE.Channel)`：`MilCmdVisualRemoveAllChildren` 仅写目标父键；不枚举孩子，不等于循环发送 RemoveChild。
- `I01:2162` `internal static void DUCE.CompositionNode.InsertChildAt(DUCE.ResourceHandle, DUCE.ResourceHandle, UInt32, DUCE.Channel)`：调试断言父键非空，`MilCmdVisualInsertChildAt` 写父、子及原样索引；不检查上界、既有父节点或环。

候选直边沿 P20 已读 `Core/GeneratedVisualTargetResources.cs:152–167`，三命令分别路由到 `RemoveChild`、`RemoveAll`、`InsertChild`，派发不能证明树变更等价。报文 ABI、边界索引、重复或不存在孩子、提交顺序和引用寿命仍 `NeedsEvidence`；后续查消费者本体与调用批约束。

方法 +3／+3，支持与导入不增；I01 `PendingExpansion`，正式门不动，四格 `NotRun`，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P23：自 `exports.cs:2185` 核 `SetGuidelineCollection` 可变载荷和分段发送，独立于固定子节点报文。
