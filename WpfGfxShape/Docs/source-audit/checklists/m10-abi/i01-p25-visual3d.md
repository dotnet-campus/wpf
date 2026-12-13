# I01-P25 三维视觉节点命令

Owner `M10-S2-I01` · [领取](i01-p24-viewport3d.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p25-next)。原 `WpfGfx/include/exports.cs:2344–2471`。`DUCE.Visual3DNode` 完整五定义，均以本命令标识、目标键、局部结构地址与对应 `sizeof` 经 P09 两参发送；不自行闭批、提交或转换失败，无条件指令。

- `I01:2351` `internal static void DUCE.Visual3DNode.RemoveChild(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)`：`MilCmdVisual3DRemoveChild` 写子键，不做成员测试。
- `I01:2376` `internal static void DUCE.Visual3DNode.RemoveAllChildren(DUCE.ResourceHandle, DUCE.Channel)`：`MilCmdVisual3DRemoveAllChildren` 只带目标，无逐项枚举。
- `I01:2399` `internal static void DUCE.Visual3DNode.InsertChildAt(DUCE.ResourceHandle, DUCE.ResourceHandle, UInt32, DUCE.Channel)`：调试断言目标非空，`MilCmdVisual3DInsertChildAt` 带子键与原样索引，无本地范围或父关系校验。
- `I01:2427` `internal static void DUCE.Visual3DNode.SetContent(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)`：`MilCmdVisual3DSetContent` 写内容键，不校验资源类型。
- `I01:2452` `internal static void DUCE.Visual3DNode.SetTransform(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)`：`MilCmdVisual3DSetTransform` 写变换键，不校验资源类型。

候选搜索 `WpfGfxShape/Code` 下 `MilCommand.Visual3D…`，读 `Core/GeneratedRenderDataVisual3DResources.cs:253–261`：依赖变更检查长度与类型、零键清槽；树变更检查索引、父关系和祖先，移除后清父并解绑监听。两层不同，不把检校差异直接判缺陷。原协议、有效批顺序、失败状态与所有权仍 `NeedsEvidence`；后续对照原消费者和队列，候选定义不计。

方法 +5／+5，支持及导入不增；I01 `PendingExpansion`，四格 `NotRun`，正式门不动，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P26：从 `exports.cs:2473` 核 `DUCE.CompositionTarget` 的 HWND 初始化及紧邻目标职责，按签名与状态转换划窗。
