# M02-S2-Q05 / F008:M003 `PushExact` 映射取证

[既有独立审查](M02-F008-M003.md) · [验收待证](../../checklists/m02-composition/methods-q05.md#pending-evidence) · [权威状态与唯一续接](../m01-av/index.md#q05-push-exact-mapping-next)

## 原生：一条中间渲染目标调用边

在 `src/Microsoft.DotNet.Wpf/src/WpfGfx/` 搜索 `PushExact` / `PushExactClip`，只沿 `core/uce/drawingcontext.cpp` 中 `CDrawingContext::PushLayer` 的中间目标分支取证。该方法先读旧栈顶（3067）；切换中间目标时，3441–3452 将目标局部矩形 `(0, 0, rcLayer.Width, rcLayer.Height)` 以 `fPushState=FALSE` 传入 `PushExactClip`。2197 经 `clipstack.h:53–58` 原样转发到 `clipstack.cpp:77–83`；追加的是传入的目标局部矩形值，不与仍在栈中的旧顶相交。这不表示上游求层尺寸从不使用旧裁剪。成功后使裁剪实现失效（2206–2207），层提交后切换目标（3472–3487）；`ApplyRenderState` 在裁剪变更时读栈顶并写 `AliasedClip`（522–538）。若精确入栈失败，`IFC` 在标记 `fPushedClip` 前跳到清理；若入栈后本分支再失败，清理按标志弹回已入栈的裁剪及变换（3502–3513）。这里只证静态分支，未触发故障。

## C6：找到局部表面边界近邻，未绑定同一状态转换

- 在候选生产根 `WpfGfxShape/Code/WpfGfxShape/` 搜索 `PushExact` / `PushExactClip` 无同名；另按 `PushClip`、`BeginLayer`、`RealizeTree` 等入口追直接消费。`Core/GeneratedDrawingInstructions.cs:67–92` 和 `Core/GeneratedRenderDataVisual3DResources.cs:184–192` 生成或解码的是几何 `PushClip`。软件消费端 `Core/GeneratedVisualRenderer.cs:742–765` 提交整数交集，或保留旧 `currentClip` 并追加遮罩图层；硬件消费端 `Core/GeneratedHardwareVisualRenderer.cs:95–109` 提交交集并供后续绘制使用。`Core/GeneratedImageClip.cs:5–24` 明确在存在继承裁剪时收紧矩形。它们都不是在原状态中绕过旧裁剪的原值提交。
- 效果分支有更接近的消费：`Core/GeneratedVisualRenderer.cs:638–667` 将效果输入交给 `DrawingSnapshot.RealizeTree`，输出另带 `visualClip`；`RealizeTree` 以独立的 `(0,0,width,height)` 整数表面边界初始化输入采集（429–450），不把外层裁剪传入该初始化。`DrawingSnapshot.Realize` 创建同尺寸中间目标并回放（453–483）；着色器实际取该输入（`Core/GeneratedSoftwareShaderEffect.cs:72–87`）。硬件效果入口同样分开传输入尺寸和输出裁剪（`Core/GeneratedHardwareVisualRenderer.cs:34–56`）。这证明新输入范围不与外层裁剪取交集，不证明在既有裁剪栈上保留原生 `MilRectF`，也未绑定尺寸来源、状态转换及增长失败的同一合同。

只核上述生产根命中和直接读取分支；未扩到其他原生精确调用、全后端、生成过程或实际目标配置/二进制。未定位可绑定的同职责原值提交边，`source=SourceLocated / mapping=NeedsEvidence / review=Reviewed / finding=NeedsEvidence` 不变；不判等价、缺实现或缺陷。后续需具体调用/目标绑定和增长失败传播证据才能关闭本项。Q05 15/15 已静态 Reviewed、0 未审；定义、Reviewed、CandidateOnly、Confirmed、NotImplemented 净增均为 0。正式父门未勾，Q25 未开；x86 Managed / x64 Managed / x86 Native / x64 Native 四格 NotRun，Stage3GlobalLocked。下一不受本缺口阻塞的独立静态批：M02-S2-Q07 / F012 `compatsettings.h` 内容分类与有限展开，待另派，本批不领取。
