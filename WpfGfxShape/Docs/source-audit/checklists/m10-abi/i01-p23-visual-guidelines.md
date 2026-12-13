# I01-P23 视觉辅助线可变载荷命令

Owner `M10-S2-I01` · [领取](i01-p22-visual-children.md#next) · [原账](checklist-003.md#i01-task) · [权威账](index.md#i01-local) · [动态](../../reviews/m01-av/index.md#m10-i01-p23-next)。原 `WpfGfx/include/exports.cs:2185–2264`，仅 `I01:2190` `internal static void DUCE.CompositionNode.SetGuidelineCollection(DUCE.ResourceHandle hCompositionNode, DoubleCollection guidelinesX, DoubleCollection guidelinesY, DUCE.Channel channel)`，无条件指令。

- `:2197–2220` 在 checked 范围内取两轴数量（null 视为 0），累加且分别转 `UInt16`；超范围不能按截断解释。写 `MilCmdVisualSetGuidelineCollection`、父键、两轴数量；两轴都空时只走普通头命令，不追加空段。
- `:2223–2241` 先把双精度值复制到临时数组，按 X、Y 各自排序，再依次窄化为 float；不更改调用者集合，也不对两轴混排或显式过滤非有限数。
- `:2243–2260` 用 `sizeof(float) * 总数` 预报额外长度，固定 float 数组只覆盖 Append 调用，随后 End；本地无 finally/回滚、闭批和提交，不从中断路径推定通道可继续用。引用 P09 的分段包装，不重计。

候选限 `WpfGfxShape/Code` 的 `VisualSetGuidelineCollection` 文本搜索，仅 `Core/GeneratedProtocol.cs:55` 标识；P20 已读视觉 switch 无显式分支。不能据名称搜索宣布缺实现。布局、非有限数与窄化后的消费者语义、缓冲复制时点、Append/End 失败后录制状态及生产路由仍 `NeedsEvidence`；下一取证核协议分派、记录器和消费者有效实现。

方法 +1／+1，支持与导入不增。I01 `PendingExpansion`，四格 `NotRun`，正式门不动，`Stage3=GlobalLocked`。

<a id="next"></a>
唯一后继 I01-P24：从 `exports.cs:2266` 核 `DUCE.Viewport3DVisualNode` 的相机、视口与子节点命令，保持和二维节点的定义键分离。
