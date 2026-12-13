# I01-P21 视觉节点透明度及相邻属性命令

Owner `M10-S2-I01` · [领取](i01-p20-visual-properties.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p21-next)。原 `WpfGfx/include/exports.cs:1974–2107`。五个静态本体均写入各自 `MILCMD` 标识和视觉目标 Handle，取局部结构地址与该结构的 `sizeof` 交 P09 两参发送层；无本地闭批、提交或条件指令。

- `I01:1979` `internal static void DUCE.CompositionNode.SetAlpha(DUCE.ResourceHandle, double, DUCE.Channel)`：`MilCmdVisualSetAlpha`，双精度 alpha 原样赋值，不钳位。
- `I01:2004` `internal static void DUCE.CompositionNode.SetAlphaMask(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)`：`MilCmdVisualSetAlphaMask`，直接传 `hAlphaMask`，不查询画刷类型。
- `I01:2029` `internal static void DUCE.CompositionNode.SetScrollableAreaClip(DUCE.ResourceHandle, Rect?, DUCE.Channel)`：`MilCmdVisualSetScrollableAreaClip`，有值写 `IsEnabled=1` 和实际 Rect（包括有值的空 Rect），无值写 0 和 `Rect.Empty`，二者不是同一分支。
- `I01:2063` `internal static void DUCE.CompositionNode.SetClip(DUCE.ResourceHandle, DUCE.ResourceHandle, DUCE.Channel)`：`MilCmdVisualSetClip`，写 `hClip`，与上条可空矩形不是同一报文。
- `I01:2088` `internal static void DUCE.CompositionNode.SetRenderOptions(DUCE.ResourceHandle, MilRenderOptions, DUCE.Channel)`：`MilCmdVisualSetRenderOptions`，按值复制整组选项，不过滤标志。

候选边沿 P20 已读 `Core/GeneratedVisualTargetResources.cs:152–174`，Alpha/RenderOptions 转给各自处理，AlphaMask/Clip 走带类型筛选的依赖分支；所读 switch 无显式 ScrollableAreaClip，不能据局部缺边判缺实现。RenderOptions 候选对长度与部分标志有入口检查；与原发送层不同层。实际报文布局、透明度边界、裁剪启停和渲染标志支持域 `NeedsEvidence`；下一取证查有效协议、上游路由与消费者状态更新。

方法 +5／+5，支持／导入不增；I01 `PendingExpansion`，四格 `NotRun`，正式门不动，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P22：从 `exports.cs:2109` 核 `CompositionNode` 子节点移除、插入及相邻树变更命令。
